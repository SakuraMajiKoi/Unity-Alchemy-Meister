"""C020 diagnostic observation only: same parsed bytes and normal timed schedule."""
from pathlib import Path
import json,hashlib,uuid
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/('CodexCompactInput548Integration-'+uuid.uuid4().hex);out.mkdir()
paths=['Ported Game/Assets/Scripts/Sys4CanonicalScriptClosure.cs','Ported Game/Assets/Scripts/Sys4CanonicalSession.cs','Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs']
def sha(b):return hashlib.sha256(b).hexdigest()
changes=[]
def edit(name,old,new):
    p=r/name;b=p.read_bytes();s=b.decode('utf-8');nl='\r\n' if '\r\n' in s else '\n'
    old=old.replace('\n',nl);new=new.replace('\n',nl);assert s.count(old)==1,(name,old[:60])
    if not (out/p.name).exists():(out/p.name).write_bytes(b)
    p.write_bytes(s.replace(old,new).encode('utf-8'))
closure,session,editor=paths
edit(closure,'    // The literal call-script resource authored at a SYSTEM4 byte offset.','''    // Optional diagnostic observer sees the exact buffer just parsed, not a later VFS re-read.
    // It is absent from normal hosts; observers must treat the buffer as read-only.
    internal static Sys4ResolvedScript ReadInput(int id, IReadOnlyVfs vfs, Action<int,VfsEntry,byte[],Sys4Script>? observed = null)
    {
        var entry = vfs.ResolveNumeric(id); var bytes = entry.ReadAllBytes();
        var script = Sys4ScriptParser.Parse(bytes); observed?.Invoke(id, entry, bytes, script);
        return new Sys4ResolvedScript(id, entry.LogicalId, script);
    }

    // The literal call-script resource authored at a SYSTEM4 byte offset.''')
edit(closure,'        internal int OpResource, InitResource, TitleResource;','''        internal int OpResource, InitResource, TitleResource;
        internal Action<int,VfsEntry,byte[],Sys4Script>? ScriptParsed;''')
edit(closure,'            var entry = vfs.ResolveNumeric(id); var resolved = new Sys4ResolvedScript(id, entry.LogicalId, Sys4ScriptParser.Parse(entry.ReadAllBytes())); scripts.Add(id, resolved); return resolved;',
    '            var resolved = ReadInput(id, vfs, o.ScriptParsed); scripts.Add(id, resolved); return resolved;')
edit(session,'        internal Action? BeforeScenarioLoad; internal Action<Sys4CanonicalAdvText.ScenarioLoad>? ScenarioLoaded;','''        internal Action? BeforeScenarioLoad; internal Action<Sys4CanonicalAdvText.ScenarioLoad>? ScenarioLoaded;
        internal Action<int,VfsEntry,byte[],Sys4Script>? ScriptParsed;''')
edit(session,'                FollowOp = o.FollowOp, FollowTitle = o.FollowTitle, PrepareTitleImages = o.PrepareTitleImages, FollowConfig = o.FollowConfig, OpResource = s.OpResource, InitResource = s.InitResource, TitleResource = s.TitleResource',
    '                FollowOp = o.FollowOp, FollowTitle = o.FollowTitle, PrepareTitleImages = o.PrepareTitleImages, FollowConfig = o.FollowConfig, OpResource = s.OpResource, InitResource = s.InitResource, TitleResource = s.TitleResource, ScriptParsed = s.ScriptParsed')
edit(editor,'    [Serializable] private sealed class CaptureFile{public string status="",scope="";public int keepEvery;public List<CaptureRow> rows=new();public List<string> marks=new(),movieTiming=new(),passes=new();}',
'''    [Serializable] private sealed class ParsedInput{public int resource,length,instructions;public long offset;public string logicalId="",kind="",path="",sha256="";}
    [Serializable] private sealed class TimedPoint{public int nextSample,pass,offset,cursor,records;public uint opcode;public ulong virtualMs;public bool[] localPresent=Array.Empty<bool>();public int[] localValues=Array.Empty<int>();public int timestamp,onTime,overdue;public bool recordPresent;}
    [Serializable] private sealed class CaptureFile{public string status="",scope="";public int keepEvery;public List<CaptureRow> rows=new();public List<string> marks=new(),movieTiming=new(),passes=new();public List<ParsedInput> inputs=new();public List<TimedPoint> timedPoints=new();}''')
anchor='        Action<Sys4Script,Sys4Instruction> capMark=(sc,ins)=>{if(!battleCaptureOn||!ReferenceEquals(sc,capBtl)||!capOps.Contains(ins.Opcode)||capture539.marks.Count>=6000)return;'
edit(editor,anchor,'''        Action<Sys4Script,Sys4Instruction> capMark=(sc,ins)=>{
            if(battleCaptureOn&&ReferenceEquals(sc,capBtl)&&ins.Opcode is 0xd3 or 0xd4 or 0xd5&&capture539.timedPoints.Count<6000){
                // Already-held values only: no host clock sample, VM write or BeforeInstruction subscription.
                var v=session!.Core.Vm;var point=new TimedPoint{nextSample=capture539.rows.Count,pass=report.continuationPasses+1,offset=ins.ByteOffset,opcode=ins.Opcode,virtualMs=v.TimerState.VirtualTimeMilliseconds,
                    cursor=v.TextState.NativeField63984,records=v.TextState.TimedBranches.Count,localPresent=new bool[4],localValues=new int[4]};
                var slots=new uint[]{0x1001,0x1002,0x101d,0x101e};for(var k=0;k<slots.Length;k++)point.localPresent[k]=v.TryGetLocalInteger(slots[k],out point.localValues[k]);
                if(point.cursor>=0&&point.cursor<point.records){var rec=v.TextState.TimedBranches[point.cursor];point.recordPresent=true;point.timestamp=rec.Timestamp;point.onTime=rec.OnTimeTarget;point.overdue=rec.OverdueTarget;}
                capture539.timedPoints.Add(point);}
            if(!battleCaptureOn||!ReferenceEquals(sc,capBtl)||!capOps.Contains(ins.Opcode)||capture539.marks.Count>=6000)return;''')
edit(editor,'            Vfs=vfs,System4=script,Settings=settings,DrawMode=mode!.Value,Op=opScript,OpResource=report.opScriptResource,Title=titleScript,InitResource=report.initResource,TitleResource=report.titleResource,',
'''            Vfs=vfs,System4=script,Settings=settings,DrawMode=mode!.Value,Op=opScript,OpResource=report.opScriptResource,Title=titleScript,InitResource=report.initResource,TitleResource=report.titleResource,
            ScriptParsed=battleCapture?(id,entry,bytes,parsed)=>{if(id!=Sys4CanonicalMapImages.Btl)return;using var digest=SHA256.Create();
                capture539.inputs.Add(new ParsedInput{resource=id,logicalId=entry.LogicalId,length=bytes.Length,instructions=parsed.Instructions.Count,kind=entry.SourceKind.ToString(),
                    path=entry.SourcePath,offset=entry.Offset,sha256=BitConverter.ToString(digest.ComputeHash(bytes)).Replace("-","").ToLowerInvariant()});}:null,''')
edit(editor,'if(battleCapture&&report.captureStartPass<0){capBtl=session!.Closure[Sys4CanonicalMapImages.Btl].Script;battleCaptureOn=true;',
    'if(battleCapture&&report.captureStartPass<0){capBtl=session!.Closure[Sys4CanonicalMapImages.Btl].Script;Require(capture539.inputs.Count==1&&capture539.inputs[0].logicalId=="BTL.BIN","one exact parsed BTL input identity before capture");battleCaptureOn=true;')
for name in paths:
    p=r/name;changes.append(dict(path=name,beforeSha256=sha((out/p.name).read_bytes()),afterSha256=sha(p.read_bytes())))
with (out/'result.json').open('x',encoding='utf-8') as f:json.dump(dict(status='SOURCE_APPLIED_NOT_TESTED',scope='Optional exact-read observer and bounded D3/D4/D5 before-dispatch numeric diagnostics only; no VM routing/waits/clock samples changed. Integer kernel instructions are not individually observable and are not claimed as marks.',sources=changes,limits='Observer overhead and Unity integration require checks. Earlier timing reports stay immutable. Local presence distinct from zero; slot order1001,1002,101D,101E. Marks are before-instruction, not proven callback result.'),f,indent=2)
print(out.relative_to(r))
