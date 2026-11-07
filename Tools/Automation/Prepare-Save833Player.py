"""Give actual833 verification an accurate selected owned-session scope."""
from pathlib import Path
import ast
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Test-TitleRestore832Owned.py').read_text()
start=s.index("scope='767opt-in");end=s.index("    capturePolicy=",start)
s=s[:start]+"scope='Actual guarded Title selection of original Town05;single private restore client owns canonical saved VM/registry/device/input/font/ADV/images/movieframe/Sound/rawTiming;callback and saved sources complete;normal GameSession Tick/Present/day input yields settled fresh Town frame;ordered all-host retirement. Public candidate execution,active Title replacement,normal Unity Update,all writers/native/persistence/2s/33ms acceptance remain blocked.',\n"+s[end:]
s=s.replace("test='Actual original-save829Towninput/action'","test='Actual original-save833 ownedTownGameSessioninput/action'")
ast.parse(s)
with (ROOT/'Tools/Automation/Test-TitleRestore833Owned.py').open('x') as f:f.write(s)
print('Prepared833actualTitleowned-session verifier;no player execution claim.')
