"""Contract tests for Run-SaveMilestone.py with fake builds, players and logs in temporary folders.

No Editor, player, original game or real build is started. One test shows a tiny owned window, but only after it has verified that it is on a
separate desktop; nothing here takes the user's foreground. Tests of the retained 945 evidence only read it; they need the workspace that holds
Tools/Artifacts (default: this one, or KAMIDORI_EVIDENCE_ROOT) and are reported as skipped where it is absent.

  python -I -B -X utf8 Tools/Automation/Test-SaveMilestone.py
"""
import ast
import copy
import hashlib
import importlib.util
import io
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
import time
import unittest
import zipfile

sys.dont_write_bytecode = True
HERE = Path(__file__).resolve().parent
EVIDENCE = Path(os.environ.get('KAMIDORI_EVIDENCE_ROOT') or HERE.parents[1]).resolve()


def module(name):
    spec = importlib.util.spec_from_file_location(name.replace('-', '_'), HERE / (name + '.py'))
    m = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(m)
    return m


R, H, D = module('Run-SaveMilestone'), module('Workflow-Hygiene'), module('Player-Desktop')

BEHAVE = "import json,os,subprocess,sys,time\nfrom pathlib import Path\nROOT=Path.cwd()\nfake=json.loads((ROOT/'fake.json').read_text())\n" \
         "def launched(what):\n    with (ROOT/'launches.txt').open('a') as f:f.write(what+'\\n')\n"
FAKE_PROBE = BEHAVE + """
root,dest,mode=sys.argv[1:4];launched(mode);do=fake.get(mode,'')
(Path(dest)/(mode.strip('-')+'.txt')).write_text('ran')
print('PASS every check',flush=True)
if do=='change-source':(ROOT/'Ported Game/Assets/Scripts/Driver.cs').write_text('// edited by another agent')
if do=='add-source':(ROOT/'Ported Game/Assets/Scripts/Added.cs').write_text('// compiled by the next build, but never pinned')
if do=='change-protected':(ROOT/'Ported Game/Saves/QUICKSAVE.KPS').write_text('overwritten')
if do=='replace-binary':Path(sys.argv[0]).write_text('print("another binary")')
if do=='hang':
    child=subprocess.Popen([sys.executable,'-c','import time;time.sleep(60)']);(ROOT/'child.txt').write_text(str(child.pid));time.sleep(60)
if do=='exit':sys.exit(3)
if do=='blank':
    print('FAIL: System.InvalidOperationException: route stopped at 12/34\\n   at Program.Main()\\n\\n',file=sys.stderr);sys.exit(1)
"""
FAKE_BUILD = BEHAVE + "PROBE=" + repr(FAKE_PROBE) + """
launched('build');out=Path(sys.argv[sys.argv.index('-o')+1]);do=fake.get('build','')
if do=='add-source':(ROOT/'Ported Game/Assets/Scripts/Added.cs').write_text('// compiled, but never pinned')
(ROOT/'nuget.txt').write_text('|'.join(os.environ.get(k,'unset') for k in ('NUGET_PACKAGES','NUGET_HTTP_CACHE_PATH','NUGET_SCRATCH','NUGET_PLUGINS_CACHE_PATH')))
if do!='no-output':
    out.mkdir();(out/'Probe.dll').write_text(PROBE)
if do=='fail':
    print('P.cs(3,4): error CS0103: The name X does not exist\\n    0 Warning(s)\\n    1 Error(s)\\n\\nTime Elapsed 00:00:01.00\\n');sys.exit(1)
"""
FAKE_PLAYER = BEHAVE + """
args=sys.argv[1:];log=Path(args[args.index('-logFile')+1]);do=fake.get('player','');launched('player')
def say(*lines):
    with log.open('a') as f:f.write('\\n'.join(lines)+'\\n')
say('CANONICAL_PREPARED ms=5')
library=Path(sys.argv[0]).parent/'KamidoriPort_Data/Plugins/x86_64/sys4_target_raster.dll'
if b'KAMIDORI_TEST_RASTER' in library.read_bytes() and do!='silent':
    say('noise KAMIDORI_TEST_RASTER variant='+('fixture-2' if do=='other-variant' else 'fixture-1')+' shippedLibrary=False device=00000000 counts=1024/576')
    print('KAMIDORI_TEST_RASTER variant=fixture-1 shippedLibrary=False present=08760878 counts=100/100')  # in Player.log, as Unity does with -logFile
if do=='tamper':(library.parent/'sys4_sprite_math.dll').write_text('changed')
if do=='extra':(library.parent/'extra.dll').write_text('added')
listing=log.parent/'Reference/Listing'
for _ in range(100):
    if listing.is_dir():break
    time.sleep(.05)
if do=='hang':time.sleep(60)
if do=='exception':say('InvalidOperationException: owner missing','  at X.Run ()','','')or sys.exit(0)
(log.parent/'journal.tsv').write_text('intervalMs\\tupdateMs\\tvmMs\\tpresentMs\\tname\\toffset\\tstopLabel\\tframeGate\\n20\\t1\\t1\\t1\\tTITLE.BIN\\t0\\ta\\tg\\n40\\t1\\t1\\t1\\tTITLE.BIN\\t0\\ta\\tg\\nbroken\\n')
(log.parent/'Reference/safe.png').write_bytes(b'x')
if do=='capture':(log.parent/'Reference/extra.png').write_bytes(b'x')
say('CANONICAL_STAGED cutoff=1 slot='+('0' if do=='bad-value' else '3')+' guarded=True','CANONICAL_DONE retired=True guarded=True')
if do.startswith('planned'):say('InvalidOperationException: planned fault of this test 1.','  at X.Run () [0x0] in <1>:0 ','UnityEngine.Debug:LogException (System.Exception)','CLOSED refusal=InvalidOperationException: closed after the planned fault.')
if do=='planned-twice':say('InvalidOperationException: planned fault of this test 1.')
if do=='planned-other':say('NullReferenceException: a real one')
if do=='late-exception':say('NullReferenceException: after completion')
sys.exit(7 if do=='exit' else 0)
"""
FAKE_646 = BEHAVE + """
import hashlib
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
a=ROOT/'Tools/Artifacts/Frontend576'/sys.argv[1];a.mkdir(parents=True);launched('unity');do=fake.get('unity','')
if do=='blocked':
    (a/'preflight.json').write_text(json.dumps(dict(status='BLOCKED_LICENSE_CHECK',reason='fixture CLI unavailable'),indent=2))
    (a/'execution.json').write_text(json.dumps(dict(status='BLOCKED_LICENSE_CHECK',exit=None,exception=None,violations=[]),indent=2)+'\\n')
    print(json.dumps(dict(status='BLOCKED_LICENSE_CHECK',exit=None,artifacts=str(a))));sys.exit(1)
exe=a/'Build/KamidoriPort.exe';dll=a/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll';dll.parent.mkdir(parents=True)
exe.write_bytes((ROOT/'player.bin').read_bytes());dll.write_text('assembly')
plugins=a/'Build/KamidoriPort_Data/Plugins/x86_64';plugins.mkdir(parents=True);(plugins/'sys4_sprite_math.dll').write_text('sprite')
(plugins/'sys4_target_raster.dll').write_bytes(b'KAMIDORI_TEST_RASTER' if do=='test-library' else (ROOT/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll').read_bytes())
pins=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (ROOT/'Ported Game/Assets').rglob('*.cs')]
(a/'intent.json').write_text(json.dumps(dict(sources=pins,protected=[])))
if do!='no-marker':(a/'build-success649.txt').write_text('result=Succeeded\\neditor=6000.0.1f1\\ntarget='+str(exe)+'\\n')
(a/'build.log').write_text("Assets/X.cs(1,2): error CS1002: ; expected\\n" if do=='fail' else 'ok')
(a/'execution.json').write_text(json.dumps(dict(status='FAIL_EDITOR' if do=='fail' else 'PASS',violations=[],assemblySha256=sha(dll),executableSha256=sha(exe))))
sys.exit(1 if do=='fail' else 0)
"""
# Shows a window as a player would, but refuses (exit 9) when it is not on the runner's separate desktop. Writes its desktop, process ID and window owner.
WINDOW = '''import ctypes,json,os,sys,time
from ctypes import wintypes as w
u=ctypes.WinDLL('user32');k=ctypes.WinDLL('kernel32')
u.GetThreadDesktop.restype=u.CreateWindowExW.restype=w.HWND;u.GetUserObjectInformationW.argtypes=[w.HANDLE,ctypes.c_int,ctypes.c_void_p,w.DWORD,ctypes.c_void_p]
u.CreateWindowExW.argtypes=[w.DWORD,w.LPCWSTR,w.LPCWSTR,w.DWORD]+[ctypes.c_int]*4+[w.HWND,w.HANDLE,w.HANDLE,ctypes.c_void_p];u.ShowWindow.argtypes=[w.HWND,ctypes.c_int];u.IsWindowVisible.argtypes=[w.HWND]
name=ctypes.create_unicode_buffer(256);u.GetUserObjectInformationW(u.GetThreadDesktop(k.GetCurrentThreadId()),2,name,512,None)
if not name.value.startswith('KamidoriPlayer-'):sys.exit(9)
h=u.CreateWindowExW(0,'STATIC','owned test window',0x80000000,0,0,8,8,None,None,None,None);u.ShowWindow(h,5);u.ShowWindow(h,5)
print(json.dumps(dict(desktop=name.value,pid=os.getpid(),visible=bool(h and u.IsWindowVisible(h)))),flush=True)
m=w.MSG();end=time.monotonic()+2
while time.monotonic()<end:
    while u.PeekMessageW(ctypes.byref(m),None,0,0,1):u.DispatchMessageW(ctypes.byref(m))
    time.sleep(.02)
sys.exit(4)
'''
DRIVER = '''// "CANONICAL_COMMENT never=True"
class Driver { const string Flag="--canonical-fake"; void Run(int c,bool b){
 Debug.Log("CANONICAL_PREPARED ms="+watch.Elapsed.ToString("R",Culture));
 Debug.Log("CANONICAL_STAGED cutoff="+c+" slot="+(b?"1":"2")+
   " guarded=True"); Debug.Log($"CANONICAL_INTERPOLATED day={c} done=True");
 Debug.Log("CANONICAL_DONE retired=True guarded=True"); } }'''
OTHER = 'class Other { void Run(){ Debug.Log("CANONICAL_COMMITTED oldOwnerRetired=True guarded=True"); } }'


def fake_exe():
    """A real .exe that runs FAKE_PLAYER with its arguments: pip's own script launcher plus a zip."""
    import pip._vendor.distlib as distlib
    data = io.BytesIO()
    with zipfile.ZipFile(data, 'w') as z:
        z.writestr('__main__.py', FAKE_PLAYER)
    return (Path(distlib.__file__).parent / 't64.exe').read_bytes() + f'#!"{sys.executable}"\n'.encode() + data.getvalue()


RASTER = b'fixture KAMIDORI_TEST_RASTER variant= fixture-1'


def plan():
    why = dict(reason='fixture reason', reaches='fixture reach')
    return dict(schema=1, id='999', run='A', title='fixture', scope='999 fixture scope, test raster library, private desktop', subsystem='workflow', changed=['fixture'],
        pins=dict(sources=['Tools/Probes/P/*', 'Ported Game/Assets/Scripts/*.cs']),
        headless=dict(dotnet=Path(sys.executable).as_posix(), sdkVersion='Python ' + sys.version.split()[0], project='Tools/Probes/P/P.csproj', assembly='Probe.dll', packages='Packages', timeoutSeconds=30, **why,
                      stages=[dict(name='store', mode='--store', timeoutSeconds=30, **why), dict(name='reload', mode='--reload', timeoutSeconds=30, continues='store', **why)]),
        unity=dict(name='Fake999Build', testRaster=dict(identity='Tools/Artifacts-Raster/identity.json', librarySha256=hashlib.sha256(RASTER).hexdigest(), **why), **why),
        players=[dict(name='Fake999Player', timeoutSeconds=30, capturePolicy='safe.png only', **why, driver=dict(flag='--canonical-fake', sources=['Ported Game/Assets/Scripts/Driver.cs']),
            args=['-screen-fullscreen', '0', '-logFile', '{run}/Player.log', '--canonical-diagnostic-quiet', '--canonical-fake'],
            verify=dict(complete='CANONICAL_DONE retired=True guarded=True', order=['prepared', 'staged', 'complete'], checks=['cutoff < slot', 'slot == cutoff + 2'], images=['Reference/safe.png'],
                markers=[dict(id='prepared', text='CANONICAL_PREPARED ms=5', count=1), dict(id='staged', pattern=r'CANONICAL_STAGED cutoff=(?P<cutoff>\d+) slot=(?P<slot>\d+) guarded=True', example='CANONICAL_STAGED cutoff=1 slot=2 guarded=True')],
                files=[dict(path='Reference/Listing', emptyDirectory=True), dict(path='Reference/safe.png', bytes=1)],
                onMarker=[dict(text='CANONICAL_PREPARED ms=', createDirectory='Reference/Listing')]),
            frameCosts=dict(journals=[dict(file='journal.tsv', label='active', active=True, scope='fixture intervals')], logs=[dict(label='setup', pattern=r'CANONICAL_PREPARED ms=(?P<ms>\d+)', scope='fixture')]))])


class Fixture(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory(prefix='save milestone ')
        self.addCleanup(temporary.cleanup)
        self.root = Path(temporary.name).resolve()
        for name in R.TOOLS:
            self.write('Tools/Automation/' + name, (HERE / name).read_text(encoding='utf-8') if name != 'Build-CodexFieldDevelopment646.py' else FAKE_646)
        for name, data in {'build': FAKE_BUILD, 'fake.json': '{}', 'Tools/Probes/P/P.csproj': 'project', 'Ported Game/Assets/Scripts/Driver.cs': DRIVER, 'Ported Game/Assets/Scripts/Other.cs': OTHER,
                           'Ported Game/Assets/Editor/E.cs': '// editor', 'Ported Game/ProjectSettings/ProjectVersion.txt': 'm_EditorVersion: 6000.0.1f1\n', 'Ported Game/Saves/QUICKSAVE.KPS': 'save',
                           'Doc/FrameBudgetLedger.json': json.dumps(dict(schema=1, policy='fixture', targetMs=16.67, hardGateMs=33.0, entries=[]))}.items():
            self.write(name, data)
        (self.root / 'player.bin').write_bytes(fake_exe())
        self.write('Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll', 'shipped')
        self.write('Tools/Artifacts-Raster/test.dll', RASTER.decode())
        native = {k: self.write('Tools/Native/TargetRaster/' + n, k) or hashlib.sha256(k.encode()).hexdigest() for k, n in dict(source='sys4_target_raster.cpp', header='test_raster_ex9.h').items()}
        self.identity = dict(native, library='Tools/Artifacts-Raster/test.dll', librarySha256=hashlib.sha256(RASTER).hexdigest(), variant='fixture-1',
                             defaultBuildUnchanged=dict(library=True, object=True), defaultReportsVariant=False)
        self.write('Tools/Artifacts-Raster/identity.json', json.dumps(self.identity))
        self.plan = plan()

    def write(self, name, data):
        path = self.root / name
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(data, encoding='utf-8')

    def run_plan(self, *options, **behaviour):
        self.write('fake.json', json.dumps({k.replace('_', '-') if k.startswith('__') else k: v for k, v in behaviour.items()}))
        self.write('plan.json', json.dumps(self.plan))
        p = subprocess.run([sys.executable, '-I', '-B', '-X', 'utf8', str(self.root / 'Tools/Automation/Run-SaveMilestone.py'), str(self.root / 'plan.json'), *options],
                           capture_output=True, text=True, encoding='utf-8', timeout=120)
        self.output = p.stdout + p.stderr
        return p.returncode

    def out(self, name):
        return json.loads((self.root / 'Tools/Artifacts/Save999/A' / name).read_text(encoding='utf-8'))

    def launches(self):
        path = self.root / 'launches.txt'
        return path.read_text().split() if path.exists() else []

    def ledger(self):
        path = self.root / 'Tools/Artifacts/Workflow/test-stages.jsonl'
        return [json.loads(x) for x in path.read_text(encoding='utf-8').splitlines()] if path.exists() else []

    def registry(self):
        path = self.root / 'Doc/WorkflowFailures.json'
        return list(json.loads(path.read_text(encoding='utf-8'))['entries'].values()) if path.exists() else []

    def failed(self, stage, status, signature, launches, **behaviour):
        """One failure: nonzero exit, no retry, no later stage, one ledger row, one registry entry that names the actual error."""
        self.assertEqual(self.run_plan(**behaviour), 1, self.output)
        execution = self.out('execution.json')
        self.assertEqual(execution['status'], 'FAIL')
        row = next(s for s in execution['stages'] if s['stage'] == stage)
        self.assertEqual(row['status'], status, self.output)
        self.assertEqual(self.launches(), launches)
        self.assertEqual(self.ledger()[-1]['stage'], stage)
        self.assertNotEqual(self.ledger()[-1]['exit'], 0)
        entries = [e for e in self.registry() if e['subsystem'] != 'performance']
        self.assertEqual(len(entries), 1)
        self.assertIn(signature, entries[0]['normalized_signature'])
        self.assertIn(signature, self.output)
        return row


class WholeRun(Fixture):
    def test_pass_records_every_build_and_player(self):
        self.assertEqual(self.run_plan(), 0, self.output)
        self.assertEqual(self.launches(), ['build', '--store', '--reload', 'unity', 'player'])
        names = ['headless-build', 'headless-store', 'headless-reload', 'unity-build', 'test-raster', 'player-Fake999Player']
        self.assertEqual([(r['stage'], r['exit']) for r in self.ledger()], [(n, 0) for n in names])
        self.assertEqual(set(self.ledger()[0]), {'milestone', 'stage', 'reason', 'start', 'seconds', 'exit', 'log'})
        self.assertEqual({r['milestone'] for r in self.ledger()}, {'999-A fixture'})
        out = self.root / 'Tools/Artifacts/Save999/A'
        self.assertEqual(sorted(x.name for x in (out / 'store').iterdir()), ['reload.txt', 'store.txt'])
        self.assertTrue((out / 'Sources/Ported Game/Assets/Scripts/Driver.cs').is_file())
        self.assertFalse((out / 'Sources/Ported Game/Saves').exists())
        self.assertIn('Ported Game/Saves/QUICKSAVE.KPS', [x['path'] for x in self.out('intent.json')['protected']])
        self.assertEqual(self.out('execution.json')['stages'][-1]['outcome'], dict(cutoff=1, slot=3))
        # A 40 ms frame and a broken row stay visible although the run passed.
        entries = json.loads((self.root / 'Doc/FrameBudgetLedger.json').read_text())['entries']
        self.assertEqual([(e['id'], e['observations'][0]['ms'], len(e['failureIds'])) for e in entries], [('FB-001', 5.0, 0), ('FB-002', 40.0, 1)])
        self.assertIn('partial=1', self.registry()[0]['normalized_signature'])
        self.assertIn('FB-002', (self.root / 'Doc/FrameBudgetLedger.md').read_text())

    def test_dry_run_launches_and_writes_nothing(self):
        self.write('plan.json', json.dumps(self.plan))
        before = sorted(self.root.rglob('*'))
        self.assertEqual(self.run_plan('--dry-run'), 0, self.output)
        self.assertEqual(sorted(self.root.rglob('*')), before)
        self.assertIn('NuGet package cache Packages is missing', self.output)

    def test_existing_output_is_refused(self):
        for folder in ('Save999/A', 'Frontend576/Fake999Build', 'Frontend576/Fake999Player'):
            with self.subTest(folder=folder):
                path = self.root / 'Tools/Artifacts' / folder
                path.mkdir(parents=True)
                self.assertEqual(self.run_plan(), 2)
                self.assertIn('evidence is never overwritten', self.output)
                self.assertEqual((self.launches(), self.ledger(), list(path.iterdir())), ([], [], []))
                path.rmdir()

    def test_failed_build_never_tests_the_leftover_binary(self):
        self.failed('headless-build', 'FAIL_EXIT', 'error CS0103', ['build'], build='fail')
        self.assertTrue((self.root / 'Tools/Artifacts/Save999/A/Build/Probe.dll').is_file())
        self.assertEqual({s['status'] for s in self.out('execution.json')['stages'][1:]}, {'NOT_RUN'})

    def test_build_without_output(self):
        self.failed('headless-build', 'FAIL_OUTPUT', 'without a fresh Probe.dll', ['build'], build='no-output')

    def test_binary_replaced_during_a_stage(self):
        self.failed('headless-store', 'FAIL_BINARY_CHANGED', 'Test binary changed', ['build', '--store'], **{'--store': 'replace-binary'})

    def test_source_changed_during_run(self):
        self.failed('headless-store', 'FAIL_PIN_CHANGED', 'Driver.cs', ['build', '--store'], **{'--store': 'change-source'})

    def test_source_added_during_the_build_is_not_accepted(self):
        self.failed('headless-build', 'FAIL_PIN_CHANGED', 'Added.cs', ['build'], build='add-source')

    def test_source_added_during_a_stage_is_not_accepted(self):
        self.failed('headless-store', 'FAIL_PIN_CHANGED', 'Added.cs', ['build', '--store'], **{'--store': 'add-source'})

    def test_package_folder_is_optional_and_caches_stay_in_the_run(self):
        del self.plan['headless']['packages'], self.plan['unity'], self.plan['players']
        self.assertEqual(self.run_plan('--dry-run'), 0, self.output)
        self.assertIn('"warnings": []', self.output)
        self.assertEqual(self.run_plan(), 0, self.output)
        out = self.root / 'Tools/Artifacts/Save999/A'
        for path in (self.root / 'nuget.txt').read_text().split('|'):
            self.assertTrue(Path(path).is_relative_to(out), path)

    def test_protected_file_changed_during_run(self):
        self.failed('headless-store', 'FAIL_PIN_CHANGED', 'QUICKSAVE.KPS', ['build', '--store'], **{'--store': 'change-protected'})

    def test_timeout_ends_the_owned_tree(self):
        self.plan['headless']['stages'][0]['timeoutSeconds'] = 3
        self.failed('headless-store', 'FAIL_TIMEOUT', 'store exceeded its 3 s timeout', ['build', '--store'], **{'--store': 'hang'})
        child = (self.root / 'child.txt').read_text()
        listed = subprocess.run(['tasklist', '/FI', 'PID eq ' + child, '/FO', 'CSV', '/NH'], capture_output=True, text=True, errors='replace').stdout
        self.assertNotIn(f'"{child}"', listed)
        self.assertIn('PASS every check', (self.root / 'Tools/Artifacts/Save999/A/store.stdout.log').read_text())

    def test_nonzero_exit_with_passing_log(self):
        self.failed('headless-store', 'FAIL_EXIT', 'store exited with code 3', ['build', '--store'], **{'--store': 'exit'})

    def test_blank_last_line_still_names_the_failure(self):
        self.failed('headless-store', 'FAIL_EXIT', 'InvalidOperationException: route stopped at 12/34', ['build', '--store'], **{'--store': 'blank'})

    def test_failed_unity_build_starts_no_player(self):
        self.failed('unity-build', 'FAIL_EDITOR', 'error CS1002', ['build', '--store', '--reload', 'unity'], unity='fail')

    def test_blocked_unity_build_names_its_reason_and_keeps_the_preflight(self):
        row = self.failed('unity-build', 'BLOCKED_LICENSE_CHECK', 'BLOCKED_LICENSE_CHECK: fixture CLI unavailable', ['build', '--store', '--reload', 'unity'], unity='blocked')
        failure = json.loads((self.root / row['failure']).read_text(encoding='utf-8'))
        self.assertEqual(failure['signature'], 'fixture CLI unavailable')
        self.assertIn('"reason": "fixture CLI unavailable"', failure['raw'])

    def test_unity_build_without_marker(self):
        self.failed('unity-build', 'FAIL_BUILD_IDENTITY', 'success marker', ['build', '--store', '--reload', 'unity'], unity='no-marker')


class PlayerRun(Fixture):
    def setUp(self):
        super().setUp()
        del self.plan['headless']

    def test_player_failures(self):
        cases = dict(exit=('FAIL_EXIT', 'exited with code 7'), exception=('FAIL_EXCEPTION', 'InvalidOperationException: owner missing'), hang=('FAIL_TIMEOUT', 'no completion marker'),
                     capture=('FAIL_CAPTURE_POLICY', 'extra.png'))
        cases.update({'late-exception': (None, 'after completion'), 'bad-value': ('FAIL_VERIFIER', 'cutoff < slot is false')})
        for n, (do, (status, signature)) in enumerate(cases.items()):
            with self.subTest(do=do):
                self.tearDownRun()
                self.plan['players'][0]['timeoutSeconds'] = 6 if do == 'hang' else 30
                if status is None:  # the log is polled, so either check may see the late exception first; both must fail
                    self.assertEqual(self.run_plan(player=do), 1, self.output)
                    self.assertIn(self.out('execution.json')['stages'][-1]['status'], ('FAIL_EXCEPTION', 'FAIL_VERIFIER'))
                    continue
                row = self.failed('player-Fake999Player', status, signature, ['unity', 'player'], player=do)
                execution = json.loads((self.root / row['run'] / 'execution.json').read_text())
                self.assertTrue(execution['ownedProcessRetired'])
                self.assertEqual(self.out('execution.json')['stages'][-1]['frameCosts']['status'], 'LEDGERED')

    def test_planned_exceptions(self):
        self.plan['players'][0]['verify']['expectExceptions'] = ['InvalidOperationException: planned fault of this test 1.', 'refusal=InvalidOperationException: closed after the planned fault.']
        for do, code in {'planned': 0, 'planned-twice': 1, 'planned-other': 1, 'none': 1}.items():
            with self.subTest(do=do):
                self.tearDownRun()
                self.assertEqual(self.run_plan(player=do), code, self.output)
                if code:
                    self.assertIn(self.out('execution.json')['stages'][-1]['status'], ('FAIL_EXCEPTION', 'FAIL_VERIFIER'))
        self.plan['players'][0]['verify']['expectExceptions'] = ['Exception: ']
        self.tearDownRun()
        self.assertNotEqual(self.run_plan(player='planned'), 0)

    def tearDownRun(self):
        shutil.rmtree(self.root / 'Tools/Artifacts', ignore_errors=True)
        for name in ('launches.txt', 'Doc/WorkflowFailures.json'):
            (self.root / name).unlink(missing_ok=True)
        self.write('Doc/FrameBudgetLedger.json', json.dumps(dict(schema=1, policy='fixture', targetMs=16.67, hardGateMs=33.0, entries=[])))

    def test_reused_build_and_its_staleness(self):
        self.assertEqual(self.run_plan(), 0, self.output)
        self.plan.update(run='B', unity=dict(self.plan['unity'], reuse=True))
        self.plan['players'][0]['name'] = 'Fake999PlayerB'
        build = self.root / 'Tools/Artifacts/Frontend576/Fake999Build/Build/KamidoriPort_Data/Plugins/x86_64/sys4_target_raster.dll'
        self.assertEqual(build.read_text(), 'shipped')
        self.assertEqual(self.run_plan('--dry-run'), 0, self.output)
        self.write('Ported Game/Assets/Scripts/Added.cs', '// not in that build')
        self.assertEqual(self.run_plan(), 2)
        self.assertIn('added after the build: Ported Game/Assets/Scripts/Added.cs', self.output)
        self.assertEqual(self.launches(), ['unity', 'player'])

    def test_missing_marker_stops_before_any_launch(self):
        self.plan['players'][0]['verify']['markers'][0]['text'] = 'CANONICAL_PREPAREDD ms=5'
        self.assertEqual(self.run_plan(), 2)
        self.assertIn("'CANONICAL_PREPAREDD ms=5' is emitted by no pinned source", self.output)
        self.assertEqual((self.launches(), self.ledger()), ([], []))
        self.assertFalse((self.root / 'Tools/Artifacts').exists())

    def test_wrong_drivers_marker_stops_before_any_launch(self):
        self.plan['players'][0]['verify']['markers'][0]['text'] = 'CANONICAL_COMMITTED oldOwnerRetired=True guarded=True'
        self.assertEqual(self.run_plan(), 2)
        self.assertIn("is emitted only by ['Ported Game/Assets/Scripts/Other.cs'], which the selected driver does not name", self.output)
        self.assertEqual(self.launches(), [])

    def script(self, body):
        self.write('Tools/Automation/Old.py', body)
        p = self.plan['players'][0]
        self.plan['players'][0] = dict({k: p[k] for k in ('name', 'timeoutSeconds', 'reason', 'reaches', 'driver')}, script='Tools/Automation/Old.py', frameCostsOmitted='fixture')

    def test_reviewed_script_status_decides(self):
        body = "import sys,json\nfrom pathlib import Path\nF='--canonical-fake'\nM='CANONICAL_STAGED cutoff=(\\\\d+)'\n" \
               "o=Path('Tools/Artifacts/Frontend576')/sys.argv[2];o.mkdir();(o/'stdout.log').write_text('KAMIDORI_TEST_RASTER variant=fixture-1 shippedLibrary=False device=00000000 counts=1/1')\n(o/'execution.json').write_text(json.dumps(dict(status='%s',ownedProcessRetired=True,changedPins=[])))\n"
        self.script(body % 'REPRODUCED_STALL')
        self.failed('player-Fake999Player', 'FAIL_SCRIPT_RESULT', 'REPRODUCED_STALL', ['unity'])
        self.tearDownRun()
        self.script(body % 'PASS_FIXTURE')
        self.assertEqual(self.run_plan(), 0, self.output)
        self.tearDownRun()
        self.script(body.replace('CANONICAL_STAGED cutoff', 'CANONICAL_COMMITTED oldOwnerRetired') % 'PASS_FIXTURE')
        self.assertEqual(self.run_plan(), 2)
        self.assertIn('Other.cs', self.output)
        self.tearDownRun()
        self.script(body % 'PASS_FIXTURE' + "(o/'Player.log').write_text('NullReferenceException: after its verdict')\n")
        self.failed('player-Fake999Player', 'FAIL_EXCEPTION', 'NullReferenceException: after its verdict', ['unity'])


class SeparateDesktop(PlayerRun):
    """The launch and the foreground gate. A violation is simulated by a substituted reader, never by really taking the foreground."""
    test_player_failures = test_reused_build_and_its_staleness = test_missing_marker_stops_before_any_launch = None
    test_wrong_drivers_marker_stops_before_any_launch = test_reviewed_script_status_decides = None

    def change(self, old, new):
        path = self.root / 'Tools/Automation/Player-Desktop.py'
        source = path.read_text(encoding='utf-8')
        self.assertEqual(source.count(old), 1)
        path.write_text(source.replace(old, new), encoding='utf-8')

    def isolated_window(self, report, shown):
        self.assertTrue(shown['visible'])
        self.assertEqual(shown['desktop'], report['desktop'])
        self.assertGreater(report['samples'], 50)
        self.assertGreater(report['maximumGapMs'], 0)
        self.assertGreaterEqual(report['ownedWindowsOnOwnDesktop'], 1)
        self.assertEqual((report['ownedForegroundSamples'], report['ownedWindowsOnUserDesktop'], report['breach'], report['watcherError']), (0, 0, None, None))

    def test_window_program_never_reaches_the_user_desktop(self):
        record, output = self.root / 'foreground.tsv', self.root / 'window.txt'
        with output.open('wb') as o, D.PlayerDesktop(record) as desktop:
            process = desktop.start([sys.executable, '-I', '-c', WINDOW], self.root, o, o)
            self.assertIsNone(process.poll())
            with self.assertRaises(subprocess.TimeoutExpired):
                process.wait(timeout=.05)
            self.assertEqual(process.wait(timeout=30), 4)
        self.isolated_window(desktop.report, json.loads(output.read_text()))
        rows = [x.split('\t') for x in record.read_text().splitlines()]
        self.assertEqual(rows[0], ['seconds', 'foregroundOwnerProcessId'])  # nothing else is recorded about other programs
        self.assertNotIn(str(process.pid), [r[1] for r in rows[1:]])
        self.assertEqual(process.returncode, 4)

    def test_player_started_by_a_script_inherits_the_desktop(self):
        self.script("import subprocess,sys,json\nfrom pathlib import Path\nF='--canonical-fake'\nM='CANONICAL_STAGED cutoff=(\\\\d+)'\n"
                    "o=Path('Tools/Artifacts/Frontend576')/sys.argv[2];o.mkdir()\ns=subprocess.STARTUPINFO();s.dwFlags|=subprocess.STARTF_USESHOWWINDOW;s.wShowWindow=0;(o/'stdout.log').write_text('KAMIDORI_TEST_RASTER variant=fixture-1 shippedLibrary=False device=00000000 counts=1/1')\n"
                    f"with (o/'window.txt').open('wb') as f:c=subprocess.Popen([sys.executable,'-I','-c',{WINDOW!r}],startupinfo=s,creationflags=subprocess.CREATE_NO_WINDOW,stdout=f).wait(30)\n"
                    "(o/'execution.json').write_text(json.dumps(dict(status='PASS_FIXTURE' if c==4 else 'FAIL',ownedProcessRetired=True,changedPins=[])))\n")
        self.assertEqual(self.run_plan(), 0, self.output)
        row = self.out('execution.json')['stages'][-1]
        self.isolated_window(row['foreground'], json.loads((self.root / row['run'] / 'window.txt').read_text()))

    def test_direct_player_records_the_watch(self):
        self.assertEqual(self.run_plan(), 0, self.output)
        row = self.out('execution.json')['stages'][-1]
        run = self.root / row['run']
        self.assertEqual(json.loads((run / 'execution.json').read_text())['foreground'], row['foreground'])
        self.assertIn(row['foreground']['desktop'], json.loads((run / 'owned-process.json').read_text())['desktop'])
        self.assertEqual((row['foreground']['breach'], row['foreground']['ownedForegroundSamples']), (None, 0))
        self.assertTrue((run / 'foreground.tsv').is_file())

    def test_no_desktop_or_no_watch_starts_no_player(self):
        broken = {'no desktop': ('self.desktop = user.CreateDesktopW(', 'self.desktop = None and user.CreateDesktopW('), 'no watch': ('pid = self.foreground()', "raise OSError('cannot read')")}
        for script in (False, True):
            for name, change in broken.items():
                with self.subTest(name=name, script=script):
                    self.tearDownRun()
                    self.write('Tools/Automation/Player-Desktop.py', (HERE / 'Player-Desktop.py').read_text(encoding='utf-8'))
                    self.change(*change)
                    self.plan = plan()
                    del self.plan['headless']
                    if script:
                        self.script("F='--canonical-fake'\nM='CANONICAL_STAGED cutoff=(\\\\d+)'\nopen('launches.txt','a').write('script')\n")
                    row = self.failed('player-Fake999Player', 'FAIL_DESKTOP', 'player not started', ['unity'])
                    self.assertIn('never falls back' if name == 'no desktop' else 'cannot read', json.loads((self.root / row['failure']).read_text())['raw'])

    def test_foreground_violation_ends_the_owned_player_at_once(self):
        self.change('pid = self.foreground()', 'pid = self.process.pid if self.process else self.foreground()')
        row = self.failed('player-Fake999Player', 'FAIL_FOREGROUND', 'reached the user desktop', ['unity'], player='hang')
        execution = json.loads((self.root / row['run'] / 'execution.json').read_text())
        self.assertEqual(execution['status'], 'FAIL_FOREGROUND')
        self.assertTrue(execution['ownedProcessRetired'])
        self.assertLess(execution['seconds'], 15)
        self.assertGreater(execution['foreground']['ownedForegroundSamples'], 0)

    def test_foreground_violation_by_a_script_player_and_failed_watch(self):
        body = "import time\nF='--canonical-fake'\nM='CANONICAL_STAGED cutoff=(\\\\d+)'\ntime.sleep(25)\n"
        for change, text in (('pid = self.process.pid if self.process else self.foreground()', 'owned the foreground'), ("pid = 1 // (self.process is None)", 'watcher failed')):
            with self.subTest(text=text):
                self.tearDownRun()
                self.write('Tools/Automation/Player-Desktop.py', (HERE / 'Player-Desktop.py').read_text(encoding='utf-8'))
                self.change('pid = self.foreground()', change)
                self.plan = plan()
                del self.plan['headless']
                self.script(body)
                row = self.failed('player-Fake999Player', 'FAIL_FOREGROUND', 'reached the user desktop', ['unity'])
                self.assertIn(text, row['foreground']['breach'])
                self.assertLess(row['foreground']['seconds'], 15)


class TestRaster(PlayerRun):
    """The Direct3D 9Ex library: one replaced file, reported by the player itself, and always labelled."""
    test_player_failures = test_reused_build_and_its_staleness = test_missing_marker_stops_before_any_launch = None
    test_wrong_drivers_marker_stops_before_any_launch = test_reviewed_script_status_decides = None

    def test_label_hashes_and_report_are_recorded(self):
        self.assertEqual(self.run_plan(), 0, self.output)
        execution = self.out('execution.json')
        self.assertEqual(execution['raster'], R.RASTER_LABEL)
        row = execution['stages'][-1]
        run = self.root / row['run']
        for r in (row['raster'], json.loads((run / 'test-raster.json').read_text())):
            self.assertEqual((r['label'], r['shippedLibrary'], r['reportedVariants'], r['devicesCreated'], r['presentResultsAtLeast']), (R.RASTER_LABEL, False, ['fixture-1'], 1, {'08760878': 100}))
            self.assertEqual((r['librarySha256'], r['replacedLibrarySha256']), (self.identity['librarySha256'], hashlib.sha256(b'shipped').hexdigest()))
        self.assertEqual(json.loads((run / 'execution.json').read_text())['raster']['label'], R.RASTER_LABEL)
        copied = json.loads((self.root / 'Tools/Artifacts/Frontend576' / row['raster']['build'] / 'test-raster.json').read_text())
        self.assertEqual(len(copied['files']), 4)
        self.assertEqual((self.root / 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll').read_text(), 'shipped')
        entry = json.loads((self.root / 'Doc/FrameBudgetLedger.json').read_text())['entries'][0]
        self.assertTrue(entry['where'].startswith('NOT VALID FOR TIMING ACCEPTANCE'))

    def test_wrong_library_is_refused_before_any_launch(self):
        cases = {'differs from the plan': lambda: self.plan['unity']['testRaster'].update(librarySha256='0' * 64), 'hash differs': lambda: self.write('Tools/Artifacts-Raster/test.dll', 'other'),
                 'another source': lambda: self.write('Tools/Native/TargetRaster/sys4_target_raster.cpp', 'edited'),
                 'not proved unchanged': lambda: self.write('Tools/Artifacts-Raster/identity.json', json.dumps(dict(self.identity, defaultBuildUnchanged=dict(library=False)))),
                 'variant report': lambda: (self.write('Tools/Artifacts-Raster/test.dll', 'plain'), self.plan['unity']['testRaster'].update(librarySha256=hashlib.sha256(b'plain').hexdigest()),
                                            self.write('Tools/Artifacts-Raster/identity.json', json.dumps(dict(self.identity, librarySha256=hashlib.sha256(b'plain').hexdigest())))),
                 'cannot create its Direct3D 9 device': lambda: self.plan['unity'].pop('testRaster'), 'scope must state': lambda: self.plan.update(scope='999 fixture scope')}
        for message, change in cases.items():
            with self.subTest(message=message):
                self.setUp()
                change()
                self.assertEqual(self.run_plan(), 2, self.output)
                self.assertIn(message, self.output)
                self.assertEqual((self.launches(), self.ledger()), ([], []))

    def test_too_long_copied_paths_stop_before_any_player(self):
        # The proof run UnityH stopped because one copied file had exactly 260 characters in its path.
        script = self.root / 'Tools/Automation/Run-SaveMilestone.py'
        source = script.read_text(encoding='utf-8')
        self.assertEqual(source.count('>= 260]'), 1)
        longest = len(str((self.root / 'Tools/Artifacts/Frontend576').resolve() / 'TestRaster999A/Build' / R.RASTER_LIBRARY))
        limit = lambda n: script.write_text(source.replace('>= 260]', f'>= {n}]'), encoding='utf-8')
        limit(longest + 1)
        self.assertEqual(self.run_plan(), 0, self.output)
        self.plan.update(run='B', unity=dict(self.plan['unity'], reuse=True))
        self.plan['players'][0]['name'] = 'Fake999PlayerB'
        limit(longest)
        before = self.launches()
        self.assertEqual(self.run_plan(), 2, self.output)
        self.assertIn('Choose a shorter run name', self.output)
        self.assertEqual(self.launches(), before)
        self.setUp()
        script = self.root / 'Tools/Automation/Run-SaveMilestone.py'
        script.write_text(source.replace('>= 260]', '>= 10]'), encoding='utf-8')
        self.assertEqual(self.run_plan(), 1, self.output)
        self.assertEqual(([s['status'] for s in self.out('execution.json')['stages'][-2:]], self.launches()), (['FAIL_TEST_RASTER', 'NOT_RUN'], ['unity']))

    def test_other_differences_and_missing_report_fail(self):
        cases = dict(tamper=('FAIL_TEST_RASTER', 'sys4_sprite_math.dll'), extra=('FAIL_TEST_RASTER', 'extra.dll'), silent=('FAIL_RASTER_VARIANT', 'did not report'))
        cases['other-variant'] = ('FAIL_RASTER_VARIANT', 'did not report')
        for do, (status, signature) in cases.items():
            with self.subTest(do=do):
                self.tearDownRun()
                self.failed('player-Fake999Player', status, signature, ['unity', 'player'], player=do)

    def test_test_library_inside_a_normal_build_is_refused(self):
        self.failed('unity-build', 'FAIL_BUILD_IDENTITY', 'not the shipped project library', ['unity'], unity='test-library')

    def test_mislabelled_result_is_not_accepted(self):
        path = self.root / 'Tools/Automation/Run-SaveMilestone.py'
        source = path.read_text(encoding='utf-8')
        self.assertEqual(source.count('return dict(label=RASTER_LABEL, shippedLibrary=False'), 1)
        path.write_text(source.replace('return dict(label=RASTER_LABEL, shippedLibrary=False', "return dict(label='shipped library', shippedLibrary=True"), encoding='utf-8')
        self.assertEqual(self.run_plan(), 1, self.output)
        execution = self.out('execution.json')
        self.assertEqual((execution['status'], execution['stages'][-1]['status']), ('FAIL', 'FAIL_LABEL'))

    def test_pending_stage_never_passes(self):
        self.plan['pending'] = [dict(name='save-restart-load', reason='saving is not enabled')]
        self.assertEqual(self.run_plan(), 1, self.output)
        execution = self.out('execution.json')
        self.assertEqual((execution['status'], execution['pending'][0]['status']), ('INCOMPLETE', 'PENDING'))
        self.assertEqual({s['status'] for s in execution['stages']}, {'PASS'})
        self.assertEqual(self.registry()[0]['subsystem'], 'performance')  # only the slow fixture frame; pending work is not a failure


class Refusals(Fixture):
    def test_unsafe_or_stale_plans(self):
        player = lambda p: p['players'][0]
        cases = {'scope must name milestone 999': lambda p: p.update(scope='943 copied text'), "unknown ['labels']": lambda p: p.update(labels='x'),
                 'player run name must contain milestone 999': lambda p: player(p).update(name='Fake998Player'),
                 "missing ['reaches']": lambda p: p['headless']['stages'][0].pop('reaches'), 'matches no file': lambda p: p['pins']['sources'].append('Tools/Gone/*.cs'),
                 'never copied sources': lambda p: p['pins']['sources'].append('Ported Game/Saves/*'), 'workspace-relative path required': lambda p: p['pins']['sources'].append('../*'),
                 "refused arguments ['--canonical-user-room']": lambda p: player(p)['args'].append('--canonical-user-room'), "refused arguments ['-batchmode']": lambda p: player(p)['args'].append('-batchmode'),
                 "refused arguments ['--canonical-original-reload933-user']": lambda p: player(p)['args'].append('--canonical-original-reload933-user'),
                 "refused arguments ['C:/elsewhere']": lambda p: player(p)['args'].append('C:/elsewhere'), 'exactly once': lambda p: player(p)['args'].extend(['-screen-fullscreen', '1']),
                 "Reference and save files": lambda p: p['pins']['sources'].append('ported game/saves/*'),
                 "checks use values that no pattern captures: ['cutof']": lambda p: player(p)['verify'].update(checks=['cutof < slot']),
                 'quiet diagnostic is mandatory': lambda p: player(p)['args'].remove('--canonical-diagnostic-quiet'), 'pattern needs an example': lambda p: player(p)['verify']['markers'][1].pop('example'),
                 'why frames are not ledgered': lambda p: player(p).pop('frameCosts'), 'wrong driver selected': lambda p: player(p)['driver'].update(sources=['Ported Game/Assets/Scripts/Other.cs'])}
        for message, change in cases.items():
            with self.subTest(message=message):
                self.plan = plan()
                change(self.plan)
                self.assertEqual(self.run_plan(), 2, self.output)
                self.assertIn(message, self.output)
        self.assertEqual((self.launches(), self.ledger()), ([], []))

    def test_stage_runner_ledgers_timeouts_and_failed_starts(self):
        stage = lambda name, *command: dict(name=name, command=list(command), reason='r', reaches='r', timeoutSeconds=2)
        self.write('stages.json', json.dumps(dict(milestone='999', changed=['x'], stages=[stage('slow', sys.executable, '-c', 'import time;time.sleep(60)'), stage('absent', 'no-such-program-999'), stage('ok', sys.executable, '-c', '')])))
        start = time.monotonic()
        p = subprocess.run([sys.executable, str(self.root / 'Tools/Automation/Run-TestStages.py'), str(self.root / 'stages.json'), str(self.root / 'Out')], capture_output=True, text=True, timeout=60)
        self.assertEqual(p.returncode, 1, p.stderr)
        self.assertLess(time.monotonic() - start, 30)
        exits = [r['exit'] for r in self.ledger()]
        self.assertEqual((exits[0], exits[1].split(':')[0], exits[2]), ('timeout', 'FileNotFoundError', 0))


class Markers(unittest.TestCase):
    def emits(self, marker):
        return any(R.emits(t, marker) for t in R.templates(DRIVER))

    def test_source_templates(self):
        for good in ('CANONICAL_STAGED cutoff=12 slot=1 guarded=True', 'CANONICAL_STAGED cutoff=', 'CANONICAL_PREPARED ms=5.25', 'CANONICAL_INTERPOLATED day=3 done=True'):
            self.assertTrue(self.emits(good), good)
        for bad in ('CANONICAL_STAGED cutoff=1 slot=2 guarded=False', 'CANONICAL_STAGED slot=2', 'CANONICAL_DONE retired=True guarded=True extra=1', 'CANONICAL_COMMENT never=True', 'CANONICAL_INTERPOLATED day=3 other'):
            self.assertFalse(self.emits(bad), bad)

    def test_checks_are_comparisons_only(self):
        run = lambda c: R.holds(ast.parse(c, mode='eval').body, dict(a=1, b=3))
        self.assertTrue(run('a < b') and run('b == a + 2') and not run('a > 1'))
        for bad in ('__import__("os")', 'a', 'a.real == 1', 'print(a) == 1'):
            with self.assertRaises(ValueError):
                run(bad)


@unittest.skipUnless((EVIDENCE / 'Tools/Artifacts/Frontend576/CodexLoad945SaveC/Player.log').is_file(), 'retained 945 player evidence not present')
class Retained945(unittest.TestCase):
    """The real case: 945SaveC finished, but its verifier expected a marker of the RestoreViewDriver834 route."""
    WRONG = 'CANONICAL_RESTORE834_COMMITTED oldOwnerRetired=True firstFrameReady=True guarded=True shippingLoad=False'
    RUN = 'Tools/Artifacts/Frontend576/CodexLoad945SaveC'

    def setUp(self):
        root, R.ROOT = R.ROOT, EVIDENCE
        self.addCleanup(setattr, R, 'ROOT', root)
        self.player = json.loads((HERE / 'Plans/Save945Player.example.json').read_text(encoding='utf-8'))['players'][0]
        self.sources = R.pinned_files(R.UNITY_SOURCES, 'test')

    def test_wrong_marker_is_refused_before_launch(self):
        rows, warnings = R.preflight(self.player, self.sources)
        self.assertTrue(all(r['sources'] and r['retainedLogs'] for r in rows) and not warnings, (rows, warnings))
        self.player['verify']['markers'].append(dict(id='committed', text=self.WRONG))
        with self.assertRaisesRegex(R.Refused, r'(?s)RESTORE834_COMMITTED.*emitted only by .*Sys4CanonicalRestoreViewDriver834\.cs'):
            R.preflight(self.player, self.sources)

    def test_other_drivers_log_is_not_accepted(self):
        self.player['driver']['retainedLogs'] = ['Tools/Artifacts/Frontend576/CodexLoad945CostsA/Player.log']
        with self.assertRaisesRegex(R.Refused, 'belongs to another driver'):
            R.preflight(self.player, self.sources)

    def test_naming_the_other_source_still_warns(self):
        self.player['driver']['sources'].append('Ported Game/Assets/Scripts/Sys4CanonicalRestoreViewDriver834.cs')
        self.player['verify']['markers'].append(dict(id='committed', text=self.WRONG))
        self.assertIn('RESTORE834_COMMITTED is absent from completed retained log', ' '.join(R.preflight(self.player, self.sources)[1]))

    def test_verifier_on_the_retained_output(self):
        run, verify = EVIDENCE / self.RUN, self.player['verify']
        outcome = R.evaluate(R.text(run / 'Player.log'), run, verify)
        recorded = json.loads((EVIDENCE / 'Tools/Artifacts/Save945/UnitySaveVerifiedD/execution.json').read_text(encoding='utf-8'))
        self.assertEqual(outcome, {k: recorded[k] for k in ('cutoff', 'inputSlot', 'frames', 'valueBytes', 'valueHash')})
        wrong = copy.deepcopy(verify)
        wrong['markers'].append(dict(id='committed', text=self.WRONG))
        with self.assertRaisesRegex(AssertionError, 'RESTORE834_COMMITTED'):
            R.evaluate(R.text(run / 'Player.log'), run, wrong)

    def test_945G_example_matches_the_numbered_script(self):
        path = EVIDENCE / 'Tools/Automation/Build-Save945G.py'
        example = json.loads((HERE / 'Plans/Save945G.example.json').read_text(encoding='utf-8'))
        main = next(n for n in ast.parse(path.read_text(encoding='utf-8')).body if isinstance(n, ast.FunctionDef) and n.name == 'main')
        value = next(n.value for n in main.body if isinstance(n, ast.Assign) and n.targets[0].id == 'sources')
        sources = eval(compile(ast.Expression(value), str(path), 'eval'), dict(ROOT=EVIDENCE, Path=Path, __file__=str(path)))
        stages = ast.literal_eval(next(n.iter for n in main.body if isinstance(n, ast.For) and isinstance(n.target, ast.Tuple)))
        self.assertEqual([(s['name'], s['mode']) for s in example['headless']['stages']], stages)
        self.assertEqual(R.pinned_files(example['pins']['sources'], 'test'), {p.relative_to(EVIDENCE).as_posix() for p in sources} - {'Tools/Automation/Build-Save945G.py'})
        old = {s['stage']: s['command'] for s in json.loads((EVIDENCE / 'Tools/Artifacts/Save945/HeadlessG/execution.json').read_text(encoding='utf-8'))['stages']}
        out = EVIDENCE / 'Tools/Artifacts/Save945/HeadlessG'
        same = lambda a, b: self.assertEqual([os.path.normcase(x) for x in a], [os.path.normcase(x) for x in b])
        same(R.build_command(example, out), old['build'])
        for s in example['headless']['stages']:
            same(R.headless_command(example, out, s)[0] + [s['mode']], old[s['name']])


if __name__ == '__main__':
    unittest.main(verbosity=2)
