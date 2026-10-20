#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Explicit owned diagnostic only. Config is FIELD focus15 (eq L[2F57],15 at 0xA458) → SE13381, 0xB5(1),
// call-script CONFIG17530 at 0xA4B0. CONFIG sets G[FD431]=0, reads the joystick button count (0x106) into
// G[FD49B] and dispatches pages CONFIG1..5 (17638..17642) on G[FD431] until it is negative. Page hit entries
// 0..4 are the tabs. In FIELD G[0]=4, so a page's Default (entry5, after INITCONFIG/INITCONFIG2/CHECKCONFIG) redraws
// the map units through DRAWCHP; the diagnostic does not press Default (not reversible). Staged mouse input through the guarded
// path is the sole mutation; every changed setting is restored by its own authored control.
internal sealed class CanonicalConfig662:IDisposable
{
    internal const int Focus=15,Config=17530,DrawObj=17556,DrawChp=13362,SelFont=17647,SelFontPage=99,SelFontSleep=0x8CC,FontRow27A=49,FontRow279=50;
    internal static readonly int[] Pages={17638,17639,17640,17641,17642};
    internal static readonly int[] PageWaits={0x67C,0xCE4,0xA98,0xFA0,0xCDC};
    // 0x12E origin bases (rectangles at L[5+4i], insets L[1..4]); CONFIG5 uses its own origin arrays.
    private static readonly (uint X,uint Y)[] Origins={(0x195,0x1F9),(0x195,0x1F9),(0x195,0x1F9),(0x195,0x1F9),(0x325,0x3ED)};
    // CONFIG3 presets: entry = 22 + 4*level + bank, level values 0/2500/5000/7500/10000 (0x2188..0x2374).
    private static readonly int[] PresetValues={0,2500,5000,7500,10000};
    private const int SeBank=2,MusicBank=1,MusicChannel=11;
    internal enum Stage{NotStarted,Click,Await,CloseIdle,ClosePress,CloseRelease,AwaitField,Complete}
    private sealed class Op{internal readonly string Name;internal readonly int Page,Entry,ExpectPage;internal readonly Func<string?> Check;internal Op(string name,int page,int entry,int expectPage,Func<string?> check){Name=name;Page=page;Entry=entry;ExpectPage=expectPage;Check=check;}}
    private readonly Sys4Vm vm;private readonly Sys4ResolvedScript field;private readonly Sys4ResolvedScript[] pages;
    private readonly Sys4Script drawObj,drawChp,selFont;private readonly Func<int> fontExtensions;private string originalFace27A="",originalFace279="";private int fontExtensionsBefore,selFontPublication=-1;private Sys4Instruction? selFontDraw;private readonly Sys4NativeSoundBankProtocol protocol;private readonly Sys4NativeSeManager se;
    private readonly Action<Sys4InputSnapshot> stage;private readonly Func<int> publications;private readonly Action<string> capture;
    private readonly RouteTrace trace;private readonly Action<Sys4Script,Sys4Instruction> observe;
    private readonly Sys4Instruction fieldCall,fieldDraw;private readonly Sys4Instruction[] pageDraws;
    private readonly List<Op> steps=new();private Op? step;private int stepIndex=-1;
    private RouteTableClick? click;private int page,passes,clickPublication,pagePublication=-1,fieldPublication=-1,returnPublication;private long mark,closeMark;
    private int[] closePoint=Array.Empty<int>();private int originalSe=-1,lowered=-1,musicTrack=-1,originalMusic=-1,loweredMusic=-1;
    private Sys4GlobalDataSnapshot? baseline;private string baselineRng="";private bool disposed;
    internal Stage Current{get;private set;}
    internal bool Completed=>Current==Stage.Complete;
    internal string DiagnosticStage=>"Config/page"+page+"/"+(step?.Name??"-")+"/"+Current;
    internal readonly List<string> Events=new();
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Config662: "+why);}
    private static bool Is(Sys4Instruction i,int k,uint type,uint value)=>i.Argument(k).Type==type&&i.Argument(k).RawValue==value;
    internal static void ValidateSource(Sys4ResolvedScript field,Sys4ResolvedScript config,IReadOnlyList<Sys4ResolvedScript> pages)
    {
        Require(field.NumericId==17735&&config.NumericId==Config&&pages.Count==5,"exact FIELD/CONFIG identities");
        Require(field.Script.TryGetInstruction(0xA458,out var focus)&&focus.Opcode==0x5A&&Is(focus,1,9,0x2F57)&&Is(focus,2,0,Focus),"FIELD Config focus15 source contract");
        Require(field.Script.TryGetInstruction(0xA4B0,out var call)&&call.Opcode==3&&Is(call,0,0,Config),"FIELD Config authored call");
        Require(field.Script.TryGetInstruction(0x31528,out var draw)&&draw.Opcode==0x20C,"FIELD return publication contract");
        var c=config.Script;
        Require(c.Instructions.Where(i=>i.Opcode==3).Select(i=>(int)i.Argument(0).RawValue).SequenceEqual(Pages),"CONFIG calls pages 1..5");
        Require(c.TryGetInstruction(0x84,out var pad)&&pad.Opcode==0x106&&Is(pad,0,3,0xFD49B),"CONFIG reads joystick button count into G[FD49B]");
        Require(c.TryGetInstruction(0x594,out var mode)&&mode.Opcode==0x5A&&Is(mode,1,3,0)&&Is(mode,2,0,1),"CONFIG exit G[0]==1 message-window branch");
        for(var p=0;p<5;p++)
        {
            var s=pages[p].Script;Require(pages[p].NumericId==Pages[p],"page identity "+p);
            Require(s.TryGetInstruction(PageWaits[p],out var wait)&&wait.Opcode==0xC8&&wait.Argument(0).RawValue==1&&s.Instructions.Count(i=>i.Opcode==0xC8)==1,"page"+p+" single loop sleep1");
            var hits=s.Instructions.Where(i=>i.Opcode==0x12E).ToArray();
            Require(hits.Length==1&&hits[0].ArgumentCount==8&&Is(hits[0],1,9,1)&&Is(hits[0],4,9,5)&&Is(hits[0],5,9,Origins[p].X)&&Is(hits[0],6,9,Origins[p].Y)&&Is(hits[0],7,9,0),"page"+p+" hit table layout");
            Require(s.Instructions.Count(i=>i.Opcode==0x20C)==1,"page"+p+" single callback publication");
            Require(s.Instructions.Count(i=>i.Opcode==0x51&&Is(i,0,3,0xFD431)&&Is(i,1,0,0)&&Is(i,2,0,1))==1,"page"+p+" single close write G[FD431]=-1");
            Require(s.Instructions.Count(i=>i.Opcode==3&&Is(i,0,0,DrawChp))==1,"page"+p+" single DRAWCHP call");
            // The DRAWCHP routine is reached only from entry5 (Default): INITCONFIG, INITCONFIG2, CHECKCONFIG, then call.
            var calls=s.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0).ToList();var ci=calls.FindIndex(i=>i.Argument(0).RawValue==17644);
            Require(ci>=0&&calls[ci+1].Argument(0).RawValue==17645&&calls[ci+2].Argument(0).RawValue==17646,"page"+p+" Default runs INITCONFIG/INITCONFIG2/CHECKCONFIG");
        }
        var c1=pages[0].Script;
        Require(c1.TryGetInstruction(0x1890,out var reset)&&reset.Opcode==0x136&&Is(reset,0,3,0x321D)&&Is(reset,1,0,1)&&c1.TryGetInstruction(0x1978,out var set)&&set.Opcode==0x135&&Is(set,0,3,0x321D)&&Is(set,1,0,1),"CONFIG1 items12/13 bit1 of G[321D]");
        foreach(var at in new[]{0x18E0,0x19B4})Require(c1.TryGetInstruction(at,out var d)&&d.Opcode==3&&Is(d,0,0,DrawObj),"CONFIG1 DRAWOBJ call @"+at.ToString("X"));
        foreach(var at in new[]{0x18B0,0x1998})Require(c1.TryGetInstruction(at,out var g)&&g.Opcode==0xA0&&Is(g,0,3,0x428C),"CONFIG1 DRAWOBJ gated by G[428C] @"+at.ToString("X"));
        var c3=pages[2].Script;
        for(var level=0;level<5;level++)
        {
            Require(c3.TryGetInstruction(0x2188+0x74*level,out var sub)&&sub.Opcode==0x51&&Is(sub,0,9,0x408)&&Is(sub,1,9,0x3F8)&&Is(sub,2,0,(uint)(22+4*level)),"CONFIG3 preset level"+level+" bank = entry-"+(22+4*level));
            Require(c3.TryGetInstruction(0x21A4+0x74*level,out var vol)&&vol.Opcode==0xC6&&Is(vol,0,9,0x408)&&Is(vol,1,0,(uint)PresetValues[level]),"CONFIG3 preset level"+level+" 0xC6 value");
        }
        Require(c3.TryGetInstruction(0x1F98,out var on)&&on.Opcode==0x51&&Is(on,2,0,14)&&c3.TryGetInstruction(0x1FB4,out var en)&&en.Opcode==0x1BA&&Is(en,0,9,0x408)&&Is(en,1,0,1),"CONFIG3 entries15..17 enable bank entry-14");
        Require(c3.TryGetInstruction(0x2114,out var off)&&off.Opcode==0x51&&Is(off,2,0,18)&&c3.TryGetInstruction(0x2130,out var dis)&&dis.Opcode==0x1BA&&Is(dis,0,9,0x408)&&Is(dis,1,0,0),"CONFIG3 entries19..21 disable bank entry-18");
        // 663: Overall On (entry14) / Overall Off (entry18) set banks1..3 together.
        foreach(var (entry,at,sites,value) in new[]{(14u,0x1E90,new[]{0x1EC8,0x1EDC,0x1EF0},1u),(18u,0x205C,new[]{0x2094,0x20A8,0x20BC},0u)})
        {
            Require(c3.TryGetInstruction(at,out var eq)&&eq.Opcode==0x5A&&Is(eq,2,0,entry),"CONFIG3 Overall entry"+entry);
            for(var b=0;b<3;b++)Require(c3.TryGetInstruction(sites[b],out var x)&&x.Opcode==0x1BA&&Is(x,0,0,(uint)(b+1))&&Is(x,1,0,value),"CONFIG3 Overall entry"+entry+" bank"+(b+1));
        }
    }
    internal CanonicalConfig662(Sys4Vm vm,Sys4ResolvedScript field,Sys4ResolvedScript config,IReadOnlyList<Sys4ResolvedScript> pages,Func<int,Sys4ResolvedScript?> script,
        Sys4NativeSoundBankProtocol protocol,Sys4NativeSeManager se,Action<Sys4InputSnapshot> stage,Func<int> publications,Action<string> capture,Func<int>? fontExtensions=null)
    {
        ValidateSource(field,config,pages);
        Sys4Script Need(int id){var r=script(id);Require(r!=null&&r.NumericId==id,"prepared script "+id);return r!.Script;}
        drawObj=Need(DrawObj);drawChp=Need(DrawChp);selFont=Need(SelFont);this.fontExtensions=fontExtensions??(()=>0);
        Require(selFont.TryGetInstruction(0x8F0,out var selDraw)&&selDraw.Opcode==0x20C,"SELFONT callback publication 0x8F0");selFontDraw=selDraw;
        this.vm=vm;this.field=field;this.pages=pages.ToArray();this.protocol=protocol;this.se=se;this.stage=stage;this.publications=publications;this.capture=capture;
        field.Script.TryGetInstruction(0xA4B0,out fieldCall!);field.Script.TryGetInstruction(0x31528,out fieldDraw!);
        pageDraws=this.pages.Select(x=>x.Script.Instructions.Single(i=>i.Opcode==0x20C)).ToArray();
        trace=new RouteTrace(vm);
        // Only the awaited page's own callback publication counts (a leaving page publishes once more on the tab release).
        observe=(source,instruction)=>{if(instruction.Opcode==0x20C){if(ReferenceEquals(instruction,selFontDraw))selFontPublication=publications();else if(page<pageDraws.Length&&ReferenceEquals(instruction,pageDraws[page]))pagePublication=publications();else if(ReferenceEquals(instruction,fieldDraw))fieldPublication=publications();}};
        vm.ManagedInstruction+=observe;
    }
    private int G(uint key)=>vm.TryGetGlobalInteger(key,out var value)?value:0;
    private string GS(uint key)=>vm.TryGetGlobalString(key,out var value)?value:"";
    private bool AtSelFont(Sys4VmTrace pass)=>vm.IsExecutingScript(selFont)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,SelFontSleep);
    // SELFONT 0x12E at 0xD64: rectangles L5+4i, insets L1..4, origins L195/L1F9, count L0; it tests cursor - (G[FD493],G[FD494]).
    // Entries 4.. are the visible face rows (L40F of them); the current face's row is L3F8 on entry.
    private int[] SelFontPoint(int entry)
    {
        var p=PointAt(entry,0x195,0x1F9);return new[]{checked(p[0]+G(0xFD493)),checked(p[1]+G(0xFD494))};
    }
    private int SelFontTarget()
    {
        var rowsKnown=vm.TryGetLocalInteger(0x40F,out var rows);var currentKnown=vm.TryGetLocalInteger(0x3F8,out var current);
        Require(rowsKnown&&rows>=2&&currentKnown,"SELFONT visible rows and current row");
        return current==4?5:4;
    }
    private string Rng()=>vm.RandomState+"/"+vm.RandomModuloCount+"/"+vm.RandomPhase+"/"+vm.LastRandomValue;
    private int Bank(int bank){Require(vm.AudioState.TryGetNativeVolumeBank(bank,out var v),"volume bank "+bank);return v;}
    private int Enable(int bank){Require(vm.AudioState.TryGetNativeEnableBank(bank,out var v),"enable bank "+bank);return v;}
    private string? SeChannels(int value)=>Enumerable.Range(0,10).All(c=>protocol.ReadBaseVolume(c)==value)?null:"SE channel base volumes "+string.Join(",",Enumerable.Range(0,10).Select(protocol.ReadBaseVolume))+" != "+value;
    // Stored sound_Music, 0xC7 bank1 and the retained desired track (+A5038) across the selector change.
    private string? Music(int stored,int enabled)
    {
        Require(vm.AudioState.TryGetNativeStoredMusic(out var actual),"canonical stored music");
        var track=vm.AudioState.NativeBgm?.DesiredTrack??-1;
        return actual==stored&&Enable(1)==enabled&&track==musicTrack?null:"music stored "+actual+" enable "+Enable(1)+" track "+track+" != "+stored+"/"+enabled+"/"+musicTrack;
    }
    private int Geometry(uint index)
    {
        if(vm.TryGetLocalInteger(index,out var value))return value;
        Require(index>=1&&index<=4,"authored page geometry cell missing: "+index);
        return 0;
    }
    private int[] Point(int entry)=>PointAt(entry,Origins[page].X,Origins[page].Y);
    private int[] PointAt(int entry,uint ox,uint oy)
    {
        Require(entry>=0&&entry<Geometry(0),"entry inside authored hit table");uint i=(uint)entry,r=5+4*i;
        long left=(long)Geometry(ox+i)+Geometry(r)-Geometry(2),right=(long)Geometry(ox+i)+Geometry(r+1)-Geometry(1);
        long top=(long)Geometry(oy+i)+Geometry(r+2)-Geometry(4),bottom=(long)Geometry(oy+i)+Geometry(r+3)-Geometry(3);
        Require(left<=right&&top<=bottom,"nonempty authored hit rectangle "+entry);
        return new[]{checked((int)(left+(right-left)/2)),checked((int)(top+(bottom-top)/2))};
    }
    private bool AtField(Sys4VmTrace pass)=>vm.IsExecutingScript(field.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x5284);
    private bool AtPage(Sys4VmTrace pass,int p)=>vm.IsExecutingScript(pages[p].Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,PageWaits[p]);
    internal void Begin(Sys4VmTrace pass)
    {
        Require(Current==Stage.NotStarted&&!disposed&&AtField(pass),"one-shot begin at controllable FIELD");
        Require(G(0)==4,"FIELD runs with G[0]=4 (page exits redraw through DRAWCHP)");
        baseline=vm.CaptureGlobalDataSnapshot();baselineRng=Rng();
        var point=CanonicalPartyEntry623.ReadFieldPoint(vm,Focus);
        steps.Add(new Op("open",-1,Focus,0,()=>trace.LastCall.TryGetValue(Config,out var actual)&&ReferenceEquals(actual,fieldCall)?null:"CONFIG not entered through FIELD 0xA4B0"));
        steps.Add(new Op("basic-objects-set",0,13,0,()=>(G(0x321D)&2)!=0&&trace.Ran(drawObj,mark)?null:"item13 set bit1 + DRAWOBJ"));
        steps.Add(new Op("basic-objects-restore",0,12,0,()=>(G(0x321D)&2)==0&&trace.Ran(drawObj,mark)?null:"item12 clear bit1 + DRAWOBJ"));
        steps.Add(new Op("text",0,1,1,()=>null));
        // Pre-change channel base volumes are recorded, not asserted: the session may not have run a 0xC6 SE write yet.
        steps.Add(new Op("audio",1,2,2,()=>{originalSe=Bank(SeBank);musicTrack=vm.AudioState.NativeBgm?.DesiredTrack??-1;originalMusic=Bank(MusicBank);return Array.IndexOf(PresetValues,originalSe)<0||Array.IndexOf(PresetValues,originalMusic)<0?"SE bank "+originalSe+" is not an authored preset":null;}));
        steps.Add(new Op("audio-se-volume-change",2,-1,2,()=>Bank(SeBank)==lowered?SeChannels(lowered):"SE bank "+Bank(SeBank)+" != "+lowered));
        steps.Add(new Op("audio-se-volume-restore",2,-2,2,()=>Bank(SeBank)==originalSe?SeChannels(originalSe):"SE bank not restored"));
        steps.Add(new Op("audio-se-off",2,20,2,()=>Enable(SeBank)==0&&se.Enabled414==0?null:"SE disable"));
        steps.Add(new Op("audio-se-on",2,16,2,()=>Enable(SeBank)!=0&&se.Enabled414==1?null:"SE enable"));
        // 663: Music Off/On (entries19/15) and Overall Off/On (18/14) through 004083C0 on the music base selector.
        steps.Add(new Op("audio-music-off",2,19,2,()=>Bank(MusicBank)==originalMusic?Music(-1,0):"0xC5 music volume while off "+Bank(MusicBank)+" != stored "+originalMusic));
        // 663B (user-reported): a Background Music volume set while music is off must survive re-enable (00469DF0 paired write).
        steps.Add(new Op("audio-music-volume-while-off",2,-3,2,()=>Bank(MusicBank)==loweredMusic&&protocol.ReadBaseVolume(MusicChannel)==loweredMusic?Music(-1,0):"music volume while off "+Bank(MusicBank)+"/ch11 "+protocol.ReadBaseVolume(MusicChannel)+" != "+loweredMusic));
        steps.Add(new Op("audio-music-on",2,15,2,()=>Bank(MusicBank)==loweredMusic&&protocol.ReadBaseVolume(MusicChannel)==loweredMusic?Music(2,1):"music on volume "+Bank(MusicBank)+"/ch11 "+protocol.ReadBaseVolume(MusicChannel)+" != "+loweredMusic));
        steps.Add(new Op("audio-music-volume-restore",2,-4,2,()=>Bank(MusicBank)==originalMusic&&protocol.ReadBaseVolume(MusicChannel)==originalMusic?Music(2,1):"music volume not restored"));
        steps.Add(new Op("audio-overall-off",2,18,2,()=>Music(-1,0)??(Enable(SeBank)==0&&se.Enabled414==0&&Enable(3)==0&&vm.VoiceTextPlaybackState.NativeField14914==0?null:"Overall Off SE/voice")));
        steps.Add(new Op("audio-overall-on",2,14,2,()=>Music(2,1)??(Enable(SeBank)!=0&&se.Enabled414==1&&Enable(3)!=0&&vm.VoiceTextPlaybackState.NativeField14914==1?null:"Overall On SE/voice")));
        // 664 font chooser (after the audio steps: its Default also restores audio defaults): CONFIG2 row 49 (face 0x27A) opens SELFONT17647;
        // a visible row other than the current face selects it and returns; Default (entry5) restores the patched-script faces. Faces are
        // prepared at selection time by the development font selection owner.
        steps.Add(new Op("text-again",2,1,1,()=>null));
        steps.Add(new Op("text-font-open",1,FontRow27A,SelFontPage,()=>null));
        steps.Add(new Op("text-font-select",SelFontPage,-11,1,()=>{var f=GS(0x27A);return f.Length>0&&f!=originalFace27A&&fontExtensions()>fontExtensionsBefore?null:"face 0x27A after selection '"+(f==originalFace27A?"unchanged":"changed")+"' extensions "+fontExtensionsBefore+"->"+fontExtensions();}));
        steps.Add(new Op("text-font-default",1,5,1,()=>GS(0x27A)==originalFace27A?null:"Default did not restore face 0x27A"));
        // Row 50 (Game font 0x279, the message-window face of the sample and the ADV text): same chooser, same restore.
        steps.Add(new Op("text-gamefont-open",1,FontRow279,SelFontPage,()=>null));
        steps.Add(new Op("text-gamefont-select",SelFontPage,-11,1,()=>{var f=GS(0x279);return f.Length>0&&f!=originalFace279&&fontExtensions()>fontExtensionsBefore?null:"face 0x279 after selection '"+(f==originalFace279?"unchanged":"changed")+"' extensions "+fontExtensionsBefore+"->"+fontExtensions();}));
        steps.Add(new Op("text-gamefont-default",1,5,1,()=>GS(0x279)==originalFace279&&GS(0x27A)==originalFace27A?null:"Default did not restore faces 0x279/0x27A"));
        steps.Add(new Op("character",1,3,3,()=>null));
        steps.Add(new Op("gamepad",3,4,-1,()=>null));
        Events.Add("live-FIELD-Config15:"+point[0]+","+point[1]+" rng="+baselineRng+" G321D="+G(0x321D)+" G428C="+G(0x428C));
        Start(0,point);
    }
    private void Start(int index,int[]? fieldPoint=null)
    {
        stepIndex=index;step=steps[index];
        int entry=step.Entry;
        if(entry==-1){lowered=originalSe==2500?5000:2500;entry=22+4*Array.IndexOf(PresetValues,lowered)+SeBank;}
        else if(entry==-2)entry=22+4*Array.IndexOf(PresetValues,originalSe)+SeBank;
        else if(entry==-3){loweredMusic=originalMusic==2500?5000:2500;entry=22+4*Array.IndexOf(PresetValues,loweredMusic)+MusicBank;}
        else if(entry==-4)entry=22+4*Array.IndexOf(PresetValues,originalMusic)+MusicBank;
        if(step.Name is "text-font-open" or "text-gamefont-open"){originalFace27A=GS(0x27A);originalFace279=GS(0x279);fontExtensionsBefore=fontExtensions();}
        var offX=0;var offY=0;int[] point;
        if(entry==-11){entry=SelFontTarget();point=SelFontPoint(entry);offX=G(0xFD493);offY=G(0xFD494);}
        else point=fieldPoint??Point(entry);
        click=new RouteTableClick("Config662 "+step.Name,point,entry,1,stage,offX,offY);clickPublication=publications();mark=trace.Count;
        Current=Stage.Click;click.Step(vm,trace,passes,false);
    }
    internal void Step(Sys4VmTrace pass)
    {
        Require(!disposed&&!Completed&&Current!=Stage.NotStarted,"active diagnostic required");
        Require(pass.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal VM");
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(pass)||Sys4CanonicalMovieStack.IsBlockedHostPass(pass)||CanonicalRoutePass570.IsEmptyShortSleepPoll(pass))return;
        Require(++passes<=60000,"bounded diagnostic pass budget");
        switch(Current)
        {
            case Stage.Click:
                click!.Step(vm,trace,passes);
                if(click.Complete){Events.AddRange(click.Events.Select(e=>step!.Name+":"+e));Current=Stage.Await;}
                break;
            case Stage.Await:
                {
                    var expect=step!.ExpectPage;
                    // Gamepad tab: CONFIG5 when a joystick reported buttons (G[FD49B]!=0), otherwise CONFIG4 stays.
                    if(expect==-1)expect=G(0xFD49B)!=0?4:3;
                    if(expect==SelFontPage)
                    {
                        // SELFONT's own callback publication (0x20C at 0x8F0) after the click, then one more presented frame.
                        if(AtSelFont(pass)&&selFontPublication>=clickPublication&&publications()>selFontPublication)
                        {
                            Events.Add(step.Name+":selfont-waiting face27A="+originalFace27A.Length+"ch extensions="+fontExtensions());capture("config-"+step.Name);
                            page=SelFontPage;Start(stepIndex+1);
                        }
                        break;
                    }
                    if(expect!=page){page=expect;pagePublication=-1;}
                    if(AtPage(pass,page)&&pagePublication>=clickPublication&&publications()>pagePublication)
                    {
                        Require(trace.Ran(pages[page].Script,mark)||step.Page==page,"page"+page+" executed");
                        Require(G(0xFD431)==page,"G[FD431]=="+page+" after "+step.Name);
                        var problem=step.Check();Require(problem==null,step.Name+": "+problem);
                        Events.Add(step.Name+":page"+page+"-published"+(step.Name=="open"?" FD49B="+G(0xFD49B):"")+(step.Name=="audio"?" banks="+string.Join("/",Enumerable.Range(0,4).Select(Bank))+" enables="+string.Join("/",Enumerable.Range(1,3).Select(Enable))+" seBase="+string.Join(",",Enumerable.Range(0,13).Select(protocol.ReadBaseVolume))+" master530="+protocol.Master530+" se414="+se.Enabled414:"")+(step.Name.StartsWith("audio-se-volume")?" se="+Bank(SeBank)+" master530="+protocol.Master530:"")+(step.Name.StartsWith("audio-music")||step.Name.StartsWith("audio-overall")?" music="+Bank(MusicBank)+" ch11="+protocol.ReadBaseVolume(MusicChannel)+" track="+musicTrack+" enables="+string.Join("/",Enumerable.Range(1,3).Select(Enable)):""));
                        capture("config-"+step.Name);
                        if(stepIndex+1<steps.Count)Start(stepIndex+1);
                        else{closePoint=Point(page);stage(new Sys4InputSnapshot(true,false,false,false,closePoint[0],closePoint[1]));mark=trace.Count;Current=Stage.CloseIdle;}
                    }
                }
                break;
            case Stage.CloseIdle:if(AtPage(pass,page)&&trace.Since(mark,0x108)){stage(new Sys4InputSnapshot(true,false,true,false,closePoint[0],closePoint[1]));mark=trace.Count;Current=Stage.ClosePress;}break;
            case Stage.ClosePress:if(trace.Since(mark,0x108)){stage(new Sys4InputSnapshot(true,false,false,false,closePoint[0],closePoint[1]));mark=trace.Count;closeMark=mark;returnPublication=publications();Current=Stage.CloseRelease;}break;
            case Stage.CloseRelease:if(trace.Since(mark,0x108)){Events.Add("page"+page+":right-release-sampled");Current=Stage.AwaitField;}break;
            case Stage.AwaitField:
                if(AtField(pass)&&fieldPublication>=returnPublication&&publications()>fieldPublication)FinishField();
                break;
        }
    }
    private void FinishField()
    {
        var after=vm.CaptureGlobalDataSnapshot();var diff=CanonicalInfo660.Diff(baseline!,after);
        var materialized=diff.Where(k=>k.EndsWith(":->0")).ToList();var changed=diff.Except(materialized).ToList();
        Events.Add("authored-Config-right-close-returned-FIELD FD431="+G(0xFD431)+" G321D="+G(0x321D)+" se="+Bank(SeBank)+"/"+Enable(SeBank)+" globalsChanged="+diff.Count+" unwrittenToZero="+materialized.Count+
            (materialized.Count==0?"":" zeroRanges="+CanonicalInfo660.Ranges(materialized))+" valueChanges="+changed.Count+(changed.Count==0?"":" keys="+string.Join(",",changed))+" rngUnchanged="+(Rng()==baselineRng));
        capture("config-field-return");Current=Stage.Complete;Dispose();
    }
    public void Dispose(){if(disposed)return;vm.ManagedInstruction-=observe;trace.Detach();disposed=true;}
}
}
