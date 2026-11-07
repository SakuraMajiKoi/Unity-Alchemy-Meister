from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/Room698';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
base=r/'Tools/Artifacts/Frontend576/CodexReplay697A/Sources';prefix=Path('Ported Game/Assets/Scripts')
facts=[]
for name,replacements in [
 ('Sys4NativeAdvText.cs',[('ReadNativePresentation698(script,instruction.Argument(1),out error)','ReadString(script,instruction.Argument(1),out error)'),('ReadNativePresentation698(script,instruction.Argument(2),out error,ruby:true)','ReadString(script,instruction.Argument(2),out error)')]),
 ('Sys4Vm.NativeText.cs',[('ReadNativePresentation698(script, instruction.Argument(3), out error)','ReadString(script, instruction.Argument(3), out error)')])]:
 p=r/prefix/name;s=p.read_text(encoding='utf-8')
 for old,new in replacements:s=s.replace(old,new)
 assert s==(base/prefix/name).read_text(encoding='utf-8'),name
 facts.append(dict(path=p.relative_to(r).as_posix(),sha256=sha(p),fact='Only native presentation operand reader call sites changed; inverse substitution equals697A. Default-null hook delegates to original ReadString.'))
p=r/prefix/'Sys4CanonicalRegisteredSources.cs';s=p.read_text(encoding='utf-8');old=(base/prefix/p.name).read_text(encoding='utf-8')
start='    internal bool CanPrepareCold(int resource)';end='    internal IReadOnlyVfs Guard(IReadOnlyVfs vfs)'
assert s[s.index(start):]==old[old.index(start):]
facts.append(dict(path=p.relative_to(r).as_posix(),sha256=sha(p),fact='CanPrepareCold, DemandNumeric and entire guarded VFS/logical-alias namespace wrapper unchanged exactly from697A. First-entry reader is separate, exact-origin/id/hash scoped.'))
p=r/prefix/'Sys4CanonicalReplayPlayback698.cs';s=p.read_text(encoding='utf-8')
for forbidden in ('SetGlobal','SetLocal','Random','JumpTo','AdvanceHostTime','ReadAllBytes','TryGetDataString','Save('):assert forbidden not in s,forbidden
facts.append(dict(path=p.relative_to(r).as_posix(),sha256=sha(p),fact='Guard has no gameplay-global/local writes, RNG/clock advance, instruction-pointer jumps, scene text extraction or save calls. Parser/VM own original control flow. This source audit does not establish all transient/native state equality.'))
out=dict(status='PASS_SCOPED',facts=facts,review='Primary reviewed source capability origin and one-read gate, pre-opcode yield counter, preserved ancestor guard through post-child menu, native ReadString hook before glyph lookup, black-header-only image preparation before1F9 and physical suppression after matrix advancement, black publication before GPU readback, and unchanged general optional safety default.',limits='Known first entry hash only; other registered entries denied. ID replacement deliberately changes visible text/reveal length. No full native/state/timing/Save/Load acceptance. Actual same-binary lifecycle/regressions remain required.')
p=a/'dependency-audit.json';assert not p.exists();p.write_text(json.dumps(out,indent=2),encoding='utf-8');print('PASS source dependency audit',len(facts),'facts')
