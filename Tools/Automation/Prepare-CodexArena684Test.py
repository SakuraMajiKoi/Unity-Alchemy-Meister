"""Create an independent684 test runner while retaining683 source unchanged."""
from pathlib import Path
p=Path('Tools/Automation/Test-CodexTown683.py');s=p.read_text(encoding='utf-8')
old="mode in ('repeat-shop','arena')";assert s.count(old)==1;s=s.replace(old,"mode in ('arena684',)")
old="expected=('Shop Mode authored cancel/Town return PASS visit=2' if mode=='repeat-shop' else 'Arena cancel/Town return PASS')";assert s.count(old)==1;s=s.replace(old,"expected='Organizer684 metadata PASS'")
with Path('Tools/Automation/Test-CodexArena684.py').open('x',encoding='utf-8') as f:f.write(s)
print('Created isolated684 runner from preserved683 source')
