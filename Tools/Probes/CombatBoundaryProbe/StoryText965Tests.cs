using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// Text that a running story of a loaded session prepares line by line
// (Sys4CanonicalAdvText.PrepareShown964) must stay usable afterwards: in the
// HISTORY page, and behind another message font. Ids, counts and states only.
// selection: <slot>[:history][:font], or several, in this order:
//   history  the page is opened from its button of the message window, drawn, and left to the same message
//   font     right click, CONFIG, text page, another game font (0x279) by the authored chooser, back to the message
//   fontsign the same without the test input: also draws the waiting sign again (opcodes 0x83, 0x82)
//   fontprop as fontsign, but a proportional font, whose opening brackets stand by 313D8 (974)
//   older    with font: the page directly behind the change, only lines from before it
//   history2 the page again, with lines from before and from after the change
//   end      the story to its end and ordinary play behind it
internal static class StoryText965Tests
{
    internal static void Run(string root,string output,string selection)
    {
        var part=selection.Split(':');int slot=int.Parse(part[0]);string result="";
        ThreadPool.GetMaxThreads(out int w,out int io);ThreadPool.SetMinThreads(Math.Min(256,w),Math.Min(256,io));
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,mode)=>
        {
            var p=new MenuEntries957Tests.Player(client);
            try{result=new Story(client,p,mode==1).Play(part.Skip(1).ToArray());}
            finally{Console.WriteLine("AT "+p.last+" faulted="+client.Session.Core.Vm.NativeRestoreFaulted817);foreach(var x in p.Slow.OrderByDescending(x=>double.Parse(x[(x.IndexOf(" ms=")+4)..].Split(' ')[0],System.Globalization.CultureInfo.InvariantCulture)).Take(6))Console.WriteLine("SLOW "+x);}
            p.Detach();
        });
        Console.WriteLine("PASS965_STORY_TEXT "+selection+" "+result);
    }
    private sealed class Story
    {
        private readonly Sys4CanonicalSession s;private readonly Sys4Vm vm;private readonly MenuEntries957Tests.Player p;
        private readonly bool loaded; private bool Running=>loaded||s.RestoredStory964?.Running==true; // loaded: the save itself lies in a story; no further message then, because a choice can follow
        private int clicked=-1,shown;private string script="";private bool entered;
        private readonly byte[] pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];
        internal Story(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player player,bool inStory){loaded=inStory;s=client.Session;vm=s.Core.Vm;p=player;vm.ManagedInstruction+=(_,i)=>{if(!Running)return;entered=true;if(i.Opcode is 0x6E or 0x196)shown++;};}
        private static void Check(bool ok,string why){if(!ok)throw new InvalidDataException("StoryText965: "+why);}
        private string Face=>vm.TryGetGlobalString(0x279,out var f)?f:"";
        private string State=>"node="+s.Fonts!.Session.CurrentNode+" partyNodes="+s.Adv!.PartyNodes.Length+" history="+s.Cold.AdvLayouts.TextHistoryCount;
        private string Hash(){s.CaptureNativeRestorePresentation897(pixels);return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels),0,6);}
        private void Mouse(int button){s.RestoreDeviceInput788!.QueueMouseMessage(button,true);s.RestoreDeviceInput788.QueueMouseMessage(button,false);}
        private void Until(Func<Sys4VmTrace,bool> done,string what,double seconds=60)
        {var clock=System.Diagnostics.Stopwatch.StartNew();while(!done(p.Step()))if(clock.Elapsed.TotalSeconds>seconds)throw new TimeoutException(what+" at "+p.last);}
        private bool Waits(Sys4VmTrace t)=>t.StopLabel=="native-message-wait-pending"&&p.last==script;
        // The next message: acknowledge the present one, wait for another.
        private void Next(int count)
        {
            for(int n=0;n<count;n++)
            {
                clicked=vm.NativeMessageWaitCompletions;Mouse(0);Until(t=>t.StopLabel=="native-message-wait-pending"&&vm.NativeMessageWaitCompletions!=clicked&&Running,"next message");
            }
            script=p.last;Console.WriteLine("MESSAGE "+vm.NativeMessageWaitCompletions+" "+script+" lines="+shown+" "+State);
        }
        private void Table(int entry,int dx=0,int dy=0){var q=CanonicalWorkshop674.Point(p.L,entry,1,5,0x195,0x1F9,0);q[0]+=dx;q[1]+=dy;p.Hover(q);p.Press(false,q);p.Settle();}
        private void History(string name)
        {
            var adv=vm.NativeAdvText!;int before=adv.HistoryRenderCount;string records=adv.InspectCurrentMessageRecords680(),picture=Hash();
            // The button of the message window whose own routine calls HISTORY (0x34).
            var live=s.Closure.Values.Concat(new[]{s.Closure[s.RestoredStory964!.Admitted.Last()]}).Last(x=>x.LogicalId==script).Script;
            var r=vm.MouseRegionState.Regions.Single(r=>r.X>=0&&live.Instructions.Where(i=>i.ByteOffset>=Sys4Header.Size+r.TertiaryTargetWordOffset*4).TakeWhile(i=>i.Opcode!=5).Any(i=>i.Opcode==3&&i.Argument(0).Type==0&&i.Argument(0).RawValue==0x34));
            int x=(r.X+r.Right)/2,y=(r.Y+r.Bottom)/2;p.Stage(new Sys4InputSnapshot(true,false,false,false,x,y));for(int n=0;n<20;n++)p.Step();Mouse(0);
            Until(t=>p.last=="HISTORY.BIN"&&adv.HistoryRenderCount>before,name+" page");string at=p.Settle();Check(p.last=="HISTORY.BIN",name+" stays open: "+at);
            string page=Hash();Check(page!=picture,name+" is drawn");Console.WriteLine("HISTORY "+name+" drawn="+(adv.HistoryRenderCount-before)+" picture="+page+" "+State);
            p.Press(true);Until(Waits,name+" back");string after=adv.InspectCurrentMessageRecords680();
            // Directly behind the change CONFIG2 has cleared the message records and HISTORY draws them again; only the sign is skipped here.
            if(records.EndsWith("records="))Console.WriteLine("HISTORY "+name+" the message had no records before, now "+after.Split(',').Length);
            else Check(after==records,name+": the message is unchanged");
        }
        private void Font(bool authored,bool proportional=false)
        {
            string face=Face;int nodes=s.Adv!.PartyNodes.Length;Mouse(1);Until(t=>p.last=="FELLOW.BIN","menu");p.Settle();
            Table(4);Check(p.last=="CONFIG1.BIN","CONFIG: "+p.last);Table(1);Check(p.last=="CONFIG2.BIN","text page: "+p.last);Table(50);Check(p.last=="SELFONT.BIN","chooser: "+p.last);
            int G(uint k)=>vm.TryGetGlobalInteger(k,out int n)?n:0;var fonts=s.Fonts!.Session.Graph.Catalog;int from=p.L(0x40A),now=p.L(0x410);
            // Rows 4.. show the faces from L40A on, L410 is the present one. Bit 0 of the pitch is set for a fixed face;
            // a proportional one centres its letters and stopped at the next opening bracket before 974.
            int row=Enumerable.Range(4,p.L(0x40F)).First(r=>from+r-4!=now&&(fonts.Pitch(from+r-4)&1)!=0==!proportional);
            
            // Test input: CONFIG2@76F8 draws the waiting sign again only with G306E set, by opcodes 0x83 and 0x82, which are missing. Without
            // it the whole authored change runs, with the redraw of the message in the new font.
            int sign=G(0x306E);if(!authored)vm.SetGlobalInteger(0x306E,0);Table(row,G(0xFD493),G(0xFD494));if(!authored)vm.SetGlobalInteger(0x306E,sign);Check(p.last=="CONFIG2.BIN","chosen: "+p.last);
            Check(Face!=face&&Face.Length>0,"another game font");p.Press(true);p.Settle();if(p.last=="FELLOW.BIN")p.Press(true);Until(Waits,"back to the story"); // CONFIG closes to the first menu page
            foreach(var x in s.RestoreFontSelection838!.Extensions)Console.WriteLine("EXTENSION "+x);Console.WriteLine("FONT row="+row+" changed="+(Face!=face)+" partyNodes="+nodes+">"+s.Adv.PartyNodes.Length+" "+State);
        }
        internal string Play(string[] steps)
        {
            if(!loaded){p.Settle();var point=CanonicalWorkshop674.Point(p.L,2,0xB,0xF,0x19F,0x203,0x267);p.Hover(point);p.Press(false,point);}
            Until(t=>t.StopLabel=="native-message-wait-pending"&&Running,"first message");Next(loaded?0:3);
            foreach(string step in steps)switch(step)
            {
                case "history":case "history2":History(step);Next(1);break;
                case "older":break; // with font: the page directly behind the change, only lines from before it
                case "font":case "fontsign":case "fontprop":{int node=s.Fonts!.Session.CurrentNode;Font(step!="font",step=="fontprop");if(steps.Contains("older"))History("older");Next(loaded?0:3);Check(s.Fonts.Session.CurrentNode!=node,"later lines use the new font");break;}
                case "end":
                {
                    int away=0;clicked=-1;Until(t=>{if(t.StopLabel=="native-message-wait-pending"&&vm.NativeMessageWaitCompletions!=clicked){clicked=vm.NativeMessageWaitCompletions;Mouse(0);}away=entered&&!s.RestoredStory964!.Running&&t.StopOpcode==0xC8&&p.last!="SYSTEM4.BIN"?away+1:0;return away>200;},"end of the story",150);
                    p.Settle();Hash();Check(p.last=="TOWN.BIN"&&pixels.Any(b=>b!=0),"play behind the story: "+p.last);break;
                }
                default:throw new ArgumentException(step);
            }
            Check(!vm.NativeRestoreFaulted817,"session is alive");return "lines="+shown+" at "+p.last;
        }
    }
}
