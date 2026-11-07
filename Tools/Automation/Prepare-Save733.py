"""Record host MCP verification and start the retained save/load ledger session."""
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / 'Tools/Artifacts/Save733'


def save(name, value):
    path = OUT / name
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open('x', encoding='utf-8') as stream:
        json.dump(value, stream, indent=2)
        stream.write('\n')


def main():
    OUT.mkdir(exist_ok=False)
    ledger = ROOT / 'Doc/SaveLoadChecklist.json'
    data = json.loads(ledger.read_text(encoding='utf-8-sig'))
    assert data['document_version'] == 17 and data['session'] == '20261026-732'
    save('ledger-before.json', data)
    data.update(document_version=18, session='20261026-733',
                session_status='Host MCP identity verified; canonical Title-load integration investigation in progress. No restoration acceptance change.')
    ledger.write_text(json.dumps(data, indent=2) + '\n', encoding='utf-8')
    failures = [
        ('source-path', 'rg: Ported Game/Assets/Scripts/Sys4GameSession.cs: The system cannot find the file specified. (os error 2)',
         'Guessed canonical session filename instead of discovering it; subsequent rg --files found GameSession.cs and canonical owners.'),
        ('source-path-2', "Get-Content: Cannot find path 'Ported Game/Assets/Scripts/Sys4Vm.NativePresentation.cs' because it does not exist.",
         'Guessed partial-class filename; subsequent symbol search located AttachRecordedNativePresentation in Sys4Vm.cs.'),
        ('mcp-limit', 'list_functions({limit:32}) -> isError:true; Evidence or arguments refused; no operation performed.',
         'Requested a limit above the reviewed server bound20; corrected to20, succeeded. No server operation/mutation occurred.'),
    ]
    for name, raw, correction in failures:
        save(name + '-finding.json', dict(status='RETAINED_WORKFLOW_FAILURE', raw=raw, correction=correction))
        evidence = OUT / (name + '-finding.json')
        save(name + '-event.json', dict(test='Save733 investigation', build=None, subsystem='workflow',
             classification='Tool invocation failure; not runtime behavior',
             normalized_signature='Undiscovered source path' if name.startswith('source-path') else 'MCP paging limit exceeded',
             raw_signature=raw, evidence=dict(path=evidence.relative_to(ROOT).as_posix(),
             sha256=hashlib.sha256(evidence.read_bytes()).hexdigest()), measurements={}, manifests=[]))


if __name__ == '__main__':
    main()
