#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
// Explicitly captured native mode0 profile/effects0-3. Script font/aspect producers remain required.
internal sealed class Sys4PreparedNativePlainText : ISys4PreparedNativeTextCommands
{
    private readonly Sys4Vm vm;
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly Sys4PreparedNativeSurfaceWriter writer;
    private readonly Sys4PreparedNativeFont font;
    private readonly string face;
    private readonly int size, weight, format, fullSpaceAdvance, blankExtentMode, effect;
    private readonly int styleEpoch, faceEpoch, weightEpoch, decorationEpoch, aspectEpoch;
    private readonly byte[] scratch = new byte[32];
    private readonly Dictionary<string, byte[]> strings = new Dictionary<string, byte[]>(StringComparer.Ordinal);
    private readonly Dictionary<long,Sys4PreparedNativeTextEllipse> ellipses = new Dictionary<long,Sys4PreparedNativeTextEllipse>();
    private bool drawing;
    internal int Native35598 { get; private set; }

    internal Sys4PreparedNativePlainText(Sys4Vm vm, Sys4NativeSurfaceGeometryRegistry sources,
        Sys4PreparedNativeSurfaceWriter writer, Sys4PreparedNativeFont font, int native313D0,
        int native548, int native35584, short native313E8, int blankExtentMode, int native35598)
    {
        if (!sources.SourceSetupAllowed || !writer.IsOwnedBy(sources)) throw new ArgumentException("Plain text requires same inactive source/writer owner.");
        if (native313D0 != 0 || vm.TextState.NativeField313D0 != 0 || (uint)vm.TextState.NativeField55C>3)
            throw new NotSupportedException("Native text aspect/decoration producer remains required.");
        this.vm=vm;this.sources=sources;this.writer=writer;this.font=font;this.blankExtentMode=blankExtentMode;effect=vm.TextState.NativeField55C;
        var profile=font.CopySelectedLogFont();size=unchecked(-BitConverter.ToInt32(profile,0));weight=BitConverter.ToInt32(profile,16);
        var length=Array.IndexOf(profile,(byte)0,28,32)-28;face=Sys4TextEncoding.ShiftJis.GetString(profile,28,length);
        styleEpoch=vm.TextState.StyleChangeCount;faceEpoch=vm.TextState.FontFaceSetCount;weightEpoch=vm.TextState.FontWeightSetCount;decorationEpoch=vm.TextState.NativeField55CSetCount;aspectEpoch=vm.TextState.NativeField313D0SetCount;
        format=Sys4PreparedNativeFont.SelectFormat(native548,native35584);fullSpaceAdvance=native313E8;Native35598=native35598;
        if (!ProfileCurrent()) throw new ArgumentException("Captured selected font must match current native text state.");
    }
    public bool IsOwnedBy(Sys4Vm owner, Sys4NativeSurfaceGeometryRegistry table) => ReferenceEquals(owner,vm)&&ReferenceEquals(table,sources);
    private bool ProfileCurrent() => vm.TextState.NativeField313D0==0&&vm.TextState.NativeField313D0SetCount==aspectEpoch&&vm.TextState.StyleChangeCount==styleEpoch&&vm.TextState.FontFaceSetCount==faceEpoch&&vm.TextState.FontWeightSetCount==weightEpoch&&vm.TextState.NativeField55CSetCount==decorationEpoch&&vm.TextState.FontSize==size&&vm.TextState.FontWeight==weight&&
        string.Equals(vm.TextState.FontFace,face,StringComparison.Ordinal)&&vm.TextState.NativeField55C==effect;

    internal void PrepareString(string text)
    {
        if (!sources.SourceSetupAllowed || drawing || !ProfileCurrent()) throw new InvalidOperationException("Native text preparation requires inactive selected profile.");
        if (strings.ContainsKey(text)) return;
        var bytes=Sys4TextEncoding.ShiftJis.GetBytes(text);var length=Array.IndexOf(bytes,(byte)0);if(length<0)length=bytes.Length;
        Preflight(bytes,length);strings.Add(text,bytes);
    }
    private static long EllipseKey(int x,int y)=>((long)(uint)x<<32)|(uint)y;
    internal void PrepareEllipseProfile(Sys4PreparedNativeTextEllipse prepared)
    {
        if(prepared==null||effect!=3||drawing||!sources.SourceSetupAllowed||!ProfileCurrent())
            throw new InvalidOperationException("Native ellipse preparation requires inactive current font/effect owner.");
        ellipses[EllipseKey(prepared.RadiusX,prepared.RadiusY)]=prepared;
    }
    public bool FormatNumeric(int value,int width,uint flags,ref int x,byte[] output,out int length)
    {
        length=0;if(!ProfileCurrent()||drawing)return false;
        //407260 config==1 uses current mode0 ANSI blank extents. Other values use raw height.
        var extent=size;
        if(blankExtentMode==1)extent=(flags&0x10000)!=0?unchecked(font.GetGlyph(0x20,0).TextExtent.Width*2):font.GetGlyph(0x8140,0).TextExtent.Width;
        length=Sys4NativeNumericText.Format(value,width,flags,extent,ref x,output,scratch);return true;
    }
    public bool DrawText(int slot,int x,int y,string text)
    {
        if(!sources.TryReadTextSource(slot,out var geometry))return false;
        if(geometry==null||text.Length==0||text[0]=='\0')return true;
        if(!strings.TryGetValue(text,out var bytes))return false;
        var length=Array.IndexOf(bytes,(byte)0);if(length<0)length=bytes.Length;
        return Draw(slot,geometry,x,y,bytes,length);
    }
    public bool DrawAnsi(int slot,int x,int y,byte[] bytes,int length)
    {
        if(bytes==null||(uint)length>(uint)bytes.Length)return false;
        if(!sources.TryReadTextSource(slot,out var geometry))return false;
        if(geometry==null||length==0||bytes[0]==0)return true;
        return Draw(slot,geometry,x,y,bytes,length);
    }
    private uint Character(byte[] bytes,int length,ref int at)
    {
        var first=bytes[at++];
        if(first>=0x20&&first<0x7f||first>=0xa0&&first<=0xdf)return first;
        if(first<0x80)return first; //Native controls/DEL preserve character for configured extent.
        if(at>=length)throw new NotSupportedException("Incomplete native double-byte text requires error policy recovery.");
        return ((uint)first<<8)|bytes[at++];
    }
    private static bool IsBlank(uint character)=>character<=0x20||character==0x7f||character==0x8140;
    private int BlankAdvance(uint character)
    {
        if(blankExtentMode!=1)return character<0x100?fullSpaceAdvance/2:fullSpaceAdvance;
        if(character<0x20||character==0x7f)throw new NotSupportedException("Native configured control-character extents require deterministic captured GDI policy.");
        return font.GetGlyph(character,0).TextExtent.Width;
    }
    private void Preflight(byte[] bytes,int length)
    {
        for(var at=0;at<length&&bytes[at]!=0;)
        {var character=Character(bytes,length,ref at);if(IsBlank(character)){if(blankExtentMode==1)BlankAdvance(character);}else font.GetGlyph(character,format);}
    }
    private bool Draw(int slot,Sys4NativeSurfaceGeometry geometry,int x,int y,byte[] bytes,int length)
    {
        if(drawing||!sources.SourceSetupAllowed||!ProfileCurrent())return false;
        writer.RequireTextBinding(slot,geometry);Preflight(bytes,length);
        Sys4PreparedNativeTextEllipse? ellipse=null;
        if(effect==3&&!ellipses.TryGetValue(EllipseKey(vm.TextState.LayoutFirst,vm.TextState.LayoutSecond),out ellipse))
            throw new NotSupportedException("Native selected ellipse radii remain unprepared.");
        drawing=true;
        try
        {
            Native35598=0; //44F8A0 after normal source/nonempty string, before metrics/helper.
            if(geometry.Width==0||geometry.Height==0)return true;
            if(!sources.BeginTextureWriteForCommand(slot,out _))return false;
            try
            {
                var baseline=unchecked(y+font.Ascent);var bounds=geometry.Bounds;
                for(var at=0;at<length&&bytes[at]!=0;)
                {
                    var character=Character(bytes,length,ref at);
                    if(IsBlank(character))
                    {x=unchecked(x+BlankAdvance(character));continue;}
                    var glyph=font.GetGlyph(character,format);
                    if(glyph.HasBitmap)
                    {
                        //460A44: effect1 secondary displaced draw precedes primary for each glyph; advance once.
                        if(effect==1)writer.DrawGlyph(slot,geometry,new Sys4NativeGlyphPacket(format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,unchecked(x+vm.TextState.LayoutFirst),unchecked(baseline+vm.TextState.LayoutSecond),bounds),glyph.Bitmap,vm.TextState.SecondaryColorBgr);
                        if(effect==3)
                            for(var n=0;n<ellipse!.Count;n++)
                            {
                                var point=ellipse.Get(n);
                                writer.DrawGlyph(slot,geometry,new Sys4NativeGlyphPacket(format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,unchecked(x+point.X),unchecked(baseline+point.Y),bounds),glyph.Bitmap,vm.TextState.SecondaryColorBgr);
                            }
                        writer.DrawGlyph(slot,geometry,new Sys4NativeGlyphPacket(format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,x,baseline,bounds),glyph.Bitmap,vm.TextState.PrimaryColorBgr);
                        //460B5E: effect2 repeats primary with the separately cached signed-SAR bitmap.
                        if(effect==2)writer.DrawGlyph(slot,geometry,new Sys4NativeGlyphPacket(format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,x,baseline,bounds),glyph.ArithmeticShiftBitmap,vm.TextState.PrimaryColorBgr);
                    }
                    x=unchecked(x+glyph.AdvanceX);
                }
            }
            finally
            {if(!sources.EndTextureWriteForCommand(slot))throw new InvalidOperationException("Native text texture unlock failed.");}
            return true;
        }
        finally{drawing=false;}
    }
}
}
