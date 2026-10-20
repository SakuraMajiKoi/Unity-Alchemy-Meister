"""Preserve before bytes and connect canonical owner to existing GameSession API."""
from pathlib import Path
import json,hashlib,uuid,re
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/('CodexCanonicalGameSession555Integration-'+uuid.uuid4().hex);out.mkdir();(out/'integration.py').write_bytes(Path(__file__).read_bytes());changes=[]
def edit(rel,pairs):
    p=r/rel;b=p.read_bytes();s=b.decode();nl='\r\n' if '\r\n' in s else '\n';q=out/rel;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(b)
    for old,new in pairs:
        pattern=re.escape(old).replace(r'\n',r'\r?\n');matches=list(re.finditer(pattern,s));assert len(matches)==1,(rel,old[:60])
        m=matches[0];localNl='\r\n' if '\r\n' in m.group() else ('\n' if '\n' in m.group() else nl)
        s=s[:m.start()]+new.replace('\n',localNl)+s[m.end():]
    p.write_bytes(s.encode());changes.append(dict(path=rel,before=hashlib.sha256(b).hexdigest(),after=hashlib.sha256(p.read_bytes()).hexdigest()))
edit('Ported Game/Assets/Scripts/GameSession.cs',[
    ('    PrologueReady\n}','    PrologueReady,\n    Canonical\n}'),
    ('    private readonly IReadOnlyVfs _vfs;',
'''    private readonly IReadOnlyVfs _vfs;
    private ICanonicalGameSessionOwner? _canonicalOwner;
    public bool HasCanonicalSession=>_canonicalOwner!=null;
    public Sys4Vm? ActiveVm=>_canonicalOwner?.Vm??Prologue?.Vm;
    internal int NativeInputOrdinal=>_hostInputOrdinal;
    internal void AttachCanonicalOwner(ICanonicalGameSessionOwner owner)
    {
        if(owner==null)throw new ArgumentNullException(nameof(owner));
        if(_canonicalOwner!=null||Prologue!=null||Configuration!=null||EushullyRoom!=null||_nativePresentation!=null)
            throw new InvalidOperationException("Canonical adoption requires an inactive GameSession.");
        if(_hostInputOrdinal!=0||_recordedInputs.Count!=0||_recordedHostEvents.Count!=0)
            throw new InvalidOperationException("Canonical adoption requires a fresh input/journal epoch.");
        if(!ReferenceEquals(owner.Vfs,_vfs))throw new InvalidOperationException("Canonical owner must use this session's VFS.");
        _canonicalOwner=owner;Screen=GameScreen.Canonical;
    }
    internal Sys4CanonicalFrameHost.GatedResult? PresentCanonicalFrame()
        =>(_canonicalOwner??throw new InvalidOperationException("No canonical session.")).PresentFrame();
    internal void EndCanonicalSession()
    {
        if(_canonicalOwner==null)return;
        _canonicalOwner.Dispose(); // retain the failed owner if retirement is not proven.
        _canonicalOwner=null;Screen=GameScreen.Title;
    }
    private void RequireLegacySessionEntry()
    {if(_canonicalOwner!=null)throw new InvalidOperationException("Canonical script scheduling owns this session; legacy entry is unavailable.");}'''),
    ('    internal void ValidateNativeSavePolicy()\n    {',
'''    internal void ValidateNativeSavePolicy()
    {
        if(_canonicalOwner!=null)throw new InvalidOperationException("Canonical owner checkpoint/versioning is not yet integrated; saving is unavailable.");'''),
    ('    public Sys4VmTrace StepFrame(int stepLimit = 100000)\n    {\n        if (Prologue == null)',
'''    public Sys4VmTrace StepFrame(int stepLimit = 100000)
    {
        if(_canonicalOwner!=null)return _canonicalOwner.StepFrame(stepLimit);
        if (Prologue == null)'''),
    ('    public GameTickResult Tick(Sys4InputSnapshot input)\n    {',
'''    public GameTickResult Tick(Sys4InputSnapshot input)
    {
        if(_canonicalOwner!=null)
        {
            if(_canonicalOwner.Vm.FrameCount>=FrameLimit)
                throw new InvalidOperationException("Canonical frame limit reached before next pass.");
            if(_recordInputHistory)_recordedInputs.Add(input);
            _hostInputOrdinal++;_canonicalOwner.ApplyInput(input);
            var canonicalTrace=_canonicalOwner.StepFrame(InstructionLimitPerFrame);
            var advanced=canonicalTrace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit;
            return new GameTickResult(advanced?GameTickStatus.Advanced:GameTickStatus.Terminal,canonicalTrace,
                advanced?"canonical host pass completed":$"canonical VM stopped with {canonicalTrace.StopReason}");
        }''')])
# Guard each legacy entry before it can read assets, dispose owners or transplant state.
p=r/'Ported Game/Assets/Scripts/GameSession.cs';s=p.read_bytes().decode();nl='\r\n' if '\r\n' in s else '\n'
import re
names=['StartNewGame','StartConfiguration','StartEushullyRoom']
guards=[]
for name in names:
    matches=list(re.finditer(r'(public\s+[^\r\n]+\b'+name+r'\([^)]*\)\s*\{)',s))
    for m in reversed(matches):s=s[:m.end()]+nl+'        RequireLegacySessionEntry();'+s[m.end():];guards.append(name)
assert 'StartNewGame' in guards and 'StartConfiguration' in guards
p.write_bytes(s.encode())
edit('Ported Game/Assets/Scripts/Sys4CanonicalSession.cs',[
    ('        internal Func<Sys4Vm, WorkspaceHostClockJournal.Clock> Clock = null!;', '        internal Func<int> InputOrdinal = () => 0; // fixture default; production client supplies GameSession ordinal\n        internal Func<Sys4Vm, WorkspaceHostClockJournal.Clock> Clock = null!;'),
    ('    private Seams seams = null!; private Options options = null!;','    private Seams seams = null!; private Options options = null!;\n    internal IReadOnlyVfs Vfs=>seams.Vfs;')])
p=r/'Ported Game/Assets/Scripts/Sys4CanonicalSession.cs';s=p.read_bytes().decode();assert 'Bind(() => 0)' in s
s=s.replace('Bind(() => 0)','Bind(s.InputOrdinal)').replace('BindInput(() => 0,','BindInput(s.InputOrdinal,').replace('BindBgm(() => 0,','BindBgm(s.InputOrdinal,')
p.write_bytes(s.encode())
(out/'result.json').write_text(json.dumps(dict(status='INTEGRATED_NOT_TESTED',changes=changes,legacyEntryGuards=guards,scope='Canonical VM/owner adoption by reference; native frame owner reused; no legacy bootstrap/global transplant, synthetic time advancement or legacy input latch on canonical Tick. Existing record inputs/GameTickResult reused. Canonical save fails before output until complete owner versioning. Frontend/default production activation still requires focused Unity/client proof.'),indent=2)+'\n')
print(out.relative_to(r))
