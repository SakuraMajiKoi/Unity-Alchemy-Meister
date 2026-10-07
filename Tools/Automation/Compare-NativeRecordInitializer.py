"""Independent integer raw-word initializer oracle, all185 input words overwritten."""
import json,pathlib,random,struct,sys
def prepare(directory):
 directory.mkdir(parents=True,exist_ok=True);rng=random.Random(235)
 (directory/'input.bin').write_bytes(struct.pack('<I',1024)+b''.join(struct.pack('<185I',*[rng.getrandbits(32) for _ in range(185)]) for _ in range(1024)))
def compare(directory):
 native=(directory/'repeat-0.bin').read_bytes();assert native==(directory/'repeat-1.bin').read_bytes()
 assert len(native)==4+744*1024 and struct.unpack_from('<I',native)[0]==1024
 #Explicit byte-address set derived from478A40 writes, independent of incoming data.
 one={base+diagonal for base in (0x6c,0xac,0xec,0x12c,0x16c,0x1ac,0x250,0x290) for diagonal in (0,20,40,60)}
 gold=[0xffffffff if address in (0x60,0x64,0x240) else 0x3f800000 if address in one else 0 for address in range(0,740,4)]+[1]
 row=struct.pack('<186I',*gold);assert native[4:]==row*1024
 (directory/'oracle-initializer.bin').write_bytes(struct.pack('<I',1024)+row*1024)
 (directory/'oracle-report.json').write_text(json.dumps(dict(status='PASS',cases=1024,wordChecks=190464,identicalRepeats=2,scope='Owned native-shaped raw185 initializer/Dirty1, independent integer oracle; not live registry/draw/factory/native-video/FPS acceptance'),indent=2)+'\n',encoding='utf-8')
if __name__=='__main__':{'prepare':prepare,'compare':compare}[sys.argv[1]](pathlib.Path(sys.argv[2]))
