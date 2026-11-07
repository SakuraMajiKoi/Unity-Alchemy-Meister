"""Correct synthetic MOV operand-width inference; retain failedA unchanged."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save781'
source=(OUT/'diagnostic-machine-A.py').read_text()
before="            if op in ('MOV','MOVZX'):self.put(a[0],self.get(a[1]))"
after="""            if op in ('MOV','MOVZX'):
                dst,src=a
                # Ghidra omits the memory width when a register determines it.
                widths={1:'byte ptr ',2:'word ptr ',4:'dword ptr '}
                if '[' in src and not src.startswith(('byte ','word ','dword ')):
                    src=widths[self.size(dst)]+src
                if '[' in dst and not dst.startswith(('byte ','word ','dword ')):
                    dst=widths[self.size(src)]+dst
                self.put(dst,self.get(src))"""
assert before in source
with (OUT/'diagnostic-machine-B.py').open('x',encoding='utf-8') as f:f.write(source.replace(before,after))
source=(ROOT/'Tools/Automation/Test-NativeDiagnostic781.py').read_text().replace("Save781/NumericA","Save781/NumericB").replace('diagnostic-machine-A.py','diagnostic-machine-B.py')
with (ROOT/'Tools/Automation/Test-NativeDiagnostic781B.py').open('x',encoding='utf-8') as f:f.write(source)
print('PREPARED781B;onlynumericinterpreteroperandwidthcorrection;no native/runtimechange')
