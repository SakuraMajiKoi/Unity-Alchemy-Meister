using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
using System.Security.Cryptography;

internal static class NativeDeviceInputTests
{
    internal static void Run(IReadOnlyVfs vfs,string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Native device input: "+name);}
        foreach(var release in new[]{false,true})
        foreach(var swapped in new[]{false,true})
        foreach(var action in Enumerable.Range(0,32))
        {
            var levels=0;var edges=0;
            var input=new Sys4NativeDeviceInput(release,false,()=>{levels++;return 1u;},()=>{edges++;return 2u;});
            Check(input.MouseBinding(0)==0&&input.MouseBinding(1)==1&&input.MouseBinding(2)==30,
                "native mouse initialization");
            Check(input.BindMouse(1,action),"all unsigned valid bindings");
            input.CaptureKeyboard(1u<<9,1u<<8);input.CaptureMouseLevels(true,false,swapped);
            input.QueueMouseMessage(0,!release);
            var held=input.ReadHeldActionMask();
            Check(held==((1u<<9)|(1u<<(swapped?(action+4)&31:4))|1u)&&
                input.QueuedKeyboardEdges==1u<<8&&input.QueuedMouseEdges==1,
                "held polling uses physical swap and preserves queued edges");
            input.CaptureKeyboard(0,0);input.CaptureMouseLevels(false,false,swapped);
            Check(input.ReadHeldActionMask()==1&&input.QueuedKeyboardEdges==1u<<8&&input.QueuedMouseEdges==1,
                "release during wait updates levels without losing edges");
            Check(input.ReadEdgeActionMask()==((1u<<8)|(1u<<4)|2u)&&input.QueuedKeyboardEdges==0&&
                input.QueuedMouseEdges==0&&edges==1&&levels==2,"edge poll consumes once without double swap");
            Check(input.ReadEdgeActionMask()==2&&edges==2,"no duplicate keyboard or mouse edge");
            input.KeyboardMouseEnabled=false;input.CaptureKeyboard(16,32);input.CaptureMouseLevels(true,true,swapped);
            input.QueueMouseMessage(1,!release);
            Check(input.ReadHeldActionMask()==1&&input.ReadEdgeActionMask()==(32u|(1u<<((action+4)&31))|2u),
                "disabled levels do not suppress queued edge traversal or controller");
            Check(!input.BindMouse(1,-1)&&!input.BindMouse(1,32)&&input.MouseBinding(1)==action,
                "invalid action silently preserves native mouse binding");
        }
        foreach(var release in new[]{false,true})
        {
            var input=new Sys4NativeDeviceInput(release,false);
            input.SuppressNextMouseEvent=true;input.QueueMouseMessage(0,release);
            Check(input.SuppressNextMouseEvent&&input.QueuedMouseEdges==0,"wrong phase does not consume suppress marker");
            input.QueueMouseMessage(0,!release);
            Check(!input.SuppressNextMouseEvent&&input.QueuedMouseEdges==0,"suppress exactly one selected mouse event");
            input.QueueMouseMessage(0,!release);input.QueueMouseMessage(0,!release);
            Check(input.ReadEdgeActionMask()==16&&input.ReadEdgeActionMask()==0,"same pending button events OR, not count");
            input.QueueMouseMessage(2,!release);input.CaptureKeyboard(0,128);
            Check(input.ReadMouseEdgeActionMask()==0&&input.QueuedKeyboardEdges==128&&input.QueuedMouseEdges==4,
                "mouse-only traversal retains keyboard and bits outside native count");
            input.SkipActive=true;
            Check(input.ReadEdgeActionMask()==192&&input.ReadEdgeActionMask()==64,
                "skip is a level injected on each consuming poll");
        }
        var bytes=vfs.ReadAllBytes("SYSTEM4.BIN");
        var config=vfs.ReadAllBytes("SYS4INI.BIN");
        var clickOnUp=Sys4IndexReader.ReadStartupInteger(config,"ClickOnUp");
        Check(clickOnUp==1,"effective S4IC startup trailer overrides native ClickOnUp default0");
        Check(Sys4IndexReader.ReadStartupInteger(config,"missing-test-key")==null,
            "absent startup key leaves default selection to caller");
        static byte[] Settings(params (string Key,string Value)[] pairs)
        {
            using var strings=new MemoryStream();
            foreach(var pair in pairs)
            {
                strings.Write(System.Text.Encoding.ASCII.GetBytes(pair.Key));strings.WriteByte(0);
                strings.Write(System.Text.Encoding.ASCII.GetBytes(pair.Value));strings.WriteByte(0);
            }
            using var blob=new MemoryStream();using var writer=new BinaryWriter(blob);
            writer.Write(1);writer.Write(new byte[256]);writer.Write(0);writer.Write(0);
            writer.Write((int)strings.Length);writer.Write(pairs.Length);writer.Write(strings.ToArray());
            return blob.ToArray();
        }
        var validSettings=Settings(("CLICKONUP","-1"),("unrequested","not-an-integer"));
        Check(Sys4IndexReader.ReadStartupIntegerBlob(validSettings,"clickonup")==-1,
            "signed case-insensitive selected setting, unrequested values skipped");
        var malformedSettings=new List<byte[]>{Settings(("ClickOnUp","1"),("CLICKONUP","0")),
            Settings(("ClickOnUp","2147483648")),Settings(("ClickOnUp","x")),
            validSettings.Concat(new byte[]{0}).ToArray()};
        foreach(var length in Enumerable.Range(0,validSettings.Length))
            malformedSettings.Add(validSettings[..length]);
        foreach(var malformed in malformedSettings)
        {
            var rejected=false;
            try{Sys4IndexReader.ReadStartupIntegerBlob(malformed,"ClickOnUp");}
            catch(InvalidDataException){rejected=true;}
            Check(rejected,"truncated, duplicate, surplus or nonnumeric selected settings reject");
        }
        var authored=new Sys4NativeDeviceInput(clickOnUp.GetValueOrDefault()!=0,false);
        AuthoredStartupInput.InitializeDevices(authored,bytes);
        var expected=new Dictionary<int,int>{{0x26,0},{0x27,1},{0x28,2},{0x25,3},
            {0x0D,4},{0x5A,4},{0x20,5},{0x08,6},{0x43,6},{0x11,6},
            {0x58,7},{0x21,8},{0x22,9}};
        foreach(var key in Enumerable.Range(0,256))
        {
            var action=expected.TryGetValue(key,out var value)?value:-1;
            Check(authored.VirtualKeyBinding(key)==action,"complete authored VK bank including unbound keys");
            authored.CaptureVirtualKeyLevels(candidate=>candidate==key);
            authored.QueueKeyDown(key,false);
            Check(authored.ReadHeldActionMask()==(action<0?0:1u<<action)&&
                authored.ReadEdgeActionMask()==(action<0?0:1u<<action),"physical key levels and first keydown");
            authored.QueueKeyDown(key,true);
            Check(authored.ReadEdgeActionMask()==0,"autorepeat never adds queued action");
        }
        authored.CaptureVirtualKeyLevels(_=>false);
        authored.CaptureMouseLevels(false,true,false);authored.QueueMouseMessage(1,true);
        Check(authored.ReadHeldActionMask()==128&&authored.ReadEdgeActionMask()==0,
            "authored right button held cancel but press has no queued release edge");
        authored.CaptureMouseLevels(false,false,false);authored.QueueMouseMessage(1,false);
        Check(authored.ReadHeldActionMask()==0&&authored.ReadEdgeActionMask()==128,
            "authored right release queues cancel after held clears");
        foreach(var offset in Enumerable.Range(0,8).SelectMany(index=>
            Enumerable.Range(0,5).Select(word=>0x6DC+index*20+word*4)).Concat(
                Enumerable.Range(0,5).Select(word=>0x7F4+word*4)))
        {
            var corrupt=(byte[])bytes.Clone();corrupt[offset]^=0x80;
            var fresh=new Sys4NativeDeviceInput(true,false);var rejected=false;
            try{AuthoredStartupInput.InitializeDevices(fresh,corrupt);}catch(InvalidDataException){rejected=true;}
            Check(rejected&&fresh.MouseBinding(1)==1&&fresh.VirtualKeyBinding(0x5A)==-1&&
                fresh.VirtualKeyBinding(0x08)==6,"every changed structural word rejects before partial binding publication");
        }
        File.WriteAllText(Path.Combine(output,"native-device-input-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,unityCaptureIntegrated=false,
            nativeEvidence="NativeInputQueues141/NativeInputCapture141/NativeInputWindowMessages141",
            systemSha256=Convert.ToHexString(SHA256.HashData(bytes)),
            sys4IniSha256=Convert.ToHexString(SHA256.HashData(config)),clickOnUp,
            scope="native default and authored VK bank, repeat suppression, held/queued masks, two native mouse buttons, supplied separate joystick poll owners",
            remaining="Unity capture, complete native controller platform ownership and session activation"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
