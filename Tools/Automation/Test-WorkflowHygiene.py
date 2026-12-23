"""Isolated contract tests; no game processes, runtime edits or original-file access."""
import importlib.util
import json
from pathlib import Path
import sys
import tempfile
import unittest

sys.dont_write_bytecode = True
spec = importlib.util.spec_from_file_location('hygiene', Path(__file__).with_name('Workflow-Hygiene.py'))
h = importlib.util.module_from_spec(spec)
spec.loader.exec_module(h)


class HygieneContracts(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        h.save(self.root, 'proof.json', dict(status='PASS', owner='fixture only'))
        self.ref = dict(path='proof.json', sha256=h.sha(self.root, 'proof.json'))
        self.registry = dict(schema=1, entries={}, evidence_health={})
        self.catalog = dict(contracts={}, checks={n:dict(argv=['fixture-only', n], scope='fixture') for n in ['leaf', 'integration', 'full']}, full_regression=['full'], acceptance_requirements=['Native final proof required'])
        self.catalog['contracts']['leaf'] = dict(files=['leaf.cs'], depends_on=[], reviewed=True, shared_owner=False, evidence=self.ref, focused=['leaf'], integration=['integration'])
        self.change = dict(changed_files=['leaf.cs'], dependencies_known=True)
        self.event = dict(test='budget', build=None, subsystem='text', classification='performance observation', normalized_signature='budget:contractA', raw_signature='23ms', evidence=self.ref)

    def test_isolated_and_downstream_selection(self):
        result = h.select(self.root, self.change, self.catalog)
        self.assertEqual(result['tier'], 1)
        self.assertFalse(result['executes_tests'])
        self.catalog['contracts']['consumer'] = dict(files=['consumer.cs'], depends_on=['leaf'], reviewed=True, shared_owner=False, evidence=self.ref, focused=['leaf'], integration=['integration'])
        result = h.select(self.root, self.change, self.catalog)
        self.assertEqual(result['tier'], 2)
        self.assertEqual(result['downstream'], ['consumer'])
        self.assertIn('integration', [x['id'] for x in result['checks']])

    def test_uncertainty_and_final_gates_escalate(self):
        for flag in ['integration_milestone', 'corrected_build', 'final_acceptance', 'shared_owner_change']:
            with self.subTest(flag=flag):
                self.assertEqual(h.select(self.root, dict(self.change, **{flag:True}), self.catalog)['tier'], 3)
        self.assertEqual(h.select(self.root, dict(self.change, dependencies_known=False), self.catalog)['tier'], 3)
        self.assertEqual(h.select(self.root, dict(self.change, changed_files=['unknown.cs']), self.catalog)['tier'], 3)
        self.assertEqual(h.select(self.root, dict(self.change, crosses_boundary=True), self.catalog)['tier'], 3)
        self.catalog['contracts']['leaf']['shared_owner'] = True
        self.assertEqual(h.select(self.root, self.change, self.catalog)['tier'], 3)

    def test_changed_pin_and_unknown_edge_escalate(self):
        self.catalog['contracts']['leaf']['depends_on'] = ['unknown']
        self.assertEqual(h.select(self.root, self.change, self.catalog)['tier'], 3)
        self.catalog['contracts']['leaf']['depends_on'] = []
        h.save(self.root, 'proof.json', dict(status='PASS', changed=True))
        self.assertEqual(h.select(self.root, self.change, self.catalog)['tier'], 3)

    def test_dedup_preserves_occurrence_and_unknown_builds(self):
        ident = h.record_failure(self.root, self.event, self.registry)
        h.record_failure(self.root, dict(self.event, manifests=['later-pass-manifest']), self.registry)
        self.assertEqual(h.summary(self.registry)['occurrences'], 1)
        h.save(self.root, 'second.json', dict(status='FAIL', peak=24))
        second = dict(self.event, evidence=dict(path='second.json', sha256=h.sha(self.root, 'second.json')), raw_signature='24ms')
        h.record_failure(self.root, second, self.registry)
        self.assertEqual(h.summary(self.registry)['entries'], 2)
        self.assertEqual(h.summary(self.registry)['candidate_families'], 1)
        self.assertIsNone(self.registry['entries'][ident]['cause'])
        self.assertEqual(self.registry['entries'][ident]['resolution'], 'unresolved')
        with self.assertRaisesRegex(ValueError, 'Conflicting'):
            h.record_failure(self.root, dict(self.event, raw_signature='different contract'), self.registry)

    def test_known_build_reproductions_and_other_builds(self):
        first = dict(self.event, build='build-A')
        h.record_failure(self.root, first, self.registry)
        h.save(self.root, 'second.json', dict(status='FAIL'))
        ref = dict(path='second.json', sha256=h.sha(self.root, 'second.json'))
        h.record_failure(self.root, dict(first, evidence=ref), self.registry)
        self.assertEqual(h.summary(self.registry)['entries'], 1)
        self.assertEqual(h.summary(self.registry)['occurrences'], 2)
        with self.assertRaisesRegex(ValueError, 'Conflicting identity'):
            h.record_failure(self.root, dict(first, build='build-B', evidence=ref), self.registry)
        h.save(self.root, 'third.json', dict(status='FAIL', build='B'))
        third = dict(path='third.json', sha256=h.sha(self.root, 'third.json'))
        h.record_failure(self.root, dict(first, build='build-B', evidence=third), self.registry)
        self.assertEqual(h.summary(self.registry)['entries'], 2)

    def test_signature_names_the_error_and_blank_is_refused(self):
        net = 'RuntimeError: case: \nFAIL: System.InvalidOperationException: stopped at 12/34\n   at A.B(C c)\n   at Program.<Main>$(String[] args)\n\n\n'
        python = 'Traceback (most recent call last):\n  File "x.py", line 3, in <module>\n    assert a == b\n           ^^^^^^\nAssertionError\n \n'
        build = 'RuntimeError: build failed\nP.cs(3,4): error CS0103: The name X does not exist\n    1 Error(s)\n\nTime Elapsed 00:00:13.80\n\n'
        unity = 'InvalidOperationException: owner\n  at X.Update () [0x0] in <0>:0 \nRethrow as AggregateException: both failed.\nUnityEngine.Debug:LogException(Exception)\n\n(Filename:  Line: 1)\n\n'
        for raw, expected in ((net, 'FAIL: System.InvalidOperationException: stopped at 12/34'), (python, 'AssertionError: assert a == b'),
                              (build, 'P.cs(3,4): error CS0103: The name X does not exist'), (unity, 'Rethrow as AggregateException: both failed.'), ('plain refusal\n\n', 'plain refusal')):
            self.assertEqual(h.failure_signature(raw), expected)
        ready = json.dumps(dict(status='READY', reason='license active'), indent=2)
        for raw, expected in (('build exited with code 1\n' + json.dumps(dict(status='BLOCKED', reason='no CLI'), indent=2) + '\n' + json.dumps(dict(status='BLOCKED', exit=None), indent=2) + '\n', 'no CLI'),
                              (ready + '\n' + json.dumps(dict(status='FAIL_MARKER', nested=dict(status='PASS', reason='inner')), indent=2), 'FAIL_MARKER'),
                              (json.dumps(dict(reason='only a reason'), indent=2), 'only a reason'), ('{\n  "exit": 3\n}\n', '"exit": 3'),
                              ('{\n  "status": "CUT",\n}\n', '"status": "CUT",'), (ready + '\nplain refusal\n', 'plain refusal')):
            self.assertEqual(h.failure_signature(raw), expected)
        for blank in ('', ' \n\n', '   at A.B()\n\n'):
            with self.assertRaisesRegex(ValueError, 'no meaningful line'):
                h.failure_signature(blank)
        for blank in ('', '  \n', None):
            with self.assertRaisesRegex(ValueError, 'Blank failure signature refused'):
                h.record_failure(self.root, dict(self.event, normalized_signature=blank), self.registry)
        self.assertEqual(self.registry['entries'], {})

    def test_missing_changed_failure_evidence_never_erased(self):
        h.record_failure(self.root, self.event, self.registry)
        (self.root / 'proof.json').unlink()
        h.record_failure(self.root, self.event, self.registry)
        self.assertEqual(h.summary(self.registry)['evidence_limitations'], 1)
        self.assertEqual(h.summary(self.registry)['unresolved'], 1)

    def test_import_idempotent_without_log_summaries(self):
        h.save(self.root, 'manifest.json', dict(retainedFailures=[self.ref]))
        meta = dict(boundaries=[dict(manifest='manifest.json'), dict(manifest='manifest.json')])
        h.import_failures(self.root, meta, self.registry)
        before = h.packed(self.registry)
        h.import_failures(self.root, meta, self.registry)
        self.assertEqual(h.packed(self.registry), before)

    def test_metrics_require_pins_not_pass_to_integration(self):
        result = dict(id='workflow-contract', category='workflow', scope='fixture only', evidence=self.ref)
        session = dict(session_id='fixture', usage_allowance_consumed=None, working_seconds=None, verified_results=[result])
        self.assertEqual(h.record_metrics(self.root, session)['verified_results'], 1)
        integration = dict(result, production_path='runtime-owner', reviewer='fixture-reviewer')
        with self.assertRaisesRegex(ValueError, 'cannot prove production'):
            h.record_metrics(self.root, dict(session, session_id='invalid', accepted_integrations=[integration]))
        with self.assertRaisesRegex(ValueError, 'provenance'):
            h.record_metrics(self.root, dict(session, session_id='missing-time', working_seconds=30))
        with self.assertRaisesRegex(ValueError, 'Invalid measured'):
            h.record_metrics(self.root, dict(session, session_id='nan-time', working_seconds=float('nan')))
        with self.assertRaisesRegex(ValueError, 'Duplicate'):
            h.record_metrics(self.root, dict(session, verified_results=[result, result]))
        self.assertIsNone(h.record_metrics(self.root, session)['usage_allowance_consumed'])
        h.save(self.root, 'proof.json', dict(status='FAIL'))
        with self.assertRaisesRegex(ValueError, 'pinned'):
            h.record_metrics(self.root, dict(session, session_id='stale'))

    def test_workspace_and_session_path_escape_reject(self):
        with self.assertRaisesRegex(ValueError, 'escapes'):
            h.load(self.root, '../outside.json')
        with self.assertRaisesRegex(ValueError, 'filename'):
            h.record_metrics(self.root, dict(session_id='../outside'))


if __name__ == '__main__':
    unittest.main(verbosity=2)
