from pathlib import Path
p=Path('Tools/Probes/CombatBoundaryProbe/Program.cs');s=p.read_bytes();s=s.replace(b'ProbeProcessSafety.Initialize();',b'ProbeProcessSafety.Initialize();\r\nif(args.Length==3&&args[2]=="--workshop673"){Workshop673Tests.Run(args[0],args[1]);return;}');p.write_bytes(s)
p=Path('Tools/Automation/Test-CodexPartyActionsPlayer654.py');s=p.read_bytes().decode();s=s.replace("'debugrounds3'):","'debugrounds3','workshop673'):")
s=s.replace("'debugautoplay':['--canonical-field-debug-map'","'workshop673':['--canonical-field-debug-map','--canonical-debug-field-layer',str(r/'Tools/Artifacts/DebugField669/CodexWorkshop673'),'--canonical-debug-town-transition','--canonical-field-debug-objects','mission-town','--canonical-frame-journal',str(a/'frame-journal.tsv')],'debugautoplay':['--canonical-field-debug-map'")
s=s.replace("marker='CANONICAL_FIELD_REFERENCE_READY'", "marker='CANONICAL_WORKSHOP_TOWN_READY' if mode=='workshop673' else 'CANONICAL_FIELD_REFERENCE_READY'")
s=s.replace("not done.group(1).endswith('-reset')", "not (done.group(1).endswith('-reset') or mode=='workshop673' and done.group(1)=='mission-town')")
s=s.replace("limit=600 if mode=='reference'", "limit=900 if mode=='workshop673' else 600 if mode=='reference'")
p.write_bytes(s.encode())
