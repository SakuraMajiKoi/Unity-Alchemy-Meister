"""Generate only statically written numeric scan/VK entries; unknown slots stay unavailable."""
from pathlib import Path
import re,hashlib,json,uuid
root=Path(__file__).resolve().parents[2]
source=root/'Tools/Artifacts/CombatC3Animated/NativeInputMessageEdges141/function-00465540.txt'
text=source.read_text(encoding='utf-8').split('DISASSEMBLY',1)[1].split('DECOMPILATION',1)[0]
registers={};pairs={}
for line in text.splitlines():
    register=re.fullmatch(r'[0-9a-f]{8}  MOV (EAX|EDX),0x([0-9a-f]+)',line)
    if register:registers[register[1]]=int(register[2],16)
    write=re.fullmatch(r'[0-9a-f]{8}  MOV dword ptr \[ECX \+ 0x([0-9a-f]+)\],(0x[0-9a-f]+|EAX|EDX)',line)
    if write:
        offset=int(write[1],16);assert 0x1420<=offset<0x1820 and offset%4==0
        pairs[(offset-0x1420)//4]=registers[write[2]] if write[2] in registers else int(write[2],16)
assert all(0<=scan<256 and 0<=vk<256 for scan,vk in pairs.items())
for scan,vk in [(0x2c,0x5a),(0x1c,0x0d),(0x39,0x20),(0x2e,0x43),(0x1d,0x11),(0x2d,0x58),(0xc9,0x21),(0xd1,0x22)]:assert pairs[scan]==vk
code='''#nullable enable
using System;
namespace Kamidori.Scripting
{
internal interface ISys4NativeDeviceBindingHost
{
    bool BindingsAvailable {get;}
    bool TryBindScanCode(int action,int scan,out string? error);
    bool TryBindMouse(int action,int index,out string? error);
}
internal sealed partial class Sys4NativeDeviceInput
{
    public bool BindingsAvailable=>true;
    internal static bool TryNativeScanCode(int scan,out int virtualKey)
    {
        //465540 writes only these entries. Unwritten table slots stay unknown.
        virtualKey=scan switch {
__MAP__
            _=>-1
        };return virtualKey>=0;
    }
    public bool TryBindScanCode(int action,int scan,out string? error)
    {
        error=null;if((uint)action>=32){error="Native keyboard action outside0..31";return false;}
        if(!TryNativeScanCode(scan,out var key))return false;
        BindVirtualKey(key,action);return true;
    }
    public bool TryBindMouse(int action,int index,out string? error)
    {
        error=null;if((uint)action>=32)return true; //41F740 ignores invalid unsigned actions.
        if((uint)index>=32)return false; //Native unchecked outside-bank policy unrecovered.
        BindMouse(index,action);return true;
    }
}
public sealed partial class Sys4Vm
{
    private bool TryNativeDeviceBinding(Sys4Instruction instruction,out string? error)
    {
        error=null;if(instruction.ArgumentCount!=2){error="Native device binding expects two arguments";return false;}
        EntryControlState.SetProgress(5);
        var index=Read(instruction.Argument(1),out error);if(error!=null)return false;
        var action=Read(instruction.Argument(0),out error);if(error!=null)return false;
        var owner=(ISys4NativeDeviceBindingHost)_nativeInputHost!;
        return instruction.Opcode==0x10c?owner.TryBindScanCode(action,index,out error):owner.TryBindMouse(action,index,out error);
    }
}
}
'''.replace('__MAP__','\n'.join(f'            0x{scan:02x}=>0x{vk:02x},' for scan,vk in sorted(pairs.items())))
target=root/'Ported Game/Assets/Scripts/Sys4NativeInputBindings.cs';assert not target.exists();target.write_text(code,encoding='utf-8')
target.with_suffix('.cs.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='ascii')
report=root/'Tools/Artifacts/CombatC3Animated/NativeScanCode347.json';assert not report.exists()
report.write_text(json.dumps(dict(status='PASS_STATIC_NUMERIC_SCAN_MAP',entries=len(pairs),sourceSha256=hashlib.sha256(source.read_bytes()).hexdigest().upper(),pairs=pairs,scope='Only native465540 writes; no unknown table values inferred, no original execution'),indent=2)+'\n',encoding='utf-8')
print('Generated',len(pairs),'statically written native scan-code entries; unwritten slots unavailable.')
