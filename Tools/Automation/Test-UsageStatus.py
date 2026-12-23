"""Synthetic fixtures only: starts no AI client and reads nothing outside a temporary folder."""
import importlib.util
import json
from pathlib import Path
import re
import sys
import tempfile
import unittest

sys.dont_write_bytecode = True
spec = importlib.util.spec_from_file_location('usage', Path(__file__).with_name('Usage-Status.py'))
u = importlib.util.module_from_spec(spec)
spec.loader.exec_module(u)

NOW = 1_800_000_000
SECRET = 'sk-ant-secret0123456789abcdef'


class UsageStatus(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.home = Path(temp.name)
        self.root = Path('/work/space one')
        self.snapshot = self.home / 'snapshot.json'
        self.claude = self.home / '.claude/projects' / re.sub(r'[^A-Za-z0-9]', '-', str(self.root))
        self.codex = self.home / '.codex/sessions/2027/01/15'
        self.claude.mkdir(parents=True)
        self.codex.mkdir(parents=True)

    def status(self, used=23.5, resets=NOW + 9000, at=NOW, **extra):
        data = dict(model=dict(id='claude-opus-5-6'), effort=dict(level='high'), cwd='/private/' + SECRET, session_id=SECRET,
                    context_window=dict(used_percentage=8, total_input_tokens=16000, context_window_size=200000),
                    rate_limits=dict(five_hour=dict(used_percentage=used, resets_at=resets, token=SECRET)), **extra)
        return u.statusline(json.dumps(data), self.snapshot, at)

    def claude_window(self, name='five_hour', now=NOW):
        report = u.claude_report(self.home, self.root, self.snapshot, 's1', now)
        return next(w for w in report['windows'] if w['name'] == name)

    def assertUnknown(self, row, reason):
        self.assertEqual((row['state'], row['used_percent'], row['remaining_percent']), ('unknown', None, None))
        self.assertIn(reason, row['reason'])

    def assistant(self, ident, at=NOW - 60, **extra):
        message = dict(id=ident, model='claude-opus-5-6', content=SECRET,
                       usage=dict(input_tokens=1, cache_creation_input_tokens=20, cache_read_input_tokens=300, output_tokens=4000))
        return json.dumps(dict(type='assistant', timestamp=u.stamp(at), effort='high', message=message, **extra), separators=(',', ':'))

    def limit_error(self, resets):
        return self.assistant('x', at=NOW - 30, quotaLimits=dict(status='rejected', rateLimitType='five_hour', resetsAt=resets))

    def codex_session(self, *lines, limits=None):
        payload = dict(type='token_count', info=dict(total_token_usage=dict(input_tokens=10, output_tokens=5),
                                                     last_token_usage=dict(total_tokens=50), model_context_window=200))
        if limits:
            payload['rate_limits'] = limits
        good = [json.dumps(dict(type='turn_context', payload=dict(model='gpt-x', effort='high', cwd=SECRET))),
                json.dumps(dict(type='event_msg', timestamp=u.stamp(NOW - 60), payload=payload))]
        (self.codex / 'r.jsonl').write_text('\n'.join([*good, *lines]), encoding='utf-8')

    def test_fresh_status_line(self):
        self.assertEqual(self.status(), 'claude-opus-5-6 high | ctx 8% | 5h 24% | 7d ?')
        row = self.claude_window(now=NOW + 60)
        self.assertEqual((row['state'], row['used_percent'], row['remaining_percent'], row['age_seconds']), ('fresh', 23.5, 76.5, 60))
        self.assertUnknown(self.claude_window('seven_day'), 'no status-line measurement')

    def test_stale_and_reset(self):
        self.status()
        stale = self.claude_window(now=NOW + u.MAX_AGE + 1)
        self.assertUnknown(stale, 'stale')
        self.assertEqual(stale['last_measured_percent'], 23.5)
        self.status(resets=NOW + 9100, used=30, at=NOW + 10)
        self.assertUnknown(self.claude_window(now=NOW + 9100), 'reset since')

    def test_repeated_idle_or_empty_updates_do_not_refresh(self):
        self.status(used=40)
        self.status(used=40, at=NOW + 600)
        self.status(used=20, at=NOW + 600)
        u.statusline('{}', self.snapshot, NOW + 600)
        row = self.claude_window(now=NOW + 600)
        self.assertEqual((row['used_percent'], row['age_seconds']), (40, 600))
        self.status(used=2, resets=NOW + 27000, at=NOW + 700)
        self.assertEqual(self.claude_window(now=NOW + 700)['used_percent'], 2)

    def test_missing_and_malformed(self):
        self.assertUnknown(self.claude_window(), 'no status-line measurement')
        self.snapshot.write_text('{broken', encoding='utf-8')
        self.assertUnknown(self.claude_window(), 'no status-line measurement')
        self.assertIn('unknown', u.statusline('not json', self.snapshot, NOW))
        for bad in (None, 'full', True, -1, float('nan')):
            self.assertUnknown(u.window('w', bad, NOW + 5, NOW, 's', NOW), 'no percentage')
        codex = u.codex_report(self.home / 'absent', NOW, (None, 'x'))
        self.assertTrue(codex['windows'] and all(w['state'] == 'unknown' for w in codex['windows']))

    def test_transcript_tokens_include_subagents_once(self):
        old = self.assistant('old', at=NOW - 6 * 3600)
        (self.claude / 's1.jsonl').write_text('\n'.join([old, self.assistant('a'), self.assistant('a'), '{"type":"assistant", broken']), encoding='utf-8')
        (self.claude / 's1/subagents').mkdir(parents=True)
        (self.claude / 's1/subagents/agent-1.jsonl').write_text(self.assistant('b'), encoding='utf-8')
        report = u.claude_report(self.home, self.root, self.snapshot, 's1', NOW)
        self.assertEqual((report['tokens']['last_5h']['output'], report['tokens']['session']['output']), (8000, 12000))
        self.assertEqual((report['context']['tokens'], report['model'], report['effort']), (321, 'claude-opus-5-6', 'high'))

    def test_limit_error(self):
        path = self.claude / 's1.jsonl'
        path.write_text(self.limit_error(NOW + 500), encoding='utf-8')
        self.assertEqual(self.claude_window()['state'], 'exhausted')
        path.write_text(self.limit_error(NOW - 5), encoding='utf-8')
        row = self.claude_window()
        self.assertUnknown(row, 'no status-line measurement')
        self.assertEqual(row['last_limit_error']['reset_utc'], u.stamp(NOW - 5))

    def test_codex_live_and_fallback(self):
        side = lambda used, minutes: dict(usedPercent=used, windowDurationMins=minutes, resetsAt=NOW + 900)
        live = dict(accountId=SECRET, rateLimitsByLimitId=dict(
            codex=dict(limitId='codex', primary=side(0, 300), secondary=side(7, 10080)), other=dict(limitId='m', limitName='Model X', primary=side(90, 300))))
        report = u.codex_report(self.home, NOW, (live, None))
        self.assertEqual([(w['name'], w['used_percent'], w['state']) for w in report['windows']],
                         [('codex 5h', 0, 'fresh'), ('codex 7d', 7, 'fresh'), ('Model X 5h', 90, 'fresh')])
        self.codex_session('{"type":"event_msg","payload":{"type":"token_count" broken',
                           limits=dict(limit_id='codex', primary=dict(used_percent=15.0, window_minutes=300, resets_at=NOW + 9)))
        report = u.codex_report(self.home, NOW, (None, 'timeout'))
        self.assertEqual((report['windows'][0]['used_percent'], report['model'], report['context']['used_percent']), (15, 'gpt-x', 25))
        self.assertUnknown(u.codex_report(self.home, NOW + 10, (None, 'timeout'))['windows'][0], 'reset since')

    def test_codex_without_limit_fields(self):
        self.codex_session()
        for row in u.codex_report(self.home, NOW, (None, 'timeout'))['windows']:
            self.assertUnknown(row, 'no percentage')

    def test_secret_like_fields_never_appear(self):
        self.status(api_key=SECRET)
        (self.claude / 's1.jsonl').write_text(self.assistant('a', apiKey=SECRET), encoding='utf-8')
        self.codex_session(limits=dict(limit_id=SECRET, limit_name='user@example.org', primary=dict(used_percent=1, window_minutes=300)))
        reports = [u.claude_report(self.home, self.root, self.snapshot, 's1', NOW), u.codex_report(self.home, NOW, (None, 'x'))]
        text = self.snapshot.read_text(encoding='utf-8') + json.dumps(reports) + ''.join(map(u.line, reports))
        for leak in (SECRET, 'sk-ant', 'example.org', '/private'):
            self.assertNotIn(leak, text)
        self.assertIsNone(u.word(SECRET))

    def test_record_uses_the_existing_metrics_store(self):
        name = u.record(self.home, 'M1', 'four parallel', [u.codex_report(self.home, NOW, (None, 'x'))], NOW)
        self.assertTrue(name.startswith('Tools/Artifacts/WorkflowHygiene/sessions/usage-M1-'))
        row = json.loads((self.home / name).read_text(encoding='utf-8'))
        self.assertEqual((row['strategy'], row['usage_allowance_consumed'], row['clients']['codex']['windows'][0]['used_percent']), ('four parallel', None, None))

    def test_first_limit(self):
        def at(five, week, state='fresh'):
            return u.first_limit(dict(windows=[dict(name='five_hour', state=state, remaining_percent=five), dict(name='seven_day', state='fresh', remaining_percent=week)]))
        self.assertIn('5h runs out first, effective 25% left', at(25, 30))
        self.assertIn('week runs out first, effective 38% left', at(80, 5))
        self.assertIn('5h runs out first, effective 0% left', at(None, 30, 'exhausted'))
        self.assertIn('unknown', at(None, 30, 'unknown'))
        self.assertIn('unknown', at(80, None))


if __name__ == '__main__':
    unittest.main()
