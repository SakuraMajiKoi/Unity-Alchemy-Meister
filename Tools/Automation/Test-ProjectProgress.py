"""Isolated workflow contract tests; never runs or edits game/runtime evidence."""
import hashlib
import importlib.util
import json
from pathlib import Path
import sys
import tempfile
import unittest

spec = importlib.util.spec_from_file_location('progress', Path(__file__).with_name('Update-ProjectProgress.py'))
progress = importlib.util.module_from_spec(spec)
sys.dont_write_bytecode = True
spec.loader.exec_module(progress)


class ProgressContracts(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.write('Doc/Plan.md', '### Current\nC3 OPEN; C4 gated.\n1. Live clock gate\nNext actionable step: recorded clock proof.\n### Historical\n2. Old gate\n')
        self.write('Doc/GameSystemsChecklist.md', 'No normalized content catalogs.\n')
        self.write('Tools/Artifacts/OpcodeCensus/opcode-ledger.csv',
                   'Opcode,EffectiveCalls,DispatchPresent,NativeEvidenceExported\n0x001,2,True,True\n0x002,0,True,False\n')
        self.write('Tools/Artifacts/OpcodeCensus/managed-opcode-registry.csv',
                   'Opcode,ParserDefinition,ManagedContract,SyntheticTest\n0x001,direct-literal-found,direct-reference-unassessed,direct-reference-unassessed\n')
        self.write('Tools/Artifacts/OpcodeCensus/effective-scripts.csv', 'Script,Instructions\nfixture,2\n')
        self.write('evidence/source.txt', 'source v1')
        self.write('evidence/result.json', json.dumps(dict(status='PASS', checks=17, frameMaxMs=2)))
        self.write('evidence/failure.json', json.dumps(dict(status='FAIL', frameMaxMs=23)))
        self.artifact = dict(status='PASS_SCOPED', reports=[self.ref('evidence/result.json')],
                             sources=[self.ref('evidence/source.txt')], retainedFailures=[self.ref('evidence/failure.json')])
        self.write('evidence/manifest.json', json.dumps(self.artifact))
        self.meta = dict(schema=1, content_unknown=['items'], decisions='Acceptance pending.', delegation='Luna conditional.',
                         goals=[dict(id='C3.1', milestone='C3', status='in progress', meaning='Clock', source='Doc/Plan.md')],
                         boundaries=[dict(id='clock', manifest='evidence/manifest.json', sha256=self.ref('evidence/manifest.json')['sha256'],
                                          scope='Fixture only', blockers='Production open', stages=dict(native='historical scoped pass',
                                          managed='historical scoped pass', production='not integrated', acceptance='open'))])
        self.save_meta()

    def write(self, path, data):
        p = self.root / path
        p.parent.mkdir(parents=True, exist_ok=True)
        p.write_text(data, encoding='utf-8')

    def ref(self, path):
        return dict(path=path, sha256=hashlib.sha256((self.root / path).read_bytes()).hexdigest())

    def save_meta(self):
        self.write('Doc/ProjectProgress.metadata.json', json.dumps(self.meta))

    def state(self):
        records = [json.loads(x) for x in (self.root / 'Doc/ProjectProgress.history.jsonl').read_text().splitlines()]
        return progress.reconstruct(records)[-1]

    def test_idempotent_and_read_only_check(self):
        progress.run(self.root)
        before = {p: p.read_bytes() for p in self.root.rglob('*') if p.is_file()}
        self.assertTrue(progress.run(self.root, True))
        progress.run(self.root)
        self.assertEqual(before, {p: p.read_bytes() for p in self.root.rglob('*') if p.is_file()})
        self.write('evidence/source.txt', 'source v2')
        before = {p: p.read_bytes() for p in self.root.rglob('*') if p.is_file()}
        self.assertFalse(progress.run(self.root, True))
        self.assertEqual(before, {p: p.read_bytes() for p in self.root.rglob('*') if p.is_file()})

    def test_candidates_never_promote_semantics_or_integration(self):
        progress.run(self.root)
        state = self.state()
        self.assertEqual(state['metrics']['Managed candidates']['value'], 1)
        self.assertIsNone(state['metrics']['SYS4 implemented']['value'])
        self.assertIsNone(state['metrics']['Content: items']['value'])
        stages = state['matrix'][0]['stages']
        self.assertEqual(stages['managed'], 'historical scoped pass')
        self.assertEqual(stages['oracle'], 'unknown')
        self.assertEqual(stages['unity'], 'unknown')
        self.assertEqual(stages['production'], 'not integrated')
        self.assertEqual(stages['acceptance'], 'open')
        self.assertEqual(state['gates'], ['1. Live clock gate'])

    def test_source_change_and_missing_evidence(self):
        self.write('evidence/source.txt', 'source changed')
        progress.run(self.root)
        stages = self.state()['matrix'][0]['stages']
        self.assertEqual(stages['native'], 'historical scoped pass')
        self.assertEqual(stages['managed'], 'stale/invalid evidence')
        (self.root / 'evidence/result.json').unlink()
        progress.run(self.root)
        self.assertEqual(self.state()['matrix'][0]['stages']['native'], 'stale/invalid evidence')

    def test_array_trace_payload_does_not_promote_acceptance(self):
        self.write('evidence/result.json', json.dumps([dict(action=0, status=1, state=[0, 1]), 42]))
        self.artifact['reports'] = [self.ref('evidence/result.json')]
        self.write('evidence/manifest.json', json.dumps(self.artifact))
        self.meta['boundaries'][0]['sha256'] = self.ref('evidence/manifest.json')['sha256']
        self.save_meta()
        progress.run(self.root)
        self.assertEqual(self.state()['matrix'][0]['stages']['acceptance'], 'open')
        self.assertEqual(self.state()['matrix'][0]['stages']['production'], 'not integrated')
        self.assertTrue(progress.run(self.root, True))

    def test_array_explicit_failure_is_retained(self):
        self.write('evidence/result.json', json.dumps([dict(status='PASS'), dict(status='FAIL_SCOPED')]))
        self.artifact['reports'] = [self.ref('evidence/result.json')]
        self.write('evidence/manifest.json', json.dumps(self.artifact))
        self.meta['boundaries'][0]['sha256'] = self.ref('evidence/manifest.json')['sha256']
        self.save_meta()
        progress.run(self.root)
        self.assertTrue(any('recorded regression' in x for x in self.state()['failure_history']))
        self.assertEqual(self.state()['matrix'][0]['stages']['native'], 'stale/invalid evidence')

    def test_regression_persists_after_unrelated_pass_and_manifest_replacement(self):
        self.write('evidence/result.json', json.dumps(dict(status='FAIL', checks=1)))
        self.artifact['reports'] = [self.ref('evidence/result.json')]
        self.write('evidence/manifest.json', json.dumps(self.artifact))
        self.meta['boundaries'][0]['sha256'] = self.ref('evidence/manifest.json')['sha256']
        self.save_meta()
        progress.run(self.root)
        self.assertTrue(any('recorded regression' in x for x in self.state()['failure_history']))
        self.write('evidence/result.json', json.dumps(dict(status='PASS', checks=20)))
        self.artifact['reports'] = [self.ref('evidence/result.json')]
        self.artifact['retainedFailures'] = []
        self.write('evidence/manifest.json', json.dumps(self.artifact))
        self.meta['boundaries'][0]['sha256'] = self.ref('evidence/manifest.json')['sha256']
        self.save_meta()
        progress.run(self.root)
        self.assertIn('evidence/failure.json', self.state()['failure_history'])
        self.assertTrue(any('recorded regression' in x for x in self.state()['failure_history']))
        self.assertTrue(progress.run(self.root, True))

    def test_delta_discovery_and_history_integrity(self):
        progress.run(self.root)
        self.meta['goals'].append(dict(id='C3.2', milestone='C3', status='not started', meaning='New gate', source='Doc/Plan.md'))
        self.save_meta()
        progress.run(self.root)
        text = (self.root / 'Doc/ProjectProgress.md').read_text(encoding='utf-8')
        self.assertIn('| C3 | 2 | 0 | 1 | 0 | 1 | 1 |', text)
        records = [json.loads(x) for x in (self.root / 'Doc/ProjectProgress.history.jsonl').read_text().splitlines()]
        self.assertNotIn('state', records[-1])
        self.assertEqual(len(records[-1]['delta']['sources']['set']), 1)
        records[0]['state']['goals'] = []
        with self.assertRaisesRegex(ValueError, 'integrity'):
            progress.reconstruct(records)

    def test_workspace_escape_rejected(self):
        self.meta['goals'][0]['source'] = '../outside.txt'
        self.save_meta()
        with self.assertRaisesRegex(ValueError, 'escapes workspace'):
            progress.run(self.root)


if __name__ == '__main__':
    unittest.main(verbosity=2)
