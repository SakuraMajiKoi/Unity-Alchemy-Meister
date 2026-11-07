"""Inverse textual dependency audit; reads proposal AST, never executes it."""
from pathlib import Path
import ast,json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/Room700';prefix='Ported Game/Assets/Scripts/'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
tree=ast.parse((r/'Tools/Automation/Prepare-Room700.py').read_text(encoding='utf-8'));pairs=[]
for node in tree.body:
 if not isinstance(node,ast.Expr) or not isinstance(node.value,ast.Call) or not isinstance(node.value.func,ast.Name) or node.value.func.id!='change':continue
 call=node.value;p=prefix+ast.literal_eval(call.args[0].right);pairs.append((p,ast.literal_eval(call.args[1]),ast.literal_eval(call.args[2])))
facts=[]
for path in sorted({p for p,_,_ in pairs}):
 s=(r/path).read_text(encoding='utf-8')
 if path.endswith('Sys4CanonicalFieldDevelopment.cs'):s=s.replace('        if(userRoomPresentation700)throw new InvalidOperationException("User-only presentation cannot export diagnostic frames");\n','')
 for p,old,new in reversed(pairs):
  if p!=path:continue
  assert s.count(new)==1,(path,new[:80]);s=s.replace(new,old)
 before=a/'Before'/path;assert s==before.read_text(encoding='utf-8'),path
 baseline=r/'Tools/Artifacts/Frontend576/CodexReplay699D/Sources'/path;assert before.read_text(encoding='utf-8')==baseline.read_text(encoding='utf-8'),path
 facts.append(dict(path=path,sha256=sha(r/path),priorSha256=sha(before),fact='Inverse of explicit user-only changes, plus hard user capture refusal, exactly equals699D. Not runtime acceptance of user presentation.'))
for name in ('Sys4CanonicalRegisteredSources.cs','Sys4CanonicalScenarioSourceGuard.cs'):
 p=r/prefix/name;prior=r/'Tools/Artifacts/Frontend576/CodexReplay699D/Sources'/prefix/name;assert sha(p)==sha(prior)
 facts.append(dict(path=p.relative_to(r).as_posix(),sha256=sha(p),fact='General registered/logical-alias or scenario-dependency source admission byte-identical699D.'))
p=r/prefix/'DevelopmentFixtures/CanonicalReplay699.cs';prior=r/'Tools/Artifacts/Frontend576/CodexReplay699D/Sources'/p.relative_to(r)
assert p.read_text(encoding='utf-8').replace('  Require(!playback.UserPresentation700,"agent Replay fixture must retain quarantine");\n','')==prior.read_text(encoding='utf-8')
facts.append(dict(path=p.relative_to(r).as_posix(),sha256=sha(p),fact='Only explicit refusal of manual profile added to previously verified input-only agent fixture.'))
out=a/'source-audit.json';assert not out.exists();out.write_text(json.dumps(dict(status='PASS_SCOPED',facts=facts,scope='Textual inverse/dependency identity; ordinary owner/source safety retained, not native/runtime or user visual/audio acceptance.'),indent=2),encoding='utf-8')
print('PASS700 inverse/source admission audit',len(facts),'facts')
