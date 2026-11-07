"""Independent standard-library numeric witness from immutable S4SD bytes; never decode strings or touch runtime owners."""
from pathlib import Path
import struct,json,hashlib,zlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save829'
corpus=json.loads((ROOT/'Tools/Artifacts/Save783/HeadlessB/corpus783/restore-corpus783.json').read_text())
case=next(c for c in corpus['cases'] if c['Fixture'].startswith('Original Save Games') and c['DatSha256']=='55affcea192aeca03e23ad504357c89c39226cbc2192c15d2aaf06c207c97f4e')
p=ROOT/case['Fixture'];data=p.read_bytes();identity=hashlib.sha256(data).hexdigest();assert identity==case['DatSha256']
def u(blob,at):return struct.unpack_from('<I',blob,at)[0]
def i(blob,at):return struct.unpack_from('<i',blob,at)[0]
table=[]
for n in range(256):
    value=n<<24
    for _ in range(8):value=((value<<1)^ (0x04c11db7 if value&0x80000000 else 0))&0xffffffff
    table.append(value)
def checks(blob,msb,lsb):
    acc=0xffffffff
    for byte in blob:acc=((acc<<8)&0xffffffff)^table[(acc>>24)^byte]
    assert (acc^0xffffffff)==msb and zlib.crc32(blob)==lsb,'Pinned native dual CRC mismatch'
assert data[:4]==b'S4SD' and (u(data,0x11c),u(data,0x120))==(3,20)
words=u(data,0x124);assert not words&1 and words*4+0x138<=len(data)
encoded=data[0x138:0x138+words*4];checks(encoded,u(data,0x128),u(data,0x12c))
assert len(encoded)//2<=64*1024*1024
transport=bytearray();xor=u(data,0x130);state=u(data,0x134)
for at in range(0,len(encoded),8):
    divisor=state&0xffff;hi,lo=struct.unpack_from('<II',encoded,at)
    assert divisor and hi%divisor==0 and lo%divisor==0
    word=(((hi//divisor)*65536+lo//divisor)&0xffffffff)^xor
    transport.extend(struct.pack('<I',word));xor=(xor+0x0b0b0b0b)&0xffffffff;state=(state+0xb02)&0xffffffff
raw_length,expanded_length,packed_length=struct.unpack_from('<III',transport)
assert 8<=expanded_length<=64*1024*1024 and not expanded_length%4 and packed_length<=len(transport)-12
packed=memoryview(transport)[12:12+packed_length]
if packed_length==raw_length:
    assert packed_length==expanded_length;expanded=bytes(packed)
else:
    ring=bytearray(4096);written=bytearray([1])*0xfee+bytearray(18);cursor=0xfee;pos=0;flags=0;expanded=bytearray()
    while pos<len(packed) and len(expanded)<expanded_length:
        flags>>=1
        if not flags&0x100:flags=int(packed[pos])|0xff00;pos+=1
        if flags&1:
            assert pos<len(packed);values=[int(packed[pos])];pos+=1
            value=values[0];expanded.append(value);ring[cursor]=value;written[cursor]=1;cursor=(cursor+1)&4095
        else:
            assert pos+2<=len(packed)
            first,second=packed[pos],packed[pos+1];pos+=2;source=first|((second&0xf0)<<4);length=(second&15)+3
            assert len(expanded)+length<=expanded_length
            for k in range(length):
                index=(source+k)&4095;assert written[index],'Unknown native initial dictionary byte'
                value=ring[index];expanded.append(value);ring[cursor]=value;written[cursor]=1;cursor=(cursor+1)&4095
    assert pos==len(packed) and len(expanded)==expanded_length
checks(memoryview(expanded)[8:],u(expanded,0),u(expanded,4))
payload=memoryview(expanded)[8:];cutoff=u(payload,0);count_at=0x5718+cutoff*0x414;count=u(payload,count_at);bank=count_at+24
assert 0x3697<count and bank+count*4<=len(payload)
expected=dict(mode=i(payload,bank),elapsedDays=i(payload,bank+0x3697*4))
frames=[]
for n in range(cutoff+1):
    base=0x5304+n*0x414;frames.append(dict(parent=i(payload,base),script=u(payload,base+4),depth=u(payload,base+8),block=i(payload,base+0x40c),code=i(payload,base+0x410)))
assert [f['script'] for f in frames]==[0,17734] and expected['mode']==3
assert hashlib.sha256(p.read_bytes()).hexdigest()==identity
result=dict(status='VERIFIED_INDEPENDENT_NUMERIC_SAVE_WITNESS',source=case['Fixture'],datSha256=identity,payloadSha256=hashlib.sha256(payload).hexdigest(),
    expected=expected,frames=frames,bankCount=count,bankByteOffset=bank,
    provenance='S4SD3.20 dualCRC/pairdivision/LZSS and0x5718+cutoff*0x414 bank layout from pinned710/711 native transport/slot contracts; elapsed0x3697/mode0 from WorkshopMode674 effectiveTOWN contract.',
    method='Independent Python stdlib decoder and direct little-endian saved-bank read;no runtime VM/parser/normalizer invoked. Only two selected numeric values/frame IDs emitted;opaque text/media never decoded or displayed;no source bytes written.',
    limits='Same established format contract,not an original-process oracle/native error/lifecycle proof. Compare separately to actual resumed action;no whole-corpus/native/2s/33ms acceptance.')
with (OUT/'independent-expected-save-A.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2);f.write('\n')
print(json.dumps(dict(status=result['status'],source=case['Fixture'],expected=expected,frames=frames)))
