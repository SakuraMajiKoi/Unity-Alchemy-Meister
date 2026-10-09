"""Download pinned official codec source references; execute no downloaded code."""
from pathlib import Path
import argparse, hashlib, io, json, tarfile, subprocess

parser = argparse.ArgumentParser()
parser.add_argument('output')
parser.add_argument('--versions',nargs='+',choices=['1.0','1.0.1','1.1.2','1.2.3','1.3.2'],default=['1.0.1','1.1.2','1.2.3','1.3.2'])
args = parser.parse_args()
root = Path.cwd().resolve()
output = (root / args.output).resolve()
if not output.is_relative_to(root) or output.exists():
    raise SystemExit('Fresh workspace evidence directory required')
output.mkdir(parents=True)
base = 'https://ftp.osuosl.org/pub/xiph/releases/vorbis/'
def fetch(name):
    result = subprocess.run(['curl.exe','--fail','--silent','--show-error','--max-time','30','--max-filesize','8388608',base+name],capture_output=True,timeout=35)
    if result.returncode:
        detail = result.stderr.decode('utf-8',errors='replace')[:1024]
        (output / 'failure.json').write_text(json.dumps({'status':'FAIL_SOURCE_FETCH','url':base+name,'error':detail},indent=2)+'\n',encoding='utf-8')
        raise SystemExit('Source fetch failed: ' + detail)
    data = result.stdout
    if len(data) > 8 * 1024 * 1024:
        raise ValueError('Bounded public source response exceeded')
    return data
checksums = fetch('SHA256SUMS')
(output / 'SHA256SUMS').write_bytes(checksums)
expected = {}
for line in checksums.decode('ascii').splitlines():
    words = line.split()
    if len(words) == 2 and len(words[0]) == 64:
        expected[words[1].lstrip('*')] = words[0].lower()
selected = ['COPYING', 'include/vorbis/codec.h', 'lib/block.c', 'lib/synthesis.c', 'lib/codec_internal.h']
reports = []
for version in args.versions:
    name = 'libvorbis-' + version + '.tar.gz'
    if name not in expected:
        raise ValueError('Official SHA256 absent for ' + name)
    data = fetch(name)
    digest = hashlib.sha256(data).hexdigest()
    if digest != expected[name]:
        raise ValueError('Official source hash mismatch for ' + name)
    (output / name).write_bytes(data)
    folder = output / ('libvorbis-' + version)
    files = []
    with tarfile.open(fileobj=io.BytesIO(data),mode='r:gz') as archive:
        for suffix in selected:
            member = archive.getmember('libvorbis-' + version + '/' + suffix)
            if not member.isfile() or member.size > 1024 * 1024:
                raise ValueError('Uncaptured source member ' + suffix)
            stream = archive.extractfile(member)
            if stream is None:
                raise ValueError('Missing selected source ' + suffix)
            payload = stream.read()
            target = folder / suffix
            target.parent.mkdir(parents=True,exist_ok=True)
            target.write_bytes(payload)
            files.append({'path':target.relative_to(root).as_posix(),'sha256':hashlib.sha256(payload).hexdigest().upper()})
    reports.append({'version':version,'url':base+name,'sha256':digest.upper(),'bytes':len(data),'files':files})
    print('PASS: official libvorbis source' + version + ' SHA256 verified; five selected reference files')
(output / 'identity.json').write_text(json.dumps({'status':'PASS_SOURCE_IDENTITY_ONLY','scope':'Official public BSD source/checksum/selected-file inventory. No compilation, execution, native revision identification or PCM equivalence.', 'sources':reports},indent=2)+'\n',encoding='utf-8')
