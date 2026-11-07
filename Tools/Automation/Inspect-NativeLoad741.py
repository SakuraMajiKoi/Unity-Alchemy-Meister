"""Read-only, fixed PE import/vtable/GUID evidence; never execute the image."""
from pathlib import Path
import hashlib,json,struct,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save741'
IMAGE=ROOT/'Original Translated Game/age.exe'
PIN='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4'
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
class Pe:
    def __init__(self,data):
        self.data=data
        if self.bytes(0,2)!=b'MZ':raise ValueError('DOS signature')
        at=self.u32(0x3c)
        if self.bytes(at,4)!=b'PE\0\0' or self.u16(at+4)!=0x14c:raise ValueError('x86 PE signature')
        count=self.u16(at+6);size=self.u16(at+20);opt=at+24
        if not 1<=count<=96 or size<112 or self.u16(opt)!=0x10b:raise ValueError('PE32 layout')
        self.bytes(opt,size);self.base=self.u32(opt+28)
        self.import_rva=self.u32(opt+104);self.import_size=self.u32(opt+108)
        self.sections=[]
        for n in range(count):
            s=opt+size+n*40;self.bytes(s,40)
            self.sections.append((self.u32(s+12),self.u32(s+16),self.u32(s+20)))
    def bytes(self,at,n):
        if at<0 or n<0 or at+n>len(self.data):raise ValueError('PE bounds')
        return self.data[at:at+n]
    def u16(self,at):return struct.unpack('<H',self.bytes(at,2))[0]
    def u32(self,at):return struct.unpack('<I',self.bytes(at,4))[0]
    def offset(self,rva,n=1):
        matches=[raw+rva-va for va,size,raw in self.sections if va<=rva and rva+n<=va+size]
        if len(matches)!=1:raise ValueError('Ambiguous/unmapped PE section')
        self.bytes(matches[0],n);return matches[0]
    def va_bytes(self,va,n):return self.bytes(self.offset(va-self.base,n),n)
    def string(self,rva):
        at=self.offset(rva)
        end=self.data.find(b'\0',at,min(at+128,len(self.data)))
        if end<0:raise ValueError('Bounded import name')
        self.offset(rva,end-at+1)
        return self.bytes(at,end-at).decode('ascii')
    def imports(self):
        rows=[]
        for n in range(min(256,self.import_size//20)):
            at=self.offset(self.import_rva+n*20,20)
            values=struct.unpack('<5I',self.bytes(at,20))
            if not any(values):return rows
            original,_,_,name,iat=values;dll=self.string(name)
            # PE may omit the separate lookup table. Accept its on-disk IAT
            # only when each entry itself resolves to a bounded name/ordinal;
            # a bound/resolved function VA fails RVA validation below.
            lookup=original or iat
            for i in range(4096):
                value=self.u32(self.offset(lookup+i*4,4))
                if value==0:break
                symbol='#'+str(value&0xffff) if value&0x80000000 else self.string(value+2)
                rows.append(dict(iat=f'{self.base+iat+i*4:08x}',dll=dll,symbol=symbol))
            else:raise ValueError('Unterminated thunk table')
        raise ValueError('Unterminated import descriptors')
def main():
    if sys.argv[1:]==['--resume-corrected-parser']:
        assert OUT.is_dir() and (OUT/'checklist-before.json').is_file()
        assert json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text())['document_version']==34
    else:
        assert not sys.argv[1:]
        OUT.mkdir(exist_ok=False)
        before=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert before['document_version']==33
        create(OUT/'checklist-before.json',before)
        current=json.loads(json.dumps(before));current.update(document_version=34,session='20261026-741',session_status='Fixed native image-import/virtual receiver/teardown closure in progress;79 inherited outstanding;no acceptance gate changed.')
        (ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(current,indent=2)+'\n',encoding='utf-8')
    data=IMAGE.read_bytes();assert len(data)<=16*1024*1024 and hashlib.sha256(data).hexdigest()==PIN
    pe=Pe(data);assert pe.base==0x400000
    imports={x['iat']:x for x in pe.imports()}
    requested=('00574210','00574320','00574208','0057422c','00574234','005740b8')
    assert all(key in imports for key in requested)
    vtable=pe.va_bytes(0x574850,4);guid=pe.va_bytes(0x59df80,16)
    create(OUT/'native-fixed-pe-B.json',dict(status='PASS_FIXED_METADATA_ONLY',imageSha256=PIN,
        imports=[imports[key] for key in requested],
        imageHelperVtable=dict(address='00574850',firstTarget=f'{struct.unpack("<I",vtable)[0]:08x}',bytesSha256=hashlib.sha256(vtable).hexdigest()),
        surfaceInterfaceGuid=dict(address='0059df80',bytesHex=guid.hex(),bytesSha256=hashlib.sha256(guid).hexdigest()),
        scope='Only fixed import names,one vtable code target and one16byteGUID;no original process/game content/resource pixels/voices. Metadata identity does not prove imported/virtual implementation or complete native preservation.'))
    assert hashlib.sha256(IMAGE.read_bytes()).hexdigest()==PIN
    print(json.dumps(dict(status='PASS_FIXED_METADATA_ONLY',imports=[imports[k] for k in requested],imageHelperDestructor=f'{struct.unpack("<I",vtable)[0]:08x}',surfaceGuid=guid.hex())))
if __name__=='__main__':main()
