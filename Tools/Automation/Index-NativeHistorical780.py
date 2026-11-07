"""Reuse historical pinned numeric engine exports, without promoting their scope.

Only PASS_STATIC_EXPORT identity manifests with the exact native image qualify.
No code execution; decompiler text is not parsed or exported. Manifest paths are
data and must stay inside their owning directory in the workspace.
"""
from pathlib import Path
import json,hashlib,re,runpy,collections
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save780'
IMAGE_SHA='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def index():
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
    manifests=[];listings=[];rejected=[];examined=0
    for p in sorted((ROOT/'Tools/Artifacts/CombatC3Animated').rglob('identity.json')):
        examined+=1
        if p.stat().st_size>1024*1024:continue
        try:d=json.loads(p.read_text(encoding='utf-8-sig'))
        except (ValueError,UnicodeError):continue
        if not isinstance(d,dict) or d.get('status')!='PASS_STATIC_EXPORT' or not isinstance(d.get('originalSha256'),str) or d['originalSha256'].lower()!=IMAGE_SHA:continue
        pins=[]
        for f in d.get('files',[]):
            if not isinstance(f,dict) or not isinstance(f.get('path'),str):continue
            q=Path(f['path'])
            if not re.fullmatch('function-[0-9a-f]{8}\\.txt',q.name):continue
            # No unrelated or cross-manifest owner files, aliases or traversal.
            if not q.is_absolute() or q.parent!=p.parent or q.resolve()!=q or not q.is_relative_to(ROOT) or not q.is_file() or q.is_symlink():
                rejected.append(dict(manifest=p.relative_to(ROOT).as_posix(),file=q.name,reason='path confinement'));continue
            if q.stat().st_size>1024*1024 or sha(q)!=str(f.get('sha256','')).lower():
                rejected.append(dict(manifest=p.relative_to(ROOT).as_posix(),file=q.name,reason='size or hash'));continue
            text=q.read_text(encoding='utf-8-sig').split('\nDECOMPILATION',1)[0];rows=parse(text)
            entry=q.stem.removeprefix('function-')
            if not rows or rows[0][0]!=entry or any(not 0x400000<=int(a,16)<0x574000 for a,_,_ in rows):
                rejected.append(dict(manifest=p.relative_to(ROOT).as_posix(),file=q.name,reason='numeric entry/image range'));continue
            pins.append(dict(address=entry,path=q.relative_to(ROOT).as_posix(),sha256=sha(q),instructions=len(rows),manifest=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),scope='Historicalstaticexport;notcurrenttrustedexecution/semanticclosure. Numericprefixonly,decompilertextnotindexed.'))
        if pins:
            manifests.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)));listings.extend(pins)
    return dict(status='PINNED_HISTORICAL_NUMERIC_INDEX780',nativeImageSha256=IMAGE_SHA,examinedIdentityManifests=examined,qualifiedManifests=len(manifests),qualifiedListings=len(listings),uniqueEntries=len({x['address'] for x in listings}),manifests=manifests,listings=listings,rejected=rejected,scope='Onlyonehistoricalartifactfamilyandspecificmanifestprofileaudited;otherroots/schemasremainunknown. Notallhistoricalresearch,wholecallgraphorsemanticacceptance. No processes/nativecode/content/APIexecution.')
if __name__=='__main__':
    result=index()
    with (OUT/'historical-native-index-B.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2);f.write('\n')
    print(json.dumps({k:result[k] for k in ('status','examinedIdentityManifests','qualifiedManifests','qualifiedListings','uniqueEntries')}))
