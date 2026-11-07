"""Create fresh build-once runner from retained reviewed775B baseline."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Run-Save775B.py').read_text(encoding='utf-8')
s=s.replace('Save775/HeadlessB','Save778/HeadlessA').replace("[('lifetime775'","[('transaction778','--data-transaction778'),('lifetime775'")
s=s.replace('PASS_SCOPED_RAW_CLOCK_LIFETIME775','PASS_SCOPED_DATA_TRANSACTION778').replace('frozen775HeadlessB','frozen778HeadlessA').replace('Save775 raw clock lifetime component batch','Save778 Data publication batch').replace('PASS775 frozen','PASS778 frozen')
s=s.replace('Hostleasecoversanchor/query/journal/Clock.Time/NativeSampleonly;TimerState/Datafieldpublication/privateclock/sourceentry/persistence/nativeepochresume/Unityremainunfinished.','HostleasecoversData pre-stores/query/journal/Clock.Time/NativeSample/TimerState/Data success and fault publication;privateclock/sourceentry/persistence/nativeepochresume/Unityremainunfinished. Single-ownerprotocol,nogeneralconcurrentcallbackAPI.')
with (ROOT/'Tools/Automation/Run-Save778A.py').open('x',encoding='utf-8') as f:f.write(s)
print('PREPARED778Runner')
