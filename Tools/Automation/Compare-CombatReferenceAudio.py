"""Read-only numeric PCM correspondence; no audio playback or decoded exports."""
import argparse, hashlib, json, subprocess
from pathlib import Path
import numpy as np

parser = argparse.ArgumentParser()
parser.add_argument('root', type=Path)
parser.add_argument('output', type=Path)
args = parser.parse_args()
root, output = args.root.resolve(), args.output.resolve()
if not output.is_relative_to(root): raise SystemExit('Output outside workspace')
output.mkdir(parents=True, exist_ok=True)
ffmpeg = root/'Tools/Artifacts/CombatC2e/Dependencies/SDK/ffmpeg-n8.1-latest-win64-lgpl-shared-8.1/bin/ffmpeg.exe'
videos = list((root/'Doc').glob('*2026-10-03 15-25-26.mp4'))
if len(videos) != 1: raise SystemExit('Reference missing/ambiguous')
video = videos[0]
def sha(path): return hashlib.sha256(path.read_bytes()).hexdigest().upper()
def pcm(path, maximum):
    data = subprocess.run([str(ffmpeg), '-v','error','-nostdin','-i',str(path),'-t',str(maximum),
        '-vn','-ac','1','-ar','12000','-f','f32le','pipe:1'],capture_output=True,timeout=60,check=True).stdout
    return np.frombuffer(data,dtype='<f4').astype(np.float64)
before = sha(video)
signal = pcm(video,14)
records=[]
for name in ['MVB010.MPG','MVB020.MPG','MVB002.MPG','MVB040.MPG']:
    source = root/'Tools/Artifacts/CombatC3Animated/Transport'/name
    source_hash=sha(source)
    template=pcm(source,2)
    template-=template.mean()
    n=1 << (len(signal)+len(template)-1).bit_length()
    correlation=np.fft.irfft(np.fft.rfft(signal,n)*np.conj(np.fft.rfft(template,n)),n)[:len(signal)-len(template)+1]
    energy=np.concatenate(([0],np.cumsum(signal*signal)))
    window=energy[len(template):]-energy[:-len(template)]
    score=correlation/np.sqrt(np.maximum(window*np.dot(template,template),1e-30))
    peaks=[]
    for _ in range(4):
        index=int(np.argmax(score));value=float(score[index])
        peaks.append({'seconds':index/12000,'correlation':value})
        score[max(0,index-6000):min(len(score),index+6000)]=-2
    if sha(source)!=source_hash: raise SystemExit('Source changed')
    records.append({'source':name,'sha256':source_hash,'pcmSeconds':len(template)/12000,'peaks':peaks})
if sha(video)!=before: raise SystemExit('Reference changed')
result={'reference':str(video.relative_to(root)),'sha256':before,'method':'normalized mono PCM FFT correlation at 12000 Hz; strongest separated peaks; no onset/gain proof from low correlations','records':records}
(output/'audio-correspondence.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps(records,indent=2))
