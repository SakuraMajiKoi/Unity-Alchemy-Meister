#nullable enable
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool TryNativeDigitInstruction(Sys4NativeRecordRegistry records,Sys4Instruction instruction,out string? error)
    {
        error=null;var configure=instruction.Opcode==0x2da;var count=configure?8:7;
        if(instruction.ArgumentCount!=count){error=$"Native digit command expects {count} arguments";return false;}
        EntryControlState.SetProgress(1+2*count);
        var profile=Read(instruction.Argument(configure?0:1),out error);if(error!=null)return false;
        if((uint)profile>=Sys4NativeDigitConfigurations.ProfileCount)
        {error="Native digit profile index unavailable";return false;}
        if(configure)
        {
            for(var field=0;field<Sys4NativeDigitConfigurations.WordsPerProfile;field++)
            {
                var value=Read(instruction.Argument(field+1),out error);if(error!=null)return false;
                nativeDigitConfigurations.Write(profile,field,value);
            }
            return true;
        }
        if(!nativeDigitConfigurations.Available(profile)){error="Native digit profile unavailable/incomplete";return false;}
        var id=Read(instruction.Argument(0),out error);if(error!=null)return false;
        var remaining=Read(instruction.Argument(2),out error);if(error!=null)return false;
        var digitCount=Read(instruction.Argument(5),out error);if(error!=null)return false;
        var last=unchecked(digitCount-1);
        var flags=Read(instruction.Argument(6),out error);if(error!=null)return false;
        var eraseCount=Read(instruction.Argument(5),out error);if(error!=null)return false;
        records.EraseRangeForCommand(id,eraseCount);
        var source=nativeDigitConfigurations.Word(profile,0);var left=nativeDigitConfigurations.Word(profile,1);
        var top=nativeDigitConfigurations.Word(profile,2);var width=nativeDigitConfigurations.Word(profile,3);
        var bottom=unchecked(top+nativeDigitConfigurations.Word(profile,4));
        var sourceAdvance=unchecked(width+nativeDigitConfigurations.Word(profile,5));
        var advance=unchecked(width+nativeDigitConfigurations.Word(profile,6));
        var actualDigits=1;for(var v=remaining/10;v!=0;v/=10)actualDigits++;
        var center=(flags&2)!=0;var right=!center&&(flags&4)!=0;
        var fill=!center&&!right&&(flags&1)!=0;var rightPosition=actualDigits;
        for(var position=last;position>=0;position--)
        {
            rightPosition--;
            if(fill||position==last||remaining!=0)
            {
                var rectangleLeft=unchecked(left+remaining%10*sourceAdvance);
                var x=Read(instruction.Argument(3),out error);if(error!=null)return false;
                var y=Read(instruction.Argument(4),out error);if(error!=null)return false;
                var shift=center?unchecked(position*advance-unchecked((last-actualDigits+1)*advance)/2):
                    right?unchecked(rightPosition*advance):unchecked(position*advance);
                records.EnsureForCommand(id).SetDraw(source,rectangleLeft,top,unchecked(rectangleLeft+width),bottom,
                    (float)unchecked(x+shift),(float)y,0f);id=unchecked(id+1);
            }
            remaining/=10;
            //Native invisible tail performs integer arithmetic only; no reads/writes.
            if(!fill&&remaining==0)break;
        }
        return true;
    }
}
}
