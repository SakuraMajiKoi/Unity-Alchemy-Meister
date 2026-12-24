using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Kamidori.Runtime;
using Kamidori.Scripting;

// 964: glyphs asked when they are drawn give the same pixels as glyphs asked at preparation. Every direct text draw is compared as
// (source content before, slot, place, string, style) -> source content after; whole frames are compared at each menu state.
// Prints counts, hashes and times only, never a string or a picture.
internal static class GlyphsOnDemand964Tests
{
    private const BindingFlags Own=BindingFlags.Instance|BindingFlags.NonPublic;
    private sealed class Draws:ISys4PreparedNativeTextCommands
    {
        private readonly Sys4CanonicalSession s;private readonly ISys4PreparedNativeTextCommands inner;private readonly bool hash;private readonly Sys4NativeSurfaceGeometryRegistry sources;
        private readonly System.Collections.IDictionary bindings;private byte[] pixels=Array.Empty<byte>();
        internal readonly Dictionary<string,string> Seen=new();internal readonly List<(int Frame,long Asked,double Milliseconds)> Asking=new();internal int Calls,Conflicts;internal Func<int> Frame=()=>0;
        internal Draws(Sys4CanonicalSession s,bool hash)
        {
            this.s=s;this.hash=hash;var field=typeof(Sys4Vm).GetField("nativeTextCommands",Own)!;inner=(ISys4PreparedNativeTextCommands)field.GetValue(s.Core.Vm)!;field.SetValue(s.Core.Vm,this);
            sources=(Sys4NativeSurfaceGeometryRegistry)Find(s,typeof(Sys4NativeSurfaceGeometryRegistry));var writer=Find(s,typeof(Sys4PreparedNativeSurfaceWriter));
            bindings=(System.Collections.IDictionary)typeof(Sys4PreparedNativeSurfaceWriter).GetField("bindings",Own)!.GetValue(writer)!;
        }
        // The owners are reached from any prepared text profile.
        private static object Find(Sys4CanonicalSession s,Type wanted)
        {
            var profile=((System.Collections.IList)typeof(Sys4CanonicalDirectText).GetField("profileList",Own)!.GetValue(s.Direct!)!)[0]!;
            return typeof(Sys4PreparedNativeDirectText).GetFields(Own).First(x=>x.FieldType==wanted).GetValue(profile)!;
        }
        internal string Content(int slot)
        {
            if(!bindings.Contains(slot))return "unbound";var binding=bindings[slot]!;var payload=(Sys4PreparedRecordRasterHost.PreparedSourcePayload)binding.GetType().GetField("Payload",Own)!.GetValue(binding)!;
            int size=payload.Token.Width*payload.Token.Height*4;if(pixels.Length!=size)pixels=new byte[size];if(payload.Token.PixelsDefined)s.Raster.ReadSource(payload.Key,payload.Token,pixels);else s.Raster.ReadAllocatedSourceForSetup(payload.Key,payload.Token,pixels);return payload.Token.PixelsDefined+Convert.ToHexString(SHA256.HashData(pixels),0,12);
        }
        private bool Draw(int slot,int x,int y,byte[] text,Func<bool> draw)
        {
            Calls++;var t=s.Core.Vm.TextState;string before=hash?Content(slot):"";long asked=Sys4PreparedNativeDirectGlyph.Answers964;var kept=Store();long checks0=kept?.FontChecks??0,gdi0=kept?.GdiCalls??0,outlines0=kept?.OutlineQueries??0,ticks=Sys4PreparedNativeDirectGlyph.AnswerTicks964;var watch=Stopwatch.StartNew();
            bool ok=draw();double ms=watch.Elapsed.TotalMilliseconds;asked=Sys4PreparedNativeDirectGlyph.Answers964-asked;if(asked>0)
            {
                Asking.Add((Frame(),asked,ms));var store=Store();long checks=store?.FontChecks??0,gdi=store?.GdiCalls??0,outlines=store?.OutlineQueries??0;
                if(Detail&&Asking.Count<=40)Console.WriteLine("  ASK frame="+Frame()+" glyphs="+asked+" ms="+ms.ToString("F2")+" answering ms="+((Sys4PreparedNativeDirectGlyph.AnswerTicks964-ticks)*1000.0/Stopwatch.Frequency).ToString("F2")+" font checks="+(checks-checks0)+" new outlines="+(outlines-outlines0)+" owner calls="+(gdi-gdi0));
            }
            if(hash)
            {
                string key=before+"|"+slot+"|"+x+"|"+y+"|"+Convert.ToHexString(SHA256.HashData(text),0,12)+"|"+t.FontSize+"|"+t.FontWeight+"|"+t.NativeField55C+"|"+t.NativeField313D0+"|"+t.PrimaryColorBgr+"|"+t.SecondaryColorBgr+"|"+t.LayoutFirst+"|"+t.LayoutSecond+"|"+Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(t.FontFace)),0,6);
                string after=ok+Content(slot);if(Seen.TryGetValue(key,out var known)){if(known!=after)Conflicts++;}else Seen.Add(key,after);
            }
            return ok;
        }
        public bool IsOwnedBy(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry table)=>inner.IsOwnedBy(vm,table);
        public bool FormatNumeric(int value,int width,uint flags,ref int x,byte[] output,out int length)=>inner.FormatNumeric(value,width,flags,ref x,output,out length);
        public bool DrawText(int slot,int x,int y,string text)=>Draw(slot,x,y,Encoding.Unicode.GetBytes(text),()=>inner.DrawText(slot,x,y,text));
        public bool DrawAnsi(int slot,int x,int y,byte[] text,int length)=>Draw(slot,x,y,text[..Math.Min(length,text.Length)],()=>inner.DrawAnsi(slot,x,y,text,length));
        internal static bool Detail;
        private static Sys4GdiFontFacts953? Store()=>Sys4GdiFontFacts953.Draws964;
        internal string Costs()
        {
            var frames=Asking.GroupBy(a=>a.Frame).Select(g=>(g.Key,Asked:g.Sum(a=>a.Asked),Ms:g.Sum(a=>a.Milliseconds),Strings:g.Count())).OrderByDescending(f=>f.Ms).ToArray();
            return "asking draws="+Asking.Count+" of "+Calls+" glyphs="+Asking.Sum(a=>a.Asked)+" ms="+Asking.Sum(a=>a.Milliseconds).ToString("F1")+" frames="+frames.Length+" worst frames: "+string.Join(" | ",frames.Take(6).Select(f=>f.Ms.ToString("F1")+" ms for "+f.Asked+" glyphs in "+f.Strings+" strings"));
        }
    }
    private sealed record Result(Sys4PreparedNativeDirectTextState Packets,string Name,Draws Direct,List<(string Case,MenuEntries957Tests.Player.Sample At)> Marks,List<string> Slow,long Answers,long Pool,long Answered){internal readonly List<string> Messages=new();}
    private static (long Pool,long Answered) Count(Sys4CanonicalSession s){var pool=s.Fonts!.Session.Shared;long n=0;for(int id=1;id<=pool.PacketCount;id++)if(pool.Packet(id).Answered964)n++;return (pool.PacketCount,n);}
    // request: SLOT[:ENTRY] compares, time:SLOT[:ENTRY] measures without hashing, startup[:SECONDS] compares a new start.
    internal static void Run(string root,string output,string request)
    {
        bool time=request.StartsWith("time:");if(time)request=request[5..];Draws.Detail=time;
        var results=new List<Result>();
        foreach(bool eager in new[]{true,false})
        {
            Sys4GdiFontFacts953.Forget();Sys4PreparedNativeDirectGlyph.DiagnosticEager964=eager;long from=Sys4PreparedNativeDirectGlyph.Answers964;string name=eager?"prepared":"on demand";
            try
            {
                if(request.StartsWith("startup"))results.Add(Startup(root,name,request.Contains(':')?double.Parse(request.Split(':')[1]):12,!time,from));
                else if(request.StartsWith("story:"))Story(root,Path.Combine(output,name.Replace(' ','-')+(request.EndsWith(":wait")?"-wait":"")),int.Parse(request.Split(':')[1]),name,!time,from,results);
                else
                {
                    var part=request.Split(':');int? only=part.Length>1?int.Parse(part[1]):null;
                    MenuEntries957Tests.Restore(root,Path.Combine(output,name.Replace(' ','-')),int.Parse(part[0]),(client,mode)=>
                    {
                        Console.WriteLine("LOADED "+name+" answered="+(Sys4PreparedNativeDirectGlyph.Answers964-from)+" ms="+(Sys4PreparedNativeDirectGlyph.AnswerTicks964*1000.0/Stopwatch.Frequency).ToString("F1"));
                        var direct=new Draws(client.Session,!time){Frame=()=>client.Session.RestoreNativePresents827};var player=new MenuEntries957Tests.Player(client);var marks=new List<(string,MenuEntries957Tests.Player.Sample)>();
                        foreach(var c in MenuEntries957Tests.Cases(mode).Where((c,n)=>c.Expected[0]!="TOWN"&&(only==null||n==only))){player.Label=c.Name;player.Marks=time?null:new();player.Visit(c,mode);if(!time)marks.AddRange(player.Marks!.Select(x=>(c.Name,x)));}
                        player.Detach();var (pool,answered)=Count(client.Session);results.Add(new(client.Session.Fonts!.Session.Shared,name,direct,marks,player.Slow.ToList(),Sys4PreparedNativeDirectGlyph.Answers964-from,pool,answered));
                    });
                }
            }
            finally{Sys4PreparedNativeDirectGlyph.DiagnosticEager964=false;}
            var r=results[^1];Console.WriteLine("RUN "+name+" answers="+r.Answers+" answered packets="+r.Answered+" of "+r.Pool+" direct draws="+r.Direct.Calls+" distinct="+r.Direct.Seen.Count+" states="+r.Marks.Count+" passes above 16.67 ms="+r.Slow.Count+" "+r.Direct.Costs());
            foreach(var line in r.Slow.Take(time?40:0))Console.WriteLine("  SLOW "+name+" "+line);
        }
        if(time)return;
        int failures=0;void Check(bool ok,string why){if(!ok){failures++;Console.WriteLine("DIFFERS "+why);}}
        var a=results[0];var b=results[1];var shared=a.Direct.Seen.Keys.Where(b.Direct.Seen.ContainsKey).ToArray();
        Check(a.Direct.Conflicts==0&&b.Direct.Conflicts==0,"a draw is not a function of its key: "+a.Direct.Conflicts+"/"+b.Direct.Conflicts);
        Check(shared.Length>0||a.Messages.Count>0,"no common draw");Check(a.Messages.SequenceEqual(b.Messages),"message contents");foreach(var key in shared)Check(a.Direct.Seen[key]==b.Direct.Seen[key],"draw "+key);
        Check(a.Marks.Count==b.Marks.Count,"number of states");
        for(int n=0;n<Math.Min(a.Marks.Count,b.Marks.Count);n++){int apart=a.Marks[n].At.Apart(b.Marks[n].At);Check(a.Marks[n].Case==b.Marks[n].Case&&a.Marks[n].At.State==b.Marks[n].At.State&&apart==0,"frame "+a.Marks[n].Case+" apart="+apart+a.Marks[n].At.Where(b.Marks[n].At));}
        Check(b.Answers<a.Answers,"nothing was left to the draw");Check(a.Pool==b.Pool,"number of packets");
        // Same packet number, same question: every answer given by a draw equals the prepared one, byte by byte.
        long same=0;for(int id=1;id<=Math.Min(a.Pool,b.Pool);id++){var one=a.Packets.Packet(id);var two=b.Packets.Packet(id);if(!two.Answered964)continue;
            bool equal=one.Character==two.Character&&one.CopySelectedRecord().AsSpan().SequenceEqual(two.CopySelectedRecord())&&one.CopyCurrentReference().AsSpan().SequenceEqual(two.CopyCurrentReference())&&one.Ascent==two.Ascent&&one.WritesCurrentReference==two.WritesCurrentReference&&one.NativeCallCount==two.NativeCallCount&&
                one.Glyph.CopyMetrics().AsSpan().SequenceEqual(two.Glyph.CopyMetrics())&&one.Glyph.CopyBitmap().AsSpan().SequenceEqual(two.Glyph.CopyBitmap());Check(equal,"packet "+id);if(equal)same++;}
        Console.WriteLine("ANSWERS equal="+same);
        Console.WriteLine((failures==0?"PASS":"FAIL")+"964_GLYPHS_ON_DEMAND "+request+" common draws="+shared.Length+" only prepared="+(a.Direct.Seen.Count-shared.Length)+" only on demand="+(b.Direct.Seen.Count-shared.Length)+" states="+a.Marks.Count+" messages="+a.Messages.Count+" failures="+failures);
        if(failures!=0)throw new InvalidDataException("Glyphs on demand 964: "+failures+" differences.");
    }
    // Message text at the loaded story state: 40 literals that the story script itself shows, drawn by the message owner one after another.
    private static void Story(string root,string output,int slot,string name,bool hash,long from,List<Result> results)
    {
        Directory.CreateDirectory(output);string fixture="Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE"+slot.ToString("00")+".DAT";
        RestoreStoryFamily907Tests.Use964=client=>
        {
            var s=client.Session;var vm=s.Core.Vm;Console.WriteLine("LOADED "+name+" answered="+(Sys4PreparedNativeDirectGlyph.Answers964-from));var direct=new Draws(s,true);var messages=new List<string>();var costs=new List<(double Ms,long Asked)>();
            var text=(Sys4NativeAdvText)typeof(Sys4Vm).GetField("nativeAdvText",Own)!.GetValue(vm)!;var layouts=(Sys4NativeAdvLayouts)typeof(Sys4NativeAdvText).GetField("layouts",Own)!.GetValue(text)!;
            var script=s.Closure.Values.Where(x=>x.LogicalId.StartsWith("SC")).Select(x=>x.Script).OrderByDescending(x=>x.Instructions.Count(q=>q.Opcode==0x6e)).First();
            var literals=script.Instructions.Where(q=>q.Opcode==0x6e&&q.Argument(1).Type==2).Select(q=>script.TryGetDataString(q.Argument(1).RawValue,out var t)?t:null).Where(t=>!string.IsNullOrEmpty(t)).Distinct().Take(40).ToArray();
            text.ReopenAtLoadBoundary();foreach(var one in literals)try{text.PrepareText(s.Fonts!.Session.CurrentNode,one!);}catch(NotSupportedException e){messages.Add("not prepared: "+e.Message);}text.Seal();
            if(output.EndsWith("-wait"))Thread.Sleep(1500); // the late check of the load has ended
            var pen=layouts.Require(layouts.CurrentSlot);int startX=pen.GlyphWord(pen.GlyphCount-1,1),startY=pen.GlyphWord(pen.GlyphCount-1,2);
            foreach(var one in literals)
            {
                pen.ResetEmptyGlyphState();pen.Glyph(pen.GlyphCount-1)[1]=startX;pen.Glyph(pen.GlyphCount-1)[2]=startY;long asked=Sys4PreparedNativeDirectGlyph.Answers964;var watch=Stopwatch.StartNew();string outcome="shown";
                try{text.ShowImmediate(layouts.CurrentSlot,one!,0x80000000);}catch(NotSupportedException e){outcome=e.Message;}
                double ms=watch.Elapsed.TotalMilliseconds;costs.Add((ms,Sys4PreparedNativeDirectGlyph.Answers964-asked));messages.Add(outcome+" "+direct.Content(layouts.CurrentSlot+20));
            }
            Console.WriteLine("MESSAGES "+name+" shown="+messages.Count(m=>m.StartsWith("shown"))+" of "+literals.Length+" distinct surfaces="+messages.Distinct().Count()+" glyphs="+costs.Sum(c=>c.Asked)+" ms="+costs.Sum(c=>c.Ms).ToString("F1")+" longest: "+string.Join(" | ",costs.OrderByDescending(c=>c.Ms).Take(5).Select(c=>c.Ms.ToString("F1")+" ms for "+c.Asked+" glyphs"))+" refusals: "+string.Join(" | ",messages.Where(m=>!m.StartsWith("shown")).Select(m=>m.Split(" True")[0]).Distinct()));
            var (pool,answered)=Count(s);var r=new Result(s.Fonts!.Session.Shared,name,direct,new(),new(),Sys4PreparedNativeDirectGlyph.Answers964-from,pool,answered);r.Messages.AddRange(messages);results.Add(r);
        };
        try{RestoreSession788Tests.Run(root,output,true,true,owned832:true,story879:true,fixture907:fixture,firstFamily907:true);}finally{RestoreStoryFamily907Tests.Use964=null;}
    }
    private static Result Startup(string root,string name,double seconds,bool hash,long from)
    {
        using var client=SetupCosts941Tests.Fresh963(root);var s=client.Prepared;Console.WriteLine("STARTED "+name+" answered="+(Sys4PreparedNativeDirectGlyph.Answers964-from));
        typeof(GameSession).GetField("_canonicalInteractiveLifetime",Own)!.SetValue(client.Game,true); // no pass limit
        int frame=0;var direct=new Draws(s,hash){Frame=()=>frame};var slow=new List<string>();var watch=Stopwatch.StartNew();var one=new Stopwatch();string last="";
        while(watch.Elapsed.TotalSeconds<seconds)
        {
            one.Restart();var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:new Sys4InputSnapshot(true,frame%40>=20&&frame%40<26,false,false,4,4));var t=tick.Trace;
            if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("startup stopped: "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+"/"+t.StopLabel);
            if(!client.Game.CanonicalWorkPending){client.Game.PresentCanonicalFrame();frame++;}
            if(one.Elapsed.TotalMilliseconds>16.67)slow.Add(t.ActiveScriptName+"@"+t.StopByteOffset.ToString("X")+" ms="+one.Elapsed.TotalMilliseconds.ToString("F1"));
            if(t.ActiveScriptName!=last)Console.WriteLine("  script "+(last=t.ActiveScriptName??""));if(t.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(t))Thread.Sleep(1);
        }
        var (pool,answered)=Count(s);return new(s.Fonts!.Session.Shared,name,direct,new(),slow,Sys4PreparedNativeDirectGlyph.Answers964-from,pool,answered);
    }
}
