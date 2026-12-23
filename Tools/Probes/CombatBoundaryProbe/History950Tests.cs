using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Group=Kamidori.Scripting.Sys4NativeHistory950.Group;
using Record=Kamidori.Scripting.Sys4NativeHistory950.Record;

// Saved text is opaque: only counts, lengths and results leave this file.
internal static class History950Tests
{
    private const int Budget=64*1024*1024;
    private const BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
    private static readonly List<string> passed=new(),failed=new();
    private static void Check(bool ok,string id)=>(ok?passed:failed).Add(id);
    private static bool Refuses(Action action,string reason)
    {try{action();return false;}catch(InvalidDataException e){return e.Message.StartsWith(Sys4NativeHistoryRefusal950.Prefix,StringComparison.Ordinal)&&e.Message.Contains(reason,StringComparison.Ordinal);}}
    private static void Refuse(Action action,string reason,string id)=>Check(Refuses(action,reason),"refuse: "+id);

    internal static bool Same(Sys4NativeHistory950 a,Sys4NativeHistory950 b)=>Same(a,b,a.Records.Length)&&a.Records.Length==b.Records.Length;
    internal static bool Same(Sys4NativeHistory950 a,Sys4NativeHistory950 b,int records)
    {
        if(a.Groups.Length!=b.Groups.Length||records>b.Records.Length||records>a.Records.Length)return false;
        for(int n=0;n<a.Groups.Length;n++)if(a.Groups[n].Slot!=b.Groups[n].Slot||a.Groups[n].RecordIndex!=b.Groups[n].RecordIndex)return false;
        for(int n=0;n<records;n++)
        {
            Record x=a.Records[n],y=b.Records[n];
            if((x.Slot,x.Left,x.Top,x.Right,x.Bottom,x.Word550,x.Word554)!=(y.Slot,y.Left,y.Top,y.Right,y.Bottom,y.Word550,y.Word554)||
                (x.Word558,x.Effect,x.Size,x.Flags)!=(y.Word558,y.Effect,y.Size,y.Flags)||!x.Text.SequenceEqual(y.Text))return false;
        }
        return true;
    }
    internal static Sys4NativeAdvLayouts Owner(out Sys4Vm vm,out Sys4NativeRecordRegistry registry)
    {
        vm=new Sys4Vm();registry=new Sys4NativeRecordRegistry(new Sys4NativeGraphicsWaitState(vm.TransitionState));
        registry.Surfaces.InitializeFreshNativeOwnership();
        return new Sys4NativeAdvLayouts(registry.Surfaces,1,1,1,vm.NativeReadText764);
    }
    private static Sys4NativeAdvLayouts Fresh(){var owner=Owner(out _,out _);typeof(Sys4NativeAdvLayouts).GetField("freshBlockOwnership",Hidden)!.SetValue(owner,true);return owner;}
    private static List<(int Slot,int RecordIndex)> Groups(Sys4NativeAdvLayouts owner)=>(List<(int,int)>)typeof(Sys4NativeAdvLayouts).GetField("history",Hidden)!.GetValue(owner)!;
    private static void Cursor(Sys4NativeAdvLayouts owner,int value)
    {typeof(Sys4NativeAdvLayouts).GetField("cursorKnown",Hidden)!.SetValue(owner,true);typeof(Sys4NativeAdvLayouts).GetField("historyCursor",Hidden)!.SetValue(owner,value);}
    // What70/71 do to the two vectors, without their surfaces.
    private static void Open(Sys4NativeAdvLayouts owner)
    {Groups(owner).Add((1,owner.TextHistoryCount));((bool[])typeof(Sys4NativeAdvLayouts).GetField("groupStart",Hidden)!.GetValue(owner)!)[1]=true;Cursor(owner,owner.HistoryCount-1);}
    private static void Say(Sys4NativeAdvLayouts owner,params string[] lines){Open(owner);foreach(var line in lines)owner.AddTextHistory(1,0,1,2,3,4,22,3,5,6,7,line);}
    private static byte[] Raw(byte[] trailer)=>U(trailer,0)==U(trailer,8)?trailer[12..]:Sys4NativeSaveContainer710.Expand(trailer.AsSpan(12),(int)U(trailer,0));
    private static uint U(byte[] p,int at)=>BitConverter.ToUInt32(p,at);
    private static byte[] Pack(byte[] raw)
    {var c=Sys4NativeSaveEncoder947.Compress(raw);return BitConverter.GetBytes(raw.Length).Concat(BitConverter.GetBytes(raw.Length)).Concat(BitConverter.GetBytes(c.Length)).Concat(c).ToArray();}
    private static byte[] Patch(byte[] source,int at,int value){var p=(byte[])source.Clone();BitConverter.GetBytes(value).CopyTo(p,at);return p;}

    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var watch=Stopwatch.StartNew();
        var report=new Dictionary<string,object>();
        void Part(string name,Action body){var t=Stopwatch.StartNew();try{body();}catch(Exception e){failed.Add(name+" aborted: "+e);}report[name+"Seconds"]=Math.Round(t.Elapsed.TotalSeconds,2);}
        var files=new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"}
            .SelectMany(d=>Directory.EnumerateFiles(Path.Combine(root,d,"SAVE")).Where(p=>Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal)).ToArray();
        byte[][] trailers=Array.Empty<byte[]>();
        Part("corpus",()=>trailers=Corpus(files,report));
        Part("registry",()=>RecordCorpus(files,report));
        Part("malformed",()=>Malformed(trailers));
        Part("owner",OwnerRules);
        Part("query",Queries);
        Part("cycles",()=>Cycles(trailers));
        Part("cost",()=>Cost(trailers,report));
        Part("codePage",()=>CodePage(trailers,report));
        Part("refusedLoad",()=>RefusedLoad(root,output,files));
        report["passed"]=passed.Count;report["failures"]=failed;report["checks"]=passed;report["seconds"]=Math.Round(watch.Elapsed.TotalSeconds,1);
        report["scope"]="History codec, owner snapshot/restore/clear/query rules and load refusal. No guarded or normal frame; session joins are --native-history950-session.";
        File.WriteAllText(Path.Combine(output,"history950.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine((failed.Count==0?"PASS":"FAIL")+"950 history checks="+passed.Count+" failures="+failed.Count+" seconds="+report["seconds"]);
        foreach(var f in failed)Console.WriteLine("FAILURE "+f);
        if(failed.Count>0)Environment.ExitCode=1;
    }

    private static byte[][] Corpus(string[] files,Dictionary<string,object> report)
    {
        var distinct=new Dictionary<string,byte[]>();int model=0,exact=0,zeroExact=0,empty=0,emptied=0,groupsKept=0,lossless=0;var removed=new SortedDictionary<int,int>();
        int most=0,mostGroups=0,extent=0;
        foreach(var file in files)
        {
            byte[] trailer=Sys4NativeSaveContainer710.Read(File.ReadAllBytes(file),Budget).Trailer.ToArray();
            var h=Sys4NativeHistory950.Read(trailer,Budget);byte[] zero=h.Write();
            if(Same(h,Sys4NativeHistory950.Read(zero,Budget)))model++;
            byte[] raw=Raw(trailer);int text=0;foreach(var r in h.Records)text+=r.Text.Length+1;int padding=(text/4+1)*4-text;
            //The file stores the padding inverted, like every string word.
            byte[] original=raw[^padding..].Select(b=>(byte)(b^0xff)).ToArray();
            if(h.Write(original).AsSpan().SequenceEqual(trailer))exact++;
            if(!distinct.TryAdd(Convert.ToHexString(SHA256.HashData(trailer)),trailer))continue;
            if(zero.AsSpan().SequenceEqual(trailer))zeroExact++;
            most=Math.Max(most,h.Records.Length);mostGroups=Math.Max(mostGroups,h.Groups.Length);extent=Math.Max(extent,trailer.Length);
            var trimmed=h.AfterNativeLoad();int cut=h.Records.Length-trimmed.Records.Length;
            if(Same(h,trimmed,trimmed.Records.Length))groupsKept++;
            if(h.Records.Length==0){empty++;Check(cut==0,"trim leaves an empty history alone");continue;}
            removed[cut]=removed.GetValueOrDefault(cut)+1;if(trimmed.Records.Length==0)emptied++;
            if((h.Records[trimmed.Records.Length].Flags&1)!=0&&h.Records[(trimmed.Records.Length+1)..].ToArray().All(r=>(r.Flags&1)==0))lossless++;
        }
        report["corpus"]=new{files=files.Length,distinct=distinct.Count,modelEqual=model,exactWithOriginalPadding=exact,distinctExactWithZeroPadding=zeroExact,empty,emptiedByTrim=emptied,recordsRemoved=removed.ToDictionary(p=>p.Key.ToString(),p=>p.Value),most,mostGroups,extent};
        Check(files.Length==331&&distinct.Count==78,"331 files hold 78 distinct trailers");
        Check(model==331,"331 model-equal round trips with zero padding");Check(exact==331,"331 byte-exact round trips with the original padding");
        Check(zeroExact==19,"19 distinct trailers are byte-exact with zero padding");
        Check(empty==33&&emptied==5&&groupsKept==78&&lossless==45,"33 empty, 5 emptied by the trim, groups never trimmed, exactly the last message removed");
        //Independent Python structure pass recorded in NativeSaveHistoryTrailer947.
        Check(string.Join(",",removed.Select(p=>p.Key+":"+p.Value))=="1:6,2:14,3:2,4:6,5:10,6:1,7:6","records removed match the independent distribution");
        Check(most==3579&&mostGroups==768&&extent==47666,"largest history has 3579 records, 768 groups, 47666 bytes");
        return distinct.Values.ToArray();
    }

    //Record identities only: does the native file ever hold a blank record0 or1?
    private static void RecordCorpus(string[] files,Dictionary<string,object> report)
    {
        int with0=0,with1=0,blank0=0,blank1=0;var fresh=new uint[185];Sys4NativeRecordInitializer.ResetWords(fresh);var row=new uint[185];
        foreach(var file in files)
        {
            var saved=Sys4NativeSavedRecords723.Prepare(Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(File.ReadAllBytes(file),Budget)),Budget);
            for(int n=0;n<saved.Count;n++)
            {
                if(saved.IdAt(n) is not (0 or 1))continue;saved.CopyRow(n,row);bool blank=row.AsSpan().SequenceEqual(fresh);
                if(saved.IdAt(n)==0){with0++;if(blank)blank0++;}else{with1++;if(blank)blank1++;}
            }
        }
        report["records0And1"]=new{files=files.Length,with0,with1,blank0,blank1};
        Check(blank0==0&&blank1==0,"no original save holds a blank graphics record0 or1");
    }

    private static void Malformed(byte[][] trailers)
    {
        var small=trailers.Where(t=>Sys4NativeHistory950.Read(t,Budget).Records.Length is >0 and <60).OrderBy(t=>t.Length).ToArray();var t=small[small.Length/2];
        Refuse(()=>Sys4NativeHistory950.Read(default,Budget),"absent","absent trailer is named");
        int refused=0;for(int n=1;n<t.Length;n++)if(Refuses(()=>Sys4NativeHistory950.Read(t.AsSpan(0,n),Budget),""))refused++;
        Check(refused==t.Length-1,"every truncated extent refuses");
        Refuse(()=>Sys4NativeHistory950.Read(t.Append((byte)0).ToArray(),Budget),"stored length","trailing byte");
        Refuse(()=>Sys4NativeHistory950.Read(Patch(t,0,(int)U(t,0)+4),Budget),"differ","unequal expanded lengths");
        Refuse(()=>Sys4NativeHistory950.Read(Patch(Patch(t,0,int.MaxValue),4,int.MaxValue),Budget),"expanded length","huge expanded length before allocation");
        Refuse(()=>Sys4NativeHistory950.Read(Patch(Patch(t,0,(int)U(t,0)+4),4,(int)U(t,0)+4),Budget),"damaged","stream shorter than its length");
        Refuse(()=>Sys4NativeHistory950.Read(t,(int)U(t,0)-1),"expanded length","caller budget");
        byte[] raw=Raw(t);int g=(int)U(raw,0),recordsAt=4+g*8,n0=(int)U(raw,recordsAt),wordsAt=recordsAt+4+n0*0x2c,words=(int)U(raw,wordsAt);
        void Bad(byte[] p,string reason,string id)=>Refuse(()=>Sys4NativeHistory950.Read(Pack(p),Budget),reason,id);
        Check(Same(Sys4NativeHistory950.Read(Pack(raw),Budget),Sys4NativeHistory950.Read(t,Budget)),"repacked block is valid before mutation");
        foreach(int v in new[]{-1,int.MinValue,int.MaxValue}){Bad(Patch(raw,0,v),"group count","group count "+v);Bad(Patch(raw,recordsAt,v),"record count","record count "+v);Bad(Patch(raw,wordsAt,v),"string word count","word count "+v);}
        foreach(int d in new[]{-1,1}){Bad(Patch(raw,recordsAt,n0+d),"","record count off by "+d);Bad(Patch(raw,0,g+d),"","group count off by "+d);Bad(Patch(raw,wordsAt,words+d),"","word count off by "+d);}
        Bad(Patch(raw,4,10),"layout slot","group slot");Bad(Patch(raw,8,-1),"negative","group index");Bad(Patch(raw,recordsAt+4,-1),"layout slot","record slot");
        var open=(byte[])raw.Clone();for(int n=wordsAt+4;n<open.Length;n++)if(open[n]==0xff)open[n]=0xfe;Bad(open,"unterminated","missing string terminator");
        Bad(Patch(raw,wordsAt,words+1).Concat(new byte[]{255,255,255,255}).ToArray(),"native rule","one string word too many");
        int cuts=0;for(int n=0;n<raw.Length;n++)if(Refuses(()=>Sys4NativeHistory950.Read(Pack(raw[..n]),Budget),""))cuts++;
        Check(cuts==raw.Length,"every truncated expanded block refuses");
        Check(Same(Sys4NativeHistory950.Read(BitConverter.GetBytes(raw.Length).Concat(BitConverter.GetBytes(raw.Length)).Concat(BitConverter.GetBytes(raw.Length)).Concat(raw).ToArray(),Budget),Sys4NativeHistory950.Read(t,Budget)),"raw storage reads as native42FAF2 does");
        Refuse(()=>new Record(1,0,0,0,0,0,0,0,0,0,0,new byte[]{65,0,65}),"terminator","embedded terminator");
        Refuse(()=>Sys4NativeHistory950.Read(t,Budget).Write(new byte[5]),"padding","wrong padding length");
    }

    private static void OwnerRules()
    {
        var owner=Fresh();Say(owner,"A","B");owner.AddHistoryMetadata(1,0x40000000,7,0);owner.AddHistoryMetadata(1,0x20000000,8,2);Say(owner,"C");
        var h=owner.CaptureHistory950(false);
        Check(h.Records.Length==5&&h.Groups.Length==2&&h.Groups[1].RecordIndex==4,"capture keeps all records, the last message and all groups");
        Check((h.Records[0].Flags,h.Records[1].Flags,h.Records[2].Flags,h.Records[3].Flags,h.Records[4].Flags)==(1u,0u,0x40000000u,0x20000000u,1u),"flags keep message starts");
        var r=h.Records[0];Check((r.Slot,r.Left,r.Top,r.Right,r.Bottom,r.Word550,r.Word554,r.Word558,r.Effect,r.Size)==(1,1,2,3,4,5u,6u,7u,3,22),"every live field reaches its saved word");
        Check(h.Records[2].Word550==7&&h.Records[3].Word550==8&&h.Records[3].Word554==2&&h.Records[2].Size==0,"voice and metadata words, undefined size is zero");
        Say(owner,"D");Check(h.Records.Length==5&&h.Groups.Length==2,"the snapshot does not follow the live owner");
        for(int n=1;n<=40;n++){var o=Fresh();Say(o,Enumerable.Repeat("",n).ToArray());var back=Sys4NativeHistory950.Read(o.CaptureHistory950(false).Write(),Budget);if(back.Records.Length!=n){failed.Add("owner with "+n+" records wrote "+back.Records.Length);return;}}
        passed.Add("an owner with records never writes an empty history");
        Check(Fresh().CaptureHistory950(false) is {Groups:{Length:0},Records:{Length:0}},"an empty owner gives an empty history");
        Check(Sys4NativeHistory950.Read(Fresh().CaptureHistory950(false).Write(),Budget).Groups.Length==0,"a history without groups or records can be written");
        // Opcode85, then71.
        var starts=Enumerable.Range(0,10).Select(owner.GroupStart).ToArray();int cursor=owner.ReadHistoryCursor(),slot=owner.CurrentSlot;
        owner.ClearHistory950();
        Check(owner.TextHistoryCount==0&&owner.HistoryCount==0&&owner.ReadHistoryCursor()==cursor&&owner.CurrentSlot==slot&&starts.SequenceEqual(Enumerable.Range(0,10).Select(owner.GroupStart)),"clear empties both vectors and keeps cursor, slot and pending starts");
        Open(owner);var after=owner.CaptureHistory950(false);
        Check(after.Groups.Length==1&&after.Groups[0].Slot==1&&after.Groups[0].RecordIndex==0&&after.Records.Length==0,"message, 85, 71 gives one group and no records");
        // Guarded sessions.
        var guarded=Fresh();Say(guarded,Sys4Vm.ReplayOpaqueText698);
        Refuse(()=>guarded.CaptureHistory950(true),"placeholder","a guarded session's placeholder messages are not saved as history");
        // The guard ended before the save; only a clear removes its messages.
        var vm=new Sys4Vm();var ended=Fresh();Say(ended,Sys4Vm.ReplayOpaqueText698);
        typeof(Sys4Vm).GetField("nativeAdvLayouts",Hidden)!.SetValue(vm,ended);typeof(Sys4Vm).GetProperty("OpaqueNativeTextReads698",Hidden)!.SetValue(vm,1);
        Refuse(()=>vm.CaptureNativeHistory950(),"placeholder","placeholder messages stay refused after their guard ended");
        typeof(Sys4Vm).GetMethod("ClearNativeHistory950",Hidden)!.Invoke(vm,null);Say(ended,"A");
        Check(vm.CaptureNativeHistory950().Records.Length==1,"messages after the clear can be saved again");
        var restored=Fresh();restored.RestoreHistory950(h);
        Check(restored.TextHistoryCount==4&&restored.HistoryCount==2&&Same(h,restored.CaptureHistory950(true),4),"restored history survives a guarded save, minus the native trim");
        bool twice=false;try{restored.RestoreHistory950(h);}catch(InvalidOperationException){twice=true;}
        Check(twice&&restored.TextHistoryCount==4,"history is restored only into a fresh candidate owner");
    }

    private static void Queries()
    {
        static string? Named(Action a){try{a();return null;}catch(NotSupportedException e){return e.Message;}}
        var owner=Fresh();Say(owner,"A");Open(owner);Open(owner); //Two groups at the record count.
        Check(owner.QueryHistory(0)==(1,1),"the open group at the record count is returned as native does");
        Check(owner.QueryHistory(-1)==(1,0),"two equal open groups need no flag of the missing record");
        Check(owner.QueryHistory(1)==(-1,-1),"forward from the last group is missing");
        Groups(owner).Insert(1,(1,9));Cursor(owner,3);
        Check(Named(()=>owner.QueryHistory(-1))?.Contains("past the last record")==true,"a backward step onto a group past the records refuses by name");
        Cursor(owner,0);Check(Named(()=>owner.QueryHistory(1))?.Contains("past the last record")==true,"a forward step onto a group past the records refuses by name");
        var saved=Fresh();Say(saved,"A");saved.AddHistoryMetadata(1,0x40000000,7,1);saved.AddHistoryMetadata(1,0x20000000,8,2);Say(saved,"B");
        var restored=Fresh();restored.RestoreHistory950(saved.CaptureHistory950(false));
        Check(Named(()=>restored.QueryHistory(0))?.Contains("cursor")==true,"the cursor stays unknown until the next layout reset");
        Say(restored,"C");
        Check(restored.QueryHistory(0)==(1,3)&&restored.QueryHistory(-1)==(-1,-1)&&restored.HiddenRestoredHistoryQueries950==1,"the backlog ends at restored messages");
        Check(restored.QueryHistoryVoice(0)==(-1,-1)&&restored.QueryHistoryMetadata(0,2)==(false,0)&&restored.HiddenRestoredHistoryQueries950==3,"restored voices and metadata are not returned");
        //No distance or start may reach a restored record, also after more messages.
        int reached=0,first=restored.CaptureHistory950(false).Records.Length;
        for(int n=0;n<3;n++)
        {
            for(int d=-restored.HistoryCount-1;d<3;d++)if(restored.QueryHistory(d).RecordIndex is >=0 and <3)reached++;
            for(int s=0;s<3;s++)if(restored.QueryHistoryVoice(s)!=(-1,-1)||restored.QueryHistoryMetadata(s,2)!=(false,0)||Named(()=>restored.DemandDisplayable950(s))==null)reached++;
            Say(restored,"D","E");restored.AddHistoryMetadata(1,0x40000000,9,1);
        }
        Check(reached==0&&restored.TextHistoryCount==first+9&&restored.QueryHistoryVoice(first)==(9,1),"no query reaches a restored record after further messages");
        Check(saved.QueryHistoryVoice(0)==(7,1)&&saved.QueryHistoryMetadata(0,2)==(true,8),"live voices and metadata still are");
        Check(Named(()=>restored.DemandDisplayable950(0))!=null&&Named(()=>restored.DemandDisplayable950(3))==null,"rendering refuses restored records only");
        Check(Named(()=>_=restored.TextHistoryAt(0).Text)?.Contains("opaque")==true,"restored text cannot be read as a string");
    }

    private static void Cycles(byte[][] trailers)
    {
        foreach(var trailer in trailers)
        {
            var history=Sys4NativeHistory950.Read(trailer,Budget);if(history.Records.Length==0)continue;
            var first=history;int before=history.AfterNativeLoad().Records.Length;
            for(int n=0;n<3;n++)
            {
                var owner=Fresh();owner.RestoreHistory950(history);
                if(owner.TextHistoryCount!=before+n){failed.Add("cycle "+n+" kept "+owner.TextHistoryCount+" of "+(before+n));return;}
                Say(owner,"R");if(n<2)Say(owner,"N"); //The resumed message, then a new one that the next load drops.
                history=Sys4NativeHistory950.Read(owner.CaptureHistory950(false).Write(),Budget);
                for(int k=0;k<before;k++)if(!history.Records[k].Text.SequenceEqual(first.Records[k].Text)||history.Records[k].Flags!=first.Records[k].Flags){failed.Add("cycle changed an earlier record");return;}
            }
        }
        passed.Add("three save/load cycles keep every earlier message of all 45 nonempty trailers");
    }

    private static void Cost(byte[][] trailers,Dictionary<string,object> report)
    {
        var trailer=trailers.OrderByDescending(t=>U(t,0)).First();var history=Sys4NativeHistory950.Read(trailer,Budget);
        //All records live, so the snapshot also pays for the code-page conversion.
        var live=Fresh();foreach(var g in history.Groups)Groups(live).Add((g.Slot,g.RecordIndex));
        foreach(var r in history.Records)live.AddTextHistory(r.Slot,r.Flags,r.Left,r.Top,r.Right,r.Bottom,r.Size,r.Effect,r.Word550,r.Word554,r.Word558,new string('A',r.Text.Length));
        double[][] t=Enumerable.Range(0,4).Select(_=>new double[11]).ToArray();
        double Time(Action a){long s=Stopwatch.GetTimestamp();a();return Stopwatch.GetElapsedTime(s).TotalMilliseconds;}
        for(int n=0;n<11;n++)
        {
            t[0][n]=Time(()=>live.CaptureHistory950(false));t[1][n]=Time(()=>history.Write());
            t[2][n]=Time(()=>Sys4NativeHistory950.Read(trailer,Budget));var o=Fresh();t[3][n]=Time(()=>o.RestoreHistory950(history));
        }
        object S(int k){var x=t[k].Skip(1).Order().ToArray();return new{median=Math.Round((x[4]+x[5])/2,2),min=Math.Round(x[0],2),max=Math.Round(x[9],2),first=Math.Round(t[k][0],2)};}
        report["cost"]=new{records=history.Records.Length,groups=history.Groups.Length,expandedBytes=U(trailer,0),snapshotMs=S(0),writeMs=S(1),readMs=S(2),restoreMs=S(3),host=".NET 8 Release, ten samples after one warm-up; not Unity"};
    }

    // Live text reaches the owner as a decoded script string, native keeps bytes.
    // Which codes would not return to the same bytes? Synthetic codes only.
    private static void CodePage(byte[][] trailers,Dictionary<string,object> report)
    {
        var e=Sys4TextEncoding.ShiftJis;var changed=new HashSet<int>();int valid=0;
        for(int lead=0x81;lead<=0xfc;lead++)
        {
            if(lead is >=0xa0 and <=0xdf)continue;
            for(int trail=0x40;trail<=0xfc;trail++)
            {
                if(trail==0x7f)continue;var b=new[]{(byte)lead,(byte)trail};var s=e.GetString(b);
                if(s.Length!=1||s[0] is '?' or '\u30fb' or '\ufffd'&&!(lead==0x81&&trail==0x45))continue;
                valid++;if(!e.GetBytes(s).AsSpan().SequenceEqual(b))changed.Add(lead<<8|trail);
            }
        }
        int singles=0;for(int c=1;c<256;c++)if(c is <0x80 or >=0xa1 and <=0xdf&&!e.GetBytes(e.GetString(new[]{(byte)c})).AsSpan().SequenceEqual(new[]{(byte)c}))singles++;
        int affected=0,strings=0;
        foreach(var t in trailers)foreach(var r in Sys4NativeHistory950.Read(t,Budget).Records)
        {
            strings++;var x=r.Text;bool hit=false;
            for(int n=0;n<x.Length;n++)if(x[n] is >=0x81 and <=0x9f or >=0xe0 and <=0xfc&&n+1<x.Length){hit|=changed.Contains(x[n]<<8|x[n+1]);n++;}
            if(hit)affected++;
        }
        report["codePage"]=new{validDoubleByteCodes=valid,codesWithAnotherCanonicalForm=changed.Count,singleByteChanges=singles,corpusStrings=strings,corpusStringsWithSuchCodes=affected};
        Check(singles==0&&affected==0,"no corpus string uses a code whose live form would change bytes");
    }

    private static void RefusedLoad(string root,string output,string[] files)
    {
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
        string path=files.First(f=>f.Contains("InputsA")&&Path.GetFileName(f)=="SAVE32.DAT");
        byte[] file=File.ReadAllBytes(path),ini=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI"));
        var active=Fresh();Say(active,"A","B");byte[] activeBytes=active.CaptureHistory950(false).Write();
        var prior=Sys4NativeLoadPreparation733.Prepare(vfs,file,ini,Arity,Budget,Budget);
        var container=Sys4NativeSaveContainer710.Read(file,Budget);int body=file.Length-container.Trailer.Length;
        Check(Same(prior.SavedHistory950,Sys4NativeHistory950.Read(container.Trailer.Span,Budget)),"preparation keeps the untrimmed saved history");
        uint random=prior.Candidate.RandomState;var good=container.Trailer.ToArray();
        void Try(byte[] trailer,string reason,string id)
        {
            Refuse(()=>Sys4NativeLoadPreparation733.Prepare(vfs,file.AsSpan(0,body).ToArray().Concat(trailer).ToArray(),ini,Arity,Budget,Budget),reason,"load with "+id);
            Check(active.CaptureHistory950(false).Write().AsSpan().SequenceEqual(activeBytes)&&prior.Candidate.RandomState==random&&!prior.PrefixAttempted&&prior.Candidate.FrameCount==0,"active history and earlier candidate unchanged after "+id);
        }
        Try(Array.Empty<byte>(),"absent","absent trailer");Try(good[..5],"truncated","short header");Try(good[..^1],"stored length","short stream");Try(good.Append((byte)1).ToArray(),"stored length","extra byte");
        Try(Pack(Patch(Raw(good),0,99)),"group count","bad group count");
        Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(file),"input file unchanged");
    }
}
