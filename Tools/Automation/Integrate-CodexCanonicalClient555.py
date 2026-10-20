"""Focused Unity client uses existing canonical graph through GameSession; no route replay."""
from pathlib import Path
import re,json,uuid,hashlib
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/('CodexCanonicalClient555Integration-'+uuid.uuid4().hex);out.mkdir();changes=[]
def edit(rel,pairs):
    p=r/rel;b=p.read_bytes();s=b.decode();q=out/rel;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(b)
    for old,new in pairs:
        matches=list(re.finditer(re.escape(old).replace(r'\n',r'\r?\n'),s));assert len(matches)==1,(rel,old[:80]);m=matches[0];nl='\r\n' if '\r\n' in m.group() else ('\n' if '\n' in m.group() else '\r\n');s=s[:m.start()]+new.replace('\n',nl)+s[m.end():]
    p.write_bytes(s.encode());changes.append(dict(path=rel,before=hashlib.sha256(b).hexdigest(),after=hashlib.sha256(p.read_bytes()).hexdigest()))
edit('Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs',[
    ('        public string failure="";', '        public string failure="";\n        public bool gameSessionClient,gameSessionSameVm;public int gameSessionInitialVmFrames,gameSessionInputCount,gameSessionInputOrdinal,gameSessionFrameCalls;'),
    ('private static Sys4CanonicalSession? session;private static Action? tick;','private static Sys4CanonicalSession? session;private static GameSession? gameClient;private static Action? tick;'),
    ('        var script=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));',
'''        report.gameSessionClient=Array.IndexOf(args,"-canonicalSessionGameSessionClient")>=0;
        Require(!report.gameSessionClient||report.profile=="logo","first GameSession client fixture is LOGO only");
        gameClient=report.gameSessionClient?new GameSession(vfs,1000){InstructionLimitPerFrame=250000}:null;
        var script=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));'''),
    ('            DeviceInput=deviceInput,FallbackInput=new Input(),FallbackBgm=new Bgm(),',
     '            DeviceInput=deviceInput,FallbackInput=new Input(),FallbackBgm=new Bgm(),InputOrdinal=()=>gameClient?.NativeInputOrdinal??0,'),
    ('        live.Start();',
'''        if(gameClient!=null){
            report.gameSessionInitialVmFrames=vm.FrameCount;
            // LOGO has inert fixture input. Production will supply the live snapshot/device adapter;
            // this focused client proves the real VM/frame/retirement owners through GameSession.
            gameClient.AttachCanonicalOwner(new Sys4CanonicalGameSessionOwner(session!,_=>{},RetireCanonicalOwners));
            report.gameSessionSameVm=ReferenceEquals(gameClient.ActiveVm,vm);
        }
        live.Start();'''),
    ('var trace=vm.StepFrame(250000);var vmDone=', 'var trace=gameClient!=null?gameClient.Tick(default).Trace:vm.StepFrame(250000);var vmDone='),
    ('var frame=frames.NativeFrame(movies,()=>vm.TimerState.ObserveNativeManager());var frameDone=',
     'var frame=gameClient!=null?gameClient.PresentCanonicalFrame():frames.NativeFrame(movies,()=>vm.TimerState.ObserveNativeManager());if(gameClient!=null)report.gameSessionFrameCalls++;var frameDone='),
    ('        // Frame budget (user decision 2026-10-14):',
'''        if(gameClient!=null){
            report.gameSessionInputCount=gameClient.RecordedInputs.Count;report.gameSessionInputOrdinal=gameClient.NativeInputOrdinal;
            Same(report.gameSessionSameVm&&gameClient.HasCanonicalSession&&gameClient.Prologue==null,"GameSession owns same canonical VM without legacy prologue");
            Same(report.gameSessionInputCount==report.gameSessionInputOrdinal&&report.gameSessionInputCount==session!.Core.Vm.FrameCount-report.gameSessionInitialVmFrames,"one input ordinal and VM pass per GameSession tick");
            Same(report.gameSessionFrameCalls>0,"native frame owner reached through GameSession");
        }
        // Frame budget (user decision 2026-10-14):'''),
    ('    private static void Exit(int code)\n    {\n        try{session?.Movies?.Dispose();session?.Dispose();bootSound?.Dispose();}catch(Exception e){Debug.LogException(e);code=1;}',
'''    private static void RetireCanonicalOwners(){session?.Movies?.Dispose();session?.Dispose();bootSound?.Dispose();}
    private static void Exit(int code)
    {
        try{
            if(gameClient?.HasCanonicalSession==true){gameClient.EndCanonicalSession();File.WriteAllText(Path.Combine(output,"game-session-retirement555.json"),"{\\"status\\":\\"PASS\\",\\"scope\\":\\"GameSession canonical lease retired movie/device owners through the explicit existing boundary.\\"}");}
            else RetireCanonicalOwners();
        }catch(Exception e){Debug.LogException(e);code=1;}''')])
edit('Tools/Automation/Test-UnityCanonicalSession533.ps1',[
    ('[switch]$SoundLoadTrace)','[switch]$SoundLoadTrace,[switch]$GameSessionClient)'),
    ("if($SoundLoadTrace){$info.ArgumentList.Add('-canonicalSessionSoundLoadTrace')}","if($SoundLoadTrace){$info.ArgumentList.Add('-canonicalSessionSoundLoadTrace')}\nif($GameSessionClient){if($Profile -ne 'logo'){throw 'Initial GameSession client fixture is LOGO only'};$info.ArgumentList.Add('-canonicalSessionGameSessionClient')}"),
    ('soundLoadTrace=[bool]$SoundLoadTrace;unityVersion=', 'soundLoadTrace=[bool]$SoundLoadTrace;gameSessionClient=[bool]$GameSessionClient;unityVersion=')])
(out/'result.json').write_text(json.dumps(dict(status='CLIENT_INTEGRATED_NOT_UNITY_TESTED',changes=changes,scope='Opt-in short LOGO fixture drives real canonical VM/frame/retirement through GameSession and binds journal input ordinal to session history. Inert LOGO fixture input only, no live UI/gameplay/native input or save acceptance; no full battle replay.'),indent=2)+'\n')
print(out.relative_to(r))
