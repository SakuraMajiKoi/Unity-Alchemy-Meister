"""Derive new context observer from frozen474 transport; native473 stays the oracle."""
from pathlib import Path
import argparse,subprocess,json,hashlib
r=Path.cwd();p=argparse.ArgumentParser();p.add_argument('--output',required=True);o=Path(p.parse_args().output).resolve()
subprocess.run(['python',str(r/'Tools/Automation/Prepare-ManagedOggWorker474.py'),'--output',str(o)],check=True)
s=(r/'Tools/Probes/ManagedOggWorker474/OwnedOggWorker474.cs').read_text(encoding='utf-8-sig').replace('OwnedOggWorker474','OwnedOggWorker475')
needle='    public int PcmOut(out float[][] samples)';assert s.count(needle)==1
s=s.replace(needle,'    internal Action<float[][],int>? ObservePcm;\n'+needle)
needle='        return count;';assert s.count(needle)==1;s=s.replace(needle,'        if (count > 0) ObservePcm?.Invoke(samples,count);\n'+needle)
(o/'OwnedOggWorker475.cs').write_text(s,encoding='utf-8')
p=o/'Host/Host.csproj';s=p.read_text(encoding='utf-8');s=s.replace(str(r/'Tools/Probes/ManagedOggWorker474/OwnedOggWorker474.cs'),str(o/'OwnedOggWorker475.cs')).replace(str(r/'Tools/Probes/ManagedOggWorker474/Host.cs'),str(r/'Tools/Probes/ManagedOggWorker474/Host475.cs'));s=s.replace('<Compile Include="'+str(o/'TransportTests.cs')+'" />','');p.write_text(s,encoding='utf-8')
pins=json.loads((o/'source-pins.json').read_text());pins=[q for q in pins if not q['path'].endswith('/Host475.cs')]
for f in [Path(__file__).resolve(),r/'Tools/Probes/ManagedOggWorker474/Host475.cs',o/'OwnedOggWorker475.cs',p]:pins.append(dict(path=f.relative_to(r).as_posix(),sha256=hashlib.sha256(f.read_bytes()).hexdigest().upper()))
(o/'source-pins.json').write_text(json.dumps(pins,indent=2)+'\n',encoding='utf-8')
