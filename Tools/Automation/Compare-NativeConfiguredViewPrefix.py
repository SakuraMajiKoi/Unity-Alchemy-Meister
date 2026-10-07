"""Reached numeric view commands; independently reconstructed static raw record."""
import importlib.util,json,pathlib,struct,sys
from fractions import Fraction
spec=importlib.util.spec_from_file_location('rounding',pathlib.Path(__file__).with_name('Compare-NativeMatrixBlend.py'))
r=importlib.util.module_from_spec(spec);spec.loader.exec_module(r)
def prepare(directory,source):
    directory.mkdir(parents=True,exist_ok=True);trace=json.loads(source.read_text())
    rows=[item for item in trace['observed'] if item['boundary']=='before'];commands=[]
    assert rows[-3]['opcode']==0x229 and [row['opcode'] for row in rows[-2:]]==[0x22c,0x22a]
    for row in rows:
        assert row['opcode'] in [0x229,0x22a,0x22c,0x22d,0x22f]
        values=[arg['numeric'] for arg in row['arguments']];assert all(isinstance(v,int) for v in values)
        commands.append((row['opcode'],*(values+[0]*(5-len(values)))))
    (directory/'input.bin').write_bytes(struct.pack('<I',len(commands))+b''.join(struct.pack('<I5i',*row) for row in commands))
    (directory/'managed-record.bin').write_bytes(struct.pack('<I2i185I',187,trace['staticNativeRecord']['first'],trace['staticNativeRecord']['count'],*trace['staticNativeRecord']['words']))
def identity(record,at):
    for n in range(16):record[at//4+n]=r.bits(1.) if n%5==0 else 0
def reset():
    record=[0]*185
    for at in [0x60,0x64,0x240]:record[at//4]=0xffffffff
    for at in [0x6c,0xac,0xec,0x12c,0x16c,0x1ac,0x250,0x290]:identity(record,at)
    return record
def numeric(value,percent=False):
    converted=r.rational(r.single_rational(Fraction(value)))
    return r.single_rational(converted/100 if percent else converted)
def matrix(record,at,values,scale):
    identity(record,at)
    for n,value in enumerate(values):record[at//4+(5*n if scale else 12+n)]=numeric(value,scale)
    record[0x68//4]=1
def compare(directory):
    first=(directory/'repeat-0.bin').read_bytes()
    assert first==(directory/'repeat-1.bin').read_bytes(),'Owned prefix repeats differ'
    data=(directory/'input.bin').read_bytes();commands=struct.unpack_from('<I',data)[0];assert len(data)==4+24*commands
    record=reset();start=count=0
    for n in range(commands):
        opcode,*args=struct.unpack_from('<I5i',data,4+24*n)
        if opcode==0x229:
            record=reset();start,count=args[:2]
            record[6:9]=[numeric(v) for v in args[2:]]
        elif opcode in [0x22a,0x22c]:matrix(record,0x6c if opcode==0x22a else 0x16c,args[:3],opcode==0x22a)
        else:
            scale=opcode==0x22d;record[0]|=2;record[0x34//4]=0
            record[(0x3c if scale else 0x44)//4]=args[0]&0xffffffff;record[(0x50 if scale else 0x58)//4]=args[1]&0xffffffff
            matrix(record,0xac if scale else 0x1ac,args[2:],scale)
    assert record[0]&2==0,'No static prefix witness'
    expected=struct.pack('<I2i185I',187,start,count,*record)
    assert first==expected,'Independent raw prefix record differs'
    assert first==(directory/'managed-record.bin').read_bytes(),'Actual VM-derived static raw prefix differs'
    (directory/'oracle-report.json').write_text(json.dumps({'status':'PASS','commands':commands,'wordChecks':187,'identicalRepeats':2,'scope':'Last reached reset plus immediate setters proves static raw record; no pre-reset timing/B5D0/window/manager reconstruction'},indent=2))
if __name__=='__main__':
    if sys.argv[1]=='prepare':prepare(pathlib.Path(sys.argv[2]),pathlib.Path(sys.argv[3]))
    else:compare(pathlib.Path(sys.argv[2]))
