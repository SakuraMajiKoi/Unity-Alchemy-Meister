"""Read-only user video evidence. Bounded FFmpeg; no sound playback/OCR.

Export only requested reference samples, with lower text area blackened before
inspection. Original recordings never change. Not a desktop capture tool.
"""
import argparse, hashlib, json, subprocess
from pathlib import Path
from PIL import Image, ImageDraw

parser = argparse.ArgumentParser()
parser.add_argument('root', type=Path)
parser.add_argument('output', type=Path)
parser.add_argument('--times', default='2,4,6,8,10,12,14,16')
args = parser.parse_args()
root = args.root.resolve()
output = args.output.resolve()
if not output.is_relative_to(root):
    raise SystemExit('Reference output outside workspace')
output.mkdir(parents=True, exist_ok=True)
bin_dir = root / 'Tools/Artifacts/CombatC2e/Dependencies/SDK/ffmpeg-n8.1-latest-win64-lgpl-shared-8.1/bin'
times = [float(s) for s in args.times.split(',')]
if len(times)>32 or any(t<0 or t>29 for t in times):
    raise SystemExit('Reference sample bounds exceeded')
records=[]
for stamp, animation in [('15-25-26', True), ('15-23-54', False)]:
    files=list((root/'Doc').glob(f'*2026-10-03 {stamp}.mp4'))
    if len(files)!=1: raise SystemExit('Reference missing/ambiguous')
    source=files[0]; before=hashlib.sha256(source.read_bytes()).hexdigest().upper()
    metadata=json.loads(subprocess.run([str(bin_dir/'ffprobe.exe'),'-v','error','-show_format','-show_streams','-of','json',str(source)],capture_output=True,timeout=60,check=True).stdout)
    record={'source':str(source.relative_to(root)),'animationsEnabled':animation,'sha256':before,'metadata':metadata,'samples':[]}
    sheet=Image.new('RGB',(640*4,384*((len(times)+3)//4)))
    draw=ImageDraw.Draw(sheet)
    for index,at in enumerate(times):
        frame=output/f'{stamp}-{at:06.3f}.png'
        subprocess.run([str(bin_dir/'ffmpeg.exe'),'-v','error','-nostdin','-ss',str(at),'-i',str(source),'-an','-frames:v','1','-vf','scale=640:360,drawbox=x=0:y=214:w=iw:h=ih-214:color=black:t=fill','-y',str(frame)],capture_output=True,timeout=60,check=True)
        image=Image.open(frame).convert('RGB');x=index%4*640;y=index//4*384
        sheet.paste(image,(x,y+24));draw.text((x+8,y+5),f'{stamp} / {at:.3f}s / lower text masked',fill='white')
        record['samples'].append({'requestedSeconds':at,'file':frame.name,'sha256':hashlib.sha256(frame.read_bytes()).hexdigest().upper()})
    sheet.save(output/f'{stamp}-sheet.png')
    if hashlib.sha256(source.read_bytes()).hexdigest().upper()!=before: raise SystemExit('User reference changed')
    records.append(record)
(output/'reference-identity.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8')
print('PASS: read-only reference samples; lower text masked, no audio playback/OCR.')
