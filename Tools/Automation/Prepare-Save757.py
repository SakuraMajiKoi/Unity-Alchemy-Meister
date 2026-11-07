"""Retain757 source before/after and fixed affected headless runner."""
from pathlib import Path
import json,hashlib,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save757';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
shutil.copyfile(ROOT/'Doc/SaveLoadChecklist.json',OUT/'checklist-before.json')
prior=ROOT/'Tools/Artifacts/Save753/HeadlessA/Sources'
for rel in ('Ported Game/Assets/Scripts/Sys4NativeLoadBoundary737.cs','Tools/Probes/CombatBoundaryProbe/NativeLoadBoundary737Tests.cs'):
    p=OUT/'Before'/rel;p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(prior/rel,p)
src=ROOT/'Tools/Automation/Run-NativeBuffer753.py';s=src.read_text().replace('Save753/HeadlessA','Save757/HeadlessA').replace('Frozen753headless build; numeric buffer admission and affected regressions.','Frozen757 caller observation regression and affected guards.').replace('753pre-candidate numericbufferpreflight;331opaqueslots,preparation/prefix/guardregressions.','757 freezes all scoped caller observations before source preparation and checks before publishing. Explicit intervening VFS RNG mutation regression;existing ownership/preparation/guard tests.')
start=s.index('for name,mode in ');end=s.index(':\n',start)
s=s[:start]+"for name,mode in [('boundary737','--native-boundary737'),('observed750','--native-observed-audio750'),('preparation733','--native-load-preparation733'),('guard','--canonical-guard567')]"+s[end:]
with (ROOT/'Tools/Automation/Run-NativeBoundary757.py').open('x',encoding='utf-8') as f:f.write(s)
with (OUT/'risk.json').open('x',encoding='utf-8') as f:json.dump(dict(changed='Boundary737 freezes RNG/flags/input/frame observation before VFS/preparation;checks before publishing. No native constants/admission/B7 behavior changed.',reason='Previous constructor sampled nonaudio fields after Prepare, allowing an intervening mutation to become its baseline. Regression injects RNG change through the actual preparation VFS and demands refusal.',tests='Fresh frozen headless affected boundary/observedbinding/preparation/guard tests,then fresh guardedUnityTitle slot5 tosameprivateprefix/B7guard. Reuse756nativehelpercontracts;no newGhidra or broad unrelated tests.',delegation='Primary direct;resolved child identity for a new delegation not established;no spawn.',scope='Observed managed fields only,not full caller snapshot/native preservation/automatic rollback/adoption. Full owner graph and nativecallee effects remainopen.'),f,indent=2);f.write('\n')
print('Prepared757 focused frozen runner;before sources retained;runtime guard remains.')
