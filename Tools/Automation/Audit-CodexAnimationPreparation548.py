"""Read-only numeric provenance for next C020 movie-preparation gate."""
from pathlib import Path
import hashlib,json,struct,uuid
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/('CodexAnimationPreparation548Source-'+uuid.uuid4().hex);out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p))
base=r/'Doc/Readable_BIN_Files';manifest=base/'_bin_conversion_manifest.json';m=json.loads(manifest.read_text(encoding='utf-8'))
item=next(x for x in m['files'] if x['source']=='ENG_Patched/BTL.BIN')
binary=base/item['source'];text=base/item['output'];assert sha(binary)==item['source_sha256'] and sha(text)==item['output_sha256']
source=r/'Ported Game/Original Game/BTL.BIN';assert sha(source)==sha(binary)=='8687a3d9f18fa8f114e8b01fa010286f0c99cb012f22e3146d845c9c4e1d4404'
data=source.read_bytes()
# Expected numeric words independently checked against matching converted reference, never its names/strings.
expected={0x3038:[0xa0,9,0xfee,0,0xffffffff,0,0xc24],0x3054:[0x56,9,0xfeb,3,0x321d,0,1],
 0x3070:[0xa0,9,0xfeb,0,0xffffffff,0,0xc1c],0x308c:[0x55,9,0xfc3,0,2],0x30a0:[0x8c,0,0xc21],
 0x30ac:[0x55,9,0xfc3,0,1],0x30c0:[0x8c,0,0xc29],0x30cc:[0x55,9,0xfc3,0,2]}
for offset,words in expected.items():assert list(struct.unpack_from('<'+'I'*len(words),data,offset))==words,hex(offset)
result=dict(status='SOURCE_ONLY_PREDICATE_BOUNDARY_NO_IMPLEMENTATION',scope='C020 smaller handoff item: avoid unnecessary compact battle movie preparation without guessing a global preference-only predicate.',
 sources=[pin(p) for p in [source,binary,text,manifest,r/'Ported Game/Assets/Scripts/Sys4CanonicalMovieStack.cs',r/'Tools/Probes/CombatBoundaryProbe/CompactBattlePreference.cs']],
 numeric=[dict(offset=offset,words=words) for offset,words in expected.items()],
 verified=['Current stack prepares at first BTL instruction and also speculates from FIELD current-unit globals; it does not inspect the authored selected local mode.',
 'BTL byte3038 can branch to30CC before3054 reads preference321D bit0. 30CC writes localFC3=2; the preference-controlled path writes1or2. A global preference-only shortcut is not justified for every authored path.',
 'Prior source reads two unit-indexed60CAE entries and equality-to1 before that branch; purpose/domain of these entries not inferred here.',
 'Later BTL uses localFC3 repeatedly. Deferring only the mode-dependent movie preparation to a proved post-selection point may avoid unnecessary sources, but must preserve capture/BGM/loading hooks and on-route readiness/order.'],
 unknowns=['Actual selected-mode interpretation and complete dominated movie-load branches, including special unit paths; full lifecycle/retirement of earlier speculative pools.',
 'Where to split entry capture/BGM hook from movie preparation without exposing partial frames or adding live preparation stalls.',
 'No new VM/native/test/performance/Unity execution or source change; eight-source cost in current off route remains from handed-off evidence.'],
 next='After548 completes, use a focused numeric actual-BTL mode-selection fixture (preference bits and both guarded paths) before any queue skip. Preserve missing preference knownness; do not call unknown state animation-on or drop queued live owners.')
with (out/'result.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2);f.write('\n')
print(out.relative_to(r))
