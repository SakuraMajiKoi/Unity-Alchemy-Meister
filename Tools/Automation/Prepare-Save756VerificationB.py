"""Retain A; derive explicit B verification through the actual allocator wrapper."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
p=ROOT/'Tools/Automation/Test-NativeStringGrowth756.py';s=p.read_text().replace("Save756/GrowthA","Save756/GrowthB")
s=s.replace("('0fc27019c4824e7fb3211bb7fcb0776e','0040aa90')","('0fc27019c4824e7fb3211bb7fcb0776e','0040aa90'),('521ab4d41dd440a2a21944d58cf783cc','00408f40')")
s=s.replace("    with (OUT/'derived-machine.py')", "    source=source.replace(\"'JBE','JGE'):\",\"'JBE','JGE','JA'):\").replace(\"'JGE':self.sf==self.of}\",\"'JGE':self.sf==self.of,'JA':not self.cf and not self.zf}\")\n    with (OUT/'derived-machine.py')",1)
s=s.replace("boundary==0x408f40","boundary==0x55768d").replace("and m.r['ECX']==obj+24","and m.r['ECX']==size")
s=s.replace("and mm.r['ECX']==obj+24","and mm.r['ECX']==size").replace("return 4,newheap","return 0,newheap").replace("m.hooks={0x408f40:allocate","m.hooks={0x55768d:allocate")
s=s.replace('before408F40','before55768D').replace('408F40allocation/free/copy contracts synthetic','Actual408F40wrapper;55768Dallocation/free/copy contracts synthetic').replace('synthetic408F40/free/copy','synthetic55768D/free/copy')
dest=ROOT/'Tools/Automation/Test-NativeStringGrowth756B.py'
with dest.open('x',encoding='utf-8') as f:f.write(s)
print('Prepared separate GrowthB: actual408F40body, normal55768D contract;A retained.')
