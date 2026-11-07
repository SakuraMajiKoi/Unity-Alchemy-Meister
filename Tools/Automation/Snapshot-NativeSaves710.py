"""User-authorized read-only snapshot. Never opens a source for writing."""
from pathlib import Path
import hashlib,json,os,re,time,traceback

r=Path(__file__).resolve().parents[2]
source=Path.home()/'AppData/Local/Eushully/神採りアルケミーマイスター'
out=r/'Ported Game/Saves/NativeImport710/InputsA'
artifact=r/'Tools/Artifacts/Save710'
artifact.mkdir(exist_ok=True)
def digest(b):return hashlib.sha256(b).hexdigest()
def ordinary(p):
    # Reject links/junctions instead of traversing into another save/profile.
    if p.is_symlink() or p.is_junction():raise ValueError('Reparse source refused: '+str(p))
def role(name):
    n=name.upper()
    if n=='SYS4REG.INI':return 'configuration'
    if re.fullmatch(r'SAVE\d+\.DAT',n):return 'numbered-container'
    if re.fullmatch(r'SAVE\d+\.STH',n):return 'thumbnail-opaque'
    if n in ('SAVE.DAT','SAVE.BAK'):return 'shared-container'
    if n in ('RT.DAT','RT.BAK'):return 'read-text-container'
    return 'unclassified-opaque'

start=time.monotonic()
try:
    ordinary(source);ordinary(source/'SAVE')
    files=[source/'SYS4REG.INI']
    for base,dirs,names in os.walk(source/'SAVE',followlinks=False):
        for name in dirs:ordinary(Path(base)/name)
        for name in names:files.append(Path(base)/name)
    assert (source/'SAVE').is_dir() and files[0].is_file()
    out.mkdir(parents=True,exist_ok=False)
    rows=[]
    for p in sorted(files):
        ordinary(p)
        with p.open('rb') as f:
            before=os.fstat(f.fileno());data=f.read();after=os.fstat(f.fileno())
        assert (before.st_size,before.st_mtime_ns)==(after.st_size,after.st_mtime_ns)
        relative=p.relative_to(source);target=out/relative;target.parent.mkdir(parents=True,exist_ok=True)
        with target.open('xb') as f:f.write(data)
        assert digest(target.read_bytes())==digest(data)
        rows.append(dict(path=relative.as_posix(),role=role(p.name),bytes=len(data),sha256=digest(data),magicHex=data[:4].hex(),sourceSize=before.st_size,sourceMtimeNs=before.st_mtime_ns))
    # Re-read/hashes detect changes across the whole snapshot interval.
    assert all(digest((source/x['path']).read_bytes())==x['sha256'] for x in rows)
    manifest=dict(status='PASS_READ_ONLY_SNAPSHOT',source=str(source),destination=out.relative_to(r).as_posix(),rows=rows,seconds=time.monotonic()-start,scope='2026-10-25 explicit user authorization. SYS4REG.INI and SAVE subtree only; no backup sibling, source writes, game/tool execution, payload/thumbnail display or runtime adoption.')
    with (artifact/'input-snapshot.json').open('x',encoding='utf-8') as f:json.dump(manifest,f,indent=2)
    print(json.dumps(dict(status=manifest['status'],files=len(rows),bytes=sum(x['bytes'] for x in rows),roles={k:sum(x['role']==k for x in rows) for k in sorted({x['role'] for x in rows})})))
except BaseException:
    with (artifact/'snapshot-failure.txt').open('x',encoding='utf-8') as f:f.write(traceback.format_exc())
    raise
