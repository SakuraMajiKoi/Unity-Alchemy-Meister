"""Complete affected regressions on the frozen788A binary after runner-only mode correction."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
p=ROOT/'Tools/Automation/Verify-Save788.py'
s=p.read_text().replace("Save788/VerifiedA","Save788/VerifiedB").replace("[('session788','--restore-session788'),('source787','--restore-source787'),('boundary737','--native-load-boundary737'),('guard','--canonical-guard567')]","[('boundary737','--native-boundary737'),('guard','--canonical-guard567')]")
s=s.replace('First execution of frozen788 binary outside sandbox','Runner-only correction of invalid boundary737 mode; already passed session788/source787 retained. Remaining exact frozen788 binary tests outside sandbox')
exec(compile(s,str(Path(__file__)),'exec'))

