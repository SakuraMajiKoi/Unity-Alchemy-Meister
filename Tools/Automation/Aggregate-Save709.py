"""Retain same-binary regression observations; do not promote native contracts."""
from pathlib import Path
import json,sys
r=Path.cwd();tag=sys.argv[1]
source=(r/'Tools/Automation/Aggregate-Unified708.py').read_text(encoding='utf-8')
source=source.replace('CodexUnified708','CodexSave709').replace('Unified708','Save709').replace('Opcode708Audit','Opcode709Audit')
exec(compile(source,__file__,'exec'),dict(__file__=__file__,__name__='__main__'))
d=json.loads((r/('Tools/Artifacts/Save709/Audit'+tag+'/coverage-summary.json')).read_text())
(r/'Doc/Opcode709Audit.md').write_text(f'''# Save709 shared-build regression observations

The frozen709{tag} binary passed20 audit-enabled guarded regression routes, plus the separate default-off Workshop entry and new Workshop Save/Load listing route. The latter two are not added to opcode counters. At least{d['observedRegisteredLowerBound']}/437 registered IDs were observed;{d['unobservedRegistered']} were not. Complete reviewed native contracts remain68/437. This is bounded execution evidence, not complete operand/state or native semantic acceptance.

All437 rows, current counts, kernel-entry lower bounds and unobserved frontier remain in `Tools/Artifacts/Save709/Audit{tag}/`. The integer kernel stays enabled; its internal per-op distribution remains unknown. Source-guard results and old protected catalog coverage are distinct from normal user presentation, which agents never launch or inspect.

709 adds the missing native1AD save-context marker and normal child-return cleanup. Its new input-only fixture verifies Workshop System -> Save/Load, all42 page visits,10 denied mutation gestures and clean return, with the live cutoff unchanged across nested screens. The earlier709A attempt used the wrong driver rectangle table and remains failed. Graphics-device initialization failures in the initial sandbox guard attempts remain retained separately from successful normal-context runs.

There is no current-progress writer, native save importer or verified candidate adoption. The675 recipe remains initial-state reconstruction only. Native graphics/audio/timing, persistence, loading2s, hard33ms and C3 remain open. See [Save709 implementation](Save709Implementation.md).
''',encoding='utf-8')
