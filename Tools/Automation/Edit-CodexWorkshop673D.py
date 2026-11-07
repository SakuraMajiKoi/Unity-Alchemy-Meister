from pathlib import Path
p=Path('Ported Game/Assets/Scripts/Sys4CanonicalTownTransition673.cs');s=p.read_bytes().decode();s=s.replace('scripts,Func<int,bool,Sys4NativeImageRgba> prepare)','scripts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepare)');s=s.replace('if(!Sys4CanonicalScriptClosure.AppendUnmounted(item.Resource,scripts))prepare','if(!Sys4CanonicalScriptClosure.AppendUnmounted(item.Resource,scripts)&&!loader.HasVariant(item.Resource,0,item.Divided))prepare');p.write_bytes(s.encode())
p=Path('Ported Game/Assets/Scripts/Sys4CanonicalSession.cs');s=p.read_bytes().replace(b'PrepareImages(Closure,PrepareImage!)',b'PrepareImages(Closure,cold.Loader!,PrepareImage!)');p.write_bytes(s)
# General failure recorder; one unique input per failed attempt.
p=Path('Tools/Automation/Record-CodexWorkshop673Failure.py')
p.write_text('''from pathlib import Path
import sys,json,hashlib,runpy
root=Path.cwd();path=Path(sys.argv[1]);test=sys.argv[2];detail=sys.argv[3]
h=runpy.run_path(str(root/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](root,'Doc/WorkflowFailures.json')
event=dict(test=test,build=sys.argv[4] if len(sys.argv)>4 else None,subsystem='Workshop673',classification='observed-failure',normalized_signature=detail,raw_signature=detail,evidence=dict(path=path.as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest()))
print(h['record_failure'](root,event,registry));h['save'](root,'Doc/WorkflowFailures.json',registry)
''')
