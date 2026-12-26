#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private const int NativeRecordPercentageDivisor=100; //4206A0/421350 FDIV double100
    private readonly Sys4NativeDigitConfigurations nativeDigitConfigurations=new Sys4NativeDigitConfigurations();
    // Partial canonical ownership only; unrecovered commands cannot fall through
    // to legacy scene fields while a raw native registry is attached.
    private static bool IsNativeRawRecordCommand(uint op)=>op is 0x75 or 0x76 or 0x77 or 0x78 or 0x197 or 0x2bd or 0x2db or 0x2dc or 0x2dd or 0x2de or 0x1a4 or 0x1a5 or 0x1f6 or 0x1f7 or 0x1f8 or 0x1f9 or 0x1fa or 0x1fb or 0x1fc or
        0x1fd or 0x1fe or 0x1ff or 0x202 or 0x203 or 0x204 or 0x205 or 0x207 or 0x208 or 0x209 or 0x20b or 0x214 or 0x215 or 0x216 or
        0x217 or 0x218 or 0x219 or 0x21a or 0x21d or 0x21e or 0x21f or
        0x220 or 0x227 or 0x230 or 0x231 or 0x232 or 0x233 or 0x234 or 0x235 or 0x239 or 0x23b or 0x23d or 0x242 or 0x249 or 0x2da;

    private float ReadRawRecordNumber(Sys4Argument argument,bool percentage,out string? error)
    {
        //419C30 integer pointers FILD exact dereferenced signed integer.
        var number=argument.Type is 6 or 12?Read(argument,out error):ReadNumeric(argument,out error);if(error!=null)return 0;
        var stored=(float)number;
        var bits=unchecked((uint)BitConverter.SingleToInt32Bits(stored))&0x7fffffffu;
        if(bits>=0x7f800000u||(bits!=0&&bits<0x800000u)||
            percentage&&bits!=0&&Math.Abs(number)/NativeRecordPercentageDivisor<BitConverter.Int32BitsToSingle(0x00800000))
        {error="Native raw record exceptional numeric domain requires separate recovery";return 0;}
        if(!percentage)return stored;
        //419C30 FILD retains signed integer until FDIV100, then FSTP float.
        return argument.Type is 0 or 3 or 6 or 9 or 12
            ?Sys4NativeWindowPivot.DivideInteger24((int)number,NativeRecordPercentageDivisor)
            :Sys4NativeQueueProgress.Divide24(stored,NativeRecordPercentageDivisor);
    }
    private bool TryNativeRawRecordInstruction(Sys4NativeRecordRegistry records,Sys4Script script,Sys4Instruction instruction,out string? error)
    {
        error=null;var op=instruction.Opcode;
        if(op==0x1a5)return TryNativeFontSelectionInstruction(records,script,instruction,out error);
        if(op is 0x75 or 0x76 or 0x77 or 0x78 or 0x2bd or 0x2db)return TryNativeFontInstruction(records,instruction,out error);
        if(op==0x197)return TryNativeSecondaryFontInstruction(records,instruction,out error);
        if(op is 0x2dc or 0x2dd or 0x2de)return TryNativeFontCatalogInstruction(records,script,instruction,out error);
        if(op is 0x204 or 0x205)return TryNativeTextInstruction(records,script,instruction,out error);
        if(op is 0x23b or 0x2da)return TryNativeDigitInstruction(records,instruction,out error);
        if(op is 0x1f8 or 0x1f9 or 0x1fa or 0x207 or 0x208 or 0x209 or 0x20b or 0x216 or 0x23d or 0x249)return TryNativeSurfaceGeometryInstruction(records.Surfaces,instruction,out error);
        var count=op switch {0x1f6=>0,0x1a4 or 0x1f7 or 0x214 or 0x215 or 0x21d or 0x242=>2,
            0x1fb=>8,0x1fd or 0x1ff or 0x217 or 0x218 or 0x219 or 0x21a or 0x203 or 0x231 or 0x232=>4,
            0x21e or 0x220 or 0x227 or 0x239=>6,0x202 or 0x1fe or 0x233 or 0x234 or 0x235=>5,0x21f=>7,0x230=>1,_=>-1};
        if(count<0)return false; //honest unsupported raw ownership gate
        if(op is 0x1fe or 0x21f&&!records.RotationCommandsPrepared)return false;
        if(instruction.ArgumentCount!=count)
        {error=$"Native raw record 0x{op:X} expects {count} arguments, got {instruction.ArgumentCount}";return false;}
        EntryControlState.SetProgress(1+2*count);
        if(op==0x1f6){records.ResetForCommand();return true;}
        if(op==0x230)
        {var id=Read(instruction.Argument(0),out error);if(error!=null)return false;records.EnsureForCommand(id).ClearAmbient();return true;}
        if(op==0x227)
        {
            //0042B230: operand2 is the only one read;1=missing (3..6 untouched),else 3..6 and then 0.
            var id=Read(instruction.Argument(1),out error);if(error!=null)return false;
            if(!records.TryReadRotation(id,out var rx,out var ry,out var rz,out var angle))return TryWrite(instruction.Argument(0),1,ref error);
            return TryWriteRawRecordNumber(instruction.Argument(2),rx,ref error)&&TryWriteRawRecordNumber(instruction.Argument(3),ry,ref error)&&
                TryWriteRawRecordNumber(instruction.Argument(4),rz,ref error)&&TryWriteRawRecordNumber(instruction.Argument(5),angle,ref error)&&
                TryWrite(instruction.Argument(0),0,ref error);
        }
        if(op is 0x218 or 0x21a)
        {
            var id=Read(instruction.Argument(0),out error);if(error!=null)return false;
            records.ReadVector(id,op==0x21a,out var x,out var y,out var z);
            return TryWriteRawRecordNumber(instruction.Argument(1),x,ref error)&&
                TryWriteRawRecordNumber(instruction.Argument(2),y,ref error)&&TryWriteRawRecordNumber(instruction.Argument(3),z,ref error);
        }
        if(op is 0x202 or 0x203 or 0x232)return TryRawRecordColor(records,instruction,out error);
        if(op is 0x231 or 0x239)
        {
            var flags=0;var atlasDuration=0;
            if(op==0x239){flags=Read(instruction.Argument(5),out error);if(error!=null)return false;}
            var columns=Read(instruction.Argument(op==0x239?4:3),out error);if(error!=null)return false;
            var frames=Read(instruction.Argument(op==0x239?3:2),out error);if(error!=null)return false;
            if(op==0x239){atlasDuration=Read(instruction.Argument(2),out error);if(error!=null)return false;}
            var atlasDelay=Read(instruction.Argument(1),out error);if(error!=null)return false;
            var id=Read(instruction.Argument(0),out error);if(error!=null)return false;
            var atlasRecord=records.EnsureForCommand(id);
            if(op==0x239)atlasRecord.SetTimedAtlas(atlasDelay,atlasDuration,frames,columns,unchecked((uint)flags));
            else atlasRecord.SetAmbientAtlas(atlasDelay,frames,columns);
            return true;
        }
        if(count==2)
        {
            var second=Read(instruction.Argument(1),out error);if(error!=null)return false;
            if(op==0x215)return TryWrite(instruction.Argument(0),records.QueryActiveSource(second),ref error);
            var first=Read(instruction.Argument(0),out error);if(error!=null)return false;
            switch(op)
            {
                case 0x1a4:TextState.SetLayoutPair(first,second);break; //41D5B0: Y2/X1, then both native568/56C writes.
                case 0x1f7:records.EraseRangeForCommand(first,second);break;
                case 0x214:records.SwapForCommand(first,second);break;
                case 0x21d:records.CopyForCommand(first,second);break;
                case 0x242:records.EnsureForCommand(first).SetControlWord(second);break;
            }
            return true;
        }
        if(op==0x1fb)
        {
            var height=Read(instruction.Argument(5),out error);if(error!=null)return false;
            var top=Read(instruction.Argument(3),out error);if(error!=null)return false;
            var bottom=unchecked(top+height);
            var width=Read(instruction.Argument(4),out error);if(error!=null)return false;
            var left=Read(instruction.Argument(2),out error);if(error!=null)return false;
            var right=unchecked(left+width);
            top=Read(instruction.Argument(3),out error);if(error!=null)return false;
            left=Read(instruction.Argument(2),out error);if(error!=null)return false;
            var x=Read(instruction.Argument(6),out error);if(error!=null)return false;
            var y=Read(instruction.Argument(7),out error);if(error!=null)return false;
            var source=Read(instruction.Argument(1),out error);if(error!=null)return false;
            var id=Read(instruction.Argument(0),out error);if(error!=null)return false;
            records.EnsureForCommand(id).SetDraw(source,left,top,right,bottom,(float)x,(float)y,0f);return true;
        }
        var timed=count==6||op==0x21f;var ambient=op is 0x233 or 0x234 or 0x235;
        var rotation=op is 0x1fe or 0x21f;var start=timed?3:ambient?2:1;var percent=op is 0x1fd or 0x21e or 0x233;
        var vx=ReadRawRecordNumber(instruction.Argument(start),percent,out error);if(error!=null)return false;
        var vy=ReadRawRecordNumber(instruction.Argument(start+1),percent,out error);if(error!=null)return false;
        var vz=ReadRawRecordNumber(instruction.Argument(start+2),percent,out error);if(error!=null)return false;
        var degrees=0f;if(rotation){degrees=ReadRawRecordNumber(instruction.Argument(start+3),false,out error);if(error!=null)return false;}
        int duration=0,delay=0;
        if(timed)
        {
            duration=Read(instruction.Argument(2),out error);if(error!=null)return false;
            delay=Read(instruction.Argument(1),out error);if(error!=null)return false;
        }
        if(ambient){duration=Read(instruction.Argument(1),out error);if(error!=null)return false;}
        var recordId=Read(instruction.Argument(0),out error);if(error!=null)return false;
        var record=records.EnsureForCommand(recordId);
        switch(op)
        {
            case 0x217:record.SetAnchor(vx,vy,vz);break;
            case 0x219:record.SetPosition(vx,vy,vz);break;
            case 0x1fd:record.SetScale(vx,vy,vz);break;
            case 0x1ff:record.SetTranslation(vx,vy,vz);break;
            case 0x1fe:record.SetRotation(vx,vy,vz,degrees);break;
            case 0x21e:record.SetTimedScale(delay,duration,vx,vy,vz);break;
            case 0x220:record.SetTimedTranslation(delay,duration,vx,vy,vz);break;
            case 0x21f:record.SetTimedRotation(delay,duration,vx,vy,vz,degrees);break;
            case 0x233:record.SetAmbientScale(duration,vx,vy,vz);break;
            case 0x234:record.SetAmbientRotation(duration,vx,vy,vz);break;
            case 0x235:record.SetAmbientTranslation(duration,vx,vy,vz);break;
        }
        return true;
    }
    private bool TryWriteRawRecordNumber(Sys4Argument destination,uint raw,ref string? error)
    {
        var magnitude=raw&0x7fffffffu;
        if(magnitude>=0x7f800000u||magnitude!=0&&magnitude<0x800000u||destination.Type is 7 or 13)
        {error="Native raw getter exceptional or float-pointer destination requires separate recovery";return false;}
        return TryWriteNumeric(destination,BitConverter.Int32BitsToSingle(unchecked((int)raw)),ref error);
    }
    private bool TryRawRecordColor(Sys4NativeRecordRegistry records,Sys4Instruction instruction,out string? error)
    {
        var timed=instruction.Opcode==0x202;
        var alpha=Read(instruction.Argument(timed?3:2),out error);if(error!=null)return false;
        var rgb=Read(instruction.Argument(timed?4:3),out error);if(error!=null)return false;
        if(alpha<0)
        {var id=Read(instruction.Argument(0),out error);if(error!=null)return false;alpha=(int)(records.QueryColor(id)>>24);}
        else if(alpha>255)alpha=255;
        if(rgb<0)
        {var id=Read(instruction.Argument(0),out error);if(error!=null)return false;rgb=unchecked((int)records.QueryColor(id));}
        var color=((uint)alpha<<24)|(unchecked((uint)rgb)&0xffffffu);
        var duration=0;if(timed){duration=Read(instruction.Argument(2),out error);if(error!=null)return false;}
        var control=Read(instruction.Argument(1),out error);if(error!=null)return false;
        var recordId=Read(instruction.Argument(0),out error);if(error!=null)return false;
        var record=records.EnsureForCommand(recordId);
        if(timed)record.SetTimedColor(control,duration,color);
        else if(instruction.Opcode==0x232)record.SetAmbientColor(control,color);
        else record.SetColor(control,color);
        return true;
    }
}
}
