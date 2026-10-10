"""Read-only native shared DSP initializer audit. Never loads or runs age.exe."""
from pathlib import Path
import argparse, hashlib, json, re, struct

import capstone
from capstone.x86 import X86_OP_IMM, X86_OP_MEM

ROOT = Path.cwd().resolve()
ART = ROOT / "Tools/Artifacts/CombatC3Animated"
SHA = "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
SPANS = [(0x547630,0x547929),(0x547930,0x547989),(0x547990,0x5479cf),(0x547c10,0x547c3b)]
FILES = {0x547630:"NativeCodec378Numeric/function-00547630.txt",
         0x547c10:"NativeCodecInit429/function-00547c10.txt"}

def digest(data): return hashlib.sha256(data).hexdigest().upper()
def pin(p): return {"path":p.relative_to(ROOT).as_posix(),"sha256":digest(p.read_bytes())}

p=argparse.ArgumentParser()
p.add_argument("--output",required=True,help="fresh JSON output under Tools/Artifacts")
a=p.parse_args(); out=(ROOT/a.output).resolve()
assert out.is_relative_to((ROOT/"Tools/Artifacts").resolve()) and not out.exists()
exe=ROOT/"Original Translated Game/age.exe"; image=exe.read_bytes(); assert digest(image)==SHA
pe=struct.unpack_from("<I",image,60)[0]
assert image[pe:pe+4]==b"PE\0\0" and struct.unpack_from("<H",image,pe+4)[0]==0x14c
assert struct.unpack_from("<H",image,pe+24)[0]==0x10b
base=struct.unpack_from("<I",image,pe+24+28)[0]; assert base==0x400000
st=pe+24+struct.unpack_from("<H",image,pe+20)[0]; sections=[]
for i in range(struct.unpack_from("<H",image,pe+6)[0]):
    vs,va,raw_size,raw,_=struct.unpack_from("<IIIII",image,st+i*40+8); flags=struct.unpack_from("<I",image,st+i*40+36)[0]
    sections.append((base+va,min(vs,raw_size),raw,flags))
def locate(addr,n):
    x=[(r+addr-s,f) for s,l,r,f in sections if s<=addr and addr+n<=s+l]
    assert len(x)==1 and x[0][0]+n<=len(image),hex(addr); return x[0]

# Pin Ghidra exports to source identity manifests before using any annotation.
evidence=[pin(exe)]; exports={}
for dirname in ("NativeCodec378Numeric","NativeCodecInit429"):
    ident=ART/dirname/"identity.json"; obj=json.loads(ident.read_text(encoding="utf-8-sig"))
    assert obj["status"]=="PASS_STATIC_EXPORT" and obj["originalSha256"]==SHA
    for ref in obj["files"]:
        f=ART/dirname/Path(ref["path"]).name
        assert f.is_file() and digest(f.read_bytes())==ref["sha256"].upper(),ref["path"]
        exports[f.name.lower()]=f
    evidence.append(pin(ident))

decoder=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32); decoder.detail=True
instructions=[]; calls=[]; branches=[]; memory=[]; globals_=[]; spans=[]; histogram={}; all_addresses=set()
for start,end in SPANS:
    assert start in (0x547630,0x547930,0x547990,0x547c10)
    listing_path=exports[Path(FILES.get(start,FILES[0x547630])).name.lower()]
    listing=listing_path.read_text(encoding="utf-8-sig"); evidence.append(pin(listing_path))
    # For split body ranges, use same full listing and select address range.
    if start==0x547630:
        assert "target=00547630" in listing.lower()
        body=re.search(r"body=(.*)\n",listing).group(1).lower()
        assert all(f"[{s:08x}, {e:08x}]" in body for s,e in SPANS[:3])
    elif start==0x547c10: assert f"target={start:08x}" in listing.lower()
    rows={}
    text=listing.split("DISASSEMBLY\n",1)[1].split("DECOMPILATION",1)[0]
    for line in text.splitlines():
        m=re.fullmatch(r"([0-9a-fA-F]{8})\s+(\S+)\s*(.*)",line)
        if m: rows[int(m[1],16)]=(m[2].upper(),m[3].strip())
        else: assert not line.strip(),line
    raw,flags=locate(start,end-start+1); assert flags&0x20000000
    code=image[raw:raw+end-start+1]; dec=list(decoder.disasm(code,start)); assert dec
    assert dec[0].address==start and dec[-1].address+dec[-1].size==end+1
    assert all(x.address+x.size==y.address for x,y in zip(dec,dec[1:]))
    expected={addr for addr in rows if start<=addr<=end}; actual={x.address for x in dec}
    assert expected==actual,(hex(start),sorted(expected-actual),sorted(actual-expected))
    spans.append({"start":start,"end":end,"rawOffset":raw,"length":len(code),"sha256":digest(code),"instructionCount":len(dec)})
    expected_counts={0x547630:256,0x547930:28,0x547990:25,0x547c10:19}
    assert len(dec)==expected_counts[start],(hex(start),len(dec))
    for ins in dec:
        gh,args=rows[ins.address]; op=ins.mnemonic.upper(); gh=gh.replace(".REP","")
        assert op=={"JZ":"JE","JNZ":"JNE"}.get(gh,gh),(hex(ins.address),op,gh)
        histogram[op]=histogram.get(op,0)+1; all_addresses.add(ins.address)
        rec={"address":ins.address,"size":ins.size,"mnemonic":op,"ghidraMnemonic":gh,"operands":args}
        instructions.append(rec)
        if op=="CALL":
            operand=ins.operands[0]
            if operand.type==X86_OP_IMM:
                target=operand.imm; assert args.lower()==f"0x{target:08x}"
                calls.append({"instruction":ins.address,"kind":"direct","target":target,"displacementOffset":ins.imm_offset,"displacementSize":ins.imm_size})
            else: calls.append({"instruction":ins.address,"kind":"indirect","operands":args})
        if op.startswith("J"):
            assert ins.operands and ins.operands[0].type==X86_OP_IMM
            target=ins.operands[0].imm; assert args.lower()==f"0x{target:08x}"
            branches.append({"instruction":ins.address,"mnemonic":op,"target":target,"inFunction":any(s<=target<=e for s,e in SPANS)})
        for operand in ins.operands:
            if operand.type!=X86_OP_MEM: continue
            m=operand.mem; base_reg=ins.reg_name(m.base) if m.base else None; idx=ins.reg_name(m.index) if m.index else None
            item={"instruction":ins.address,"mnemonic":op,"width":operand.size,"base":base_reg,"index":idx,"scale":m.scale,"displacement":m.disp,"capstoneAccess":operand.access}
            if base_reg is None and idx is None:
                item["absoluteAddress"]=m.disp; globals_.append({**item,"patchMetadata":{"displacementOffset":ins.disp_offset,"displacementSize":ins.disp_size}})
            elif base_reg is None and m.disp in (0x5bfdd0,0x5bfdd8):
                item["absoluteIndexedTableAddress"]=m.disp
                globals_.append({**item,"patchMetadata":{"displacementOffset":ins.disp_offset,"displacementSize":ins.disp_size},"meaning":"floor/residue callback registry indexed by parsed backend type"})
            memory.append(item)
assert all(b['target'] in all_addresses for b in branches)
assert len(instructions)==328
assert len(calls)==28 and sum(c["kind"]=="direct" for c in calls)==26 and sum(c["kind"]=="indirect" for c in calls)==2
assert len(branches)==18
expected_direct={0x549430,0x5494c0,0x5495a0,0x54a910,0x54f800,0x54f880,0x54fb10,0x5542c0,0x556a50,0x55c713,0x55ca45,0x547630}
assert {c["target"] for c in calls if c["kind"]=="direct"}==expected_direct
expected_call_counts={0x549430:1,0x5494c0:1,0x5495a0:1,0x54a910:1,0x54f800:2,0x54f880:2,0x54fb10:2,0x5542c0:1,0x556a50:1,0x55c713:2,0x55ca45:11,0x547630:1}
assert {t:sum(c.get("target")==t for c in calls) for t in expected_direct}==expected_call_counts
assert {g.get("absoluteIndexedTableAddress") for g in globals_ if "absoluteIndexedTableAddress" in g}=={0x5bfdd0,0x5bfdd8}

# Public source lineage and independent public-layout facts. These checks compare
# public C layout semantics only; native offsets are separately reported as raw offsets.
pub=ART/"NativeCodec381Sources"; identp=pub/"identity.json"; pi=json.loads(identp.read_text(encoding="utf-8-sig"))
assert pi["status"]=="PASS_PUBLIC_SOURCE_EXTRACTION"
refs={x["path"]:x for x in pi["files"]}; public=[pub/"vorbis/lib/block.c",pub/"vorbis/lib/backends.h",pub/"vorbis/lib/codec_internal.h",pub/"vorbis/include/vorbis/codec.h",pub/"vorbis/COPYING"]
for f in public:
    rel=f.relative_to(ROOT).as_posix(); assert rel in refs and digest(f.read_bytes())==refs[rel]["sha256"].upper(),rel; evidence.append(pin(f))
evidence.append(pin(identp))
block=(pub/"vorbis/lib/block.c").read_text(encoding="utf-8-sig")
for fragment in ("memset(v,0,sizeof(*v))","b=v->backend_state=_ogg_calloc(1,sizeof(*b))","v->vi=vi","b->modebits=ilog2(ci->modes)","mdct_init(b->transform[0][0],ci->blocksizes[0])","_vorbis_window(0,ci->blocksizes[0]/2)","if(encp)","drft_init(&b->fft_look[0],ci->blocksizes[0])","vorbis_book_init_decode(ci->fullbooks+i,ci->book_param[i])","vorbis_staticbook_destroy(ci->book_param[i])","ci->book_param[i]=NULL","v->pcm=_ogg_malloc(vi->channels*sizeof(*v->pcm))","v->pcmret=_ogg_malloc(vi->channels*sizeof(*v->pcmret))","v->pcm[i]=_ogg_calloc(v->pcm_storage,sizeof(*v->pcm[i]))","v->centerW=ci->blocksizes[1]/2","_floor_P[ci->floor_type[i]]->","_residue_P[ci->residue_type[i]]->"):
    assert fragment in block,fragment
assert re.search(r"int vorbis_synthesis_init\(vorbis_dsp_state \*v,vorbis_info \*vi\)\s*\{\s*_vds_shared_init\(v,vi,0\);",block)
assert re.search(r"int vorbis_analysis_init\(vorbis_dsp_state \*v,vorbis_info \*vi\)\s*\{\s*backend_lookup_state \*b=NULL;\s*_vds_shared_init\(v,vi,1\);",block)
shared=block.split("static int _vds_shared_init",1)[1].split("int vorbis_analysis_init",1)[0]
assert "_mapping_P" not in shared
codec=(pub/"vorbis/include/vorbis/codec.h").read_text(encoding="utf-8-sig")
internal=(pub/"vorbis/lib/codec_internal.h").read_text(encoding="utf-8-sig")
backends=(pub/"vorbis/lib/backends.h").read_text(encoding="utf-8-sig")
def decl(src,begin,end): return re.sub(r"\s*\*\s*", "*", re.sub(r"\s+", " ", src.split(begin,1)[1].split(end,1)[0]))
dsp=decl(codec,"typedef struct vorbis_dsp_state{","} vorbis_dsp_state;")
setup=decl(internal,"typedef struct codec_setup_info {","} codec_setup_info;")
backend=decl(internal,"typedef struct backend_lookup_state {","} backend_lookup_state;")
assert all(x in dsp for x in ("int analysisp","vorbis_info*vi","float**pcm","float**pcmret","int pcm_storage","int pcm_current","long centerW","void*backend_state"))
assert all(x in setup for x in ("long blocksizes[2]","int modes","int floors","int residues","int books","int floor_type[64]","static_codebook*book_param[256]","codebook*fullbooks"))
assert all(x in backend for x in ("float*window[2]","vorbis_look_transform**transform[2]","drft_lookup fft_look[2]","int modebits","vorbis_look_floor**flr","vorbis_look_residue**residue"))
assert re.search(r"\}\s*vorbis_info_floor1;",backends) and "typedef struct vorbis_info_residue0" in backends

result={"status":"PASS_STATIC_NATIVE_SHARED_INIT_AUDIT","originalSha256":SHA,"spans":spans,"instructionCount":len(instructions),"mnemonicCounts":histogram,"instructions":instructions,"calls":calls,"directCallTargetCounts":{hex(t):sum(c.get("target")==t for c in calls) for t in sorted(expected_direct)},"branches":branches,"globals":globals_,"memoryAccesses":memory,"evidence":evidence,
"abi":{"architecture":"x86-32; stack arguments plus EBX context (not plain cdecl)","entry":"00547630 receives info pointer at [EBP+8], encp at [EBP+0xc], and DSP/output context in incoming EBX; ESI=[info+0x1c] is codec_setup_info-like state","wrapper":"00547c10 receives destination/DSP context at [EBP+8] and info at [EBP+0xc]; pushes encp=0 then info and calls 00547630; writes five 0xffffffff fields at destination+0x18,+0x38,+0x3c,+0x40,+0x44; returns 0 regardless shared-root EAX","registerNotes":"EBX is incoming DSP/output context (callee uses it as shared state), ESI=info+0x1c, EDI=allocated backend state, EAX/ECX/EDX are temporaries."},
"decodeOnlyContract":{"supported":"encp==0; creates backend state, two transform tables and MDCT lookup objects, windows, optional full decodebooks from static books then destroys/nulls static books, PCM pointer arrays and per-channel zeroed buffers, floor/residue lookups; initializes DSP indices/window flags","pcmret":"Pointer array allocated with malloc(channels*4), never initialized by this function before return; preserve unknown contents or trap if consumer requires defined return-pointer state. Do not zero/normalize as native-equivalent.","forbidden":"encp!=0 enters FFT, codebook encode initializer, psychoacoustic state/setup and analysisp=1 path; not implemented by decode-only port","mapping":"No mapping lookup callback appears in this initializer; floor/residue callbacks are explicit. Do not invent mapping setup here.","unknown":"Any unclassified encp, unresolved indirect target, unclassified direct callee, allocation failure behavior, or unsupported floor/residue backend must trap explicitly; never silently no-op.","lifetime":"Native C code shown does not establish complete ownership/free ordering. Backend state, transforms, windows, per-channel PCM and floor/residue lookups allocated here; fullbooks may be shared through codec_setup and parsed static books are consumed on decode init. Caller DSP reset / teardown needed before lifetime claims."},
"publicLayoutFacts":{"abiBasis":"Independent ILP32 header layout (int/long/pointer each 4 bytes); these offsets describe pinned public source declarations, not native age.exe structures.","vorbis_info":{"version":{"offset":0,"meaning":"codec version"},"channels":{"offset":4,"meaning":"audio channel count"},"rate":{"offset":8,"meaning":"sample rate"},"bitrate_upper":{"offset":12,"meaning":"bitrate hint"},"bitrate_nominal":{"offset":16,"meaning":"bitrate hint"},"bitrate_lower":{"offset":20,"meaning":"bitrate hint"},"bitrate_window":{"offset":24,"meaning":"bitrate hint"},"codec_setup":{"offset":28,"meaning":"private codec setup pointer"}},"vorbis_dsp_state_prefix":{"analysisp":{"offset":0,"meaning":"analysis/encode mode flag"},"vi":{"offset":4,"meaning":"associated public vorbis_info pointer"},"pcm":{"offset":8,"meaning":"per-channel PCM buffer pointer array"},"pcmret":{"offset":12,"meaning":"returned PCM pointer array"},"pcm_storage":{"offset":16,"meaning":"per-channel PCM capacity"},"pcm_current":{"offset":20,"meaning":"current PCM write position"},"pcm_returned":{"offset":24,"meaning":"current returned PCM position"},"backend_state":{"meaning":"private backend lookup pointer; later offset is ABI alignment-sensitive due to 64-bit members"}},"codec_setup_info":{"meaning":"private parsed setup: block sizes, mode/map/floor/residue/book counts and parameter tables; encode-only psy fields separate"},"backend_lookup_state":{"meaning":"private transforms/windows, FFT, modebits, floor/residue lookup arrays, plus encode-side state"}},
"limitations":["Static bytes and pinned public source only; no original process/native execution or runtime acceptance.","Public offsets here cover ILP32 fields with straightforward 4-byte layout. No native/public offset equivalence asserted.","Callback targets are indirect through registries at 0x5bfdd0 and 0x5bfdd8; callback target resolution and helper semantics need separate frozen evidence."]}
out.parent.mkdir(parents=True,exist_ok=True); out.write_text(json.dumps(result,indent=2)+"\n",encoding="utf-8")
print(f"PASS_STATIC_NATIVE_SHARED_INIT_AUDIT:{len(instructions)} instructions; {len(calls)} calls; no execution")
