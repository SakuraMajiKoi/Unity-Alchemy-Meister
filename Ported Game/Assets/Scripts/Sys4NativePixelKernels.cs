#nullable enable
using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Kamidori.Scripting;

namespace Kamidori.Legacy
{
// Pure owned byte arithmetic; no VM, source resolution or lifetime ownership.
internal static class Sys4NativePixelKernels
{
    private static bool? available;
    [ThreadStatic] private static CompositionPins? compositionPins;
    private sealed class ReferenceComparer : IEqualityComparer<object>
    {
        internal static readonly ReferenceComparer Instance=new();
        public new bool Equals(object? first,object? second)=>ReferenceEquals(first,second);
        public int GetHashCode(object value)=>RuntimeHelpers.GetHashCode(value);
    }
    private sealed class CompositionPins : IDisposable
    {
        private readonly CompositionPins? previous=compositionPins;
        private readonly Dictionary<object,(GCHandle Pin,IntPtr Address)> pins=new(ReferenceComparer.Instance);
        private bool disposed;
        internal int Count=>pins.Count;
        internal CompositionPins()=>compositionPins=this;
        internal IntPtr Address(object source)
        {
            if(pins.TryGetValue(source,out var retained))return retained.Address;
            var pin=PinSource(source);
            var address=pin.AddrOfPinnedObject();
            try{pins.Add(source,(pin,address));}
            catch{pin.Free();throw;}
            return address;
        }
        public void Dispose()
        {
            if(disposed)return;disposed=true;compositionPins=previous;
            foreach(var entry in pins.Values)entry.Pin.Free();
            pins.Clear();
        }
    }
    // Addresses only; never cached pixel values. Scope is synchronous and nested
    // compositions restore their parent. No handles survive return/exception.
    internal static IDisposable? PinComposition()=>Available?new CompositionPins():null;
    private static IntPtr Address(object source,ref GCHandle owned)
    {
        if(compositionPins is { } retained)return retained.Address(source);
        owned=PinSource(source);return owned.AddrOfPinnedObject();
    }
    internal static int CallCount { get; private set; }
    internal static bool Available
    {
        get
        {
            if(available.HasValue)return available.Value;
            if(!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)||RuntimeInformation.ProcessArchitecture!=Architecture.X64||!BitConverter.IsLittleEndian)
                return (available=false).Value;
            try{return (available=sys4_pixel_abi()==5&&Marshal.SizeOf<Color32>()==4).Value;}
            catch(DllNotFoundException){return (available=false).Value;}
            catch(EntryPointNotFoundException){return (available=false).Value;}
            catch(BadImageFormatException){return (available=false).Value;}
        }
    }
    [DllImport("sys4_pixel_kernels",CallingConvention=CallingConvention.Cdecl)]
    private static extern int sys4_pixel_abi();
    [DllImport("sys4_pixel_kernels",CallingConvention=CallingConvention.Cdecl)]
    private static extern void sys4_fill_rectangle(IntPtr destination,int width,int height,int left,int top,int right,int bottom,uint color);
    internal static bool TryFillRectangle(Color32[] destination,int width,int height,int left,int top,int right,int bottom,Color32 color)
    {
        if(!Available)return false;
        if(width<=0||height<=0||checked(width*height)!=destination.Length)
            throw new ArgumentException("Native rectangle dimensions/clipping differ from owned buffer.");
        if(left>=right||top>=bottom)return true;
        if(left<0||top<0||right>width||bottom>height)
            throw new ArgumentException("Native rectangle dimensions/clipping differ from owned buffer.");
        var pin=default(GCHandle);
        try
        {
            var packed=(uint)color.r|((uint)color.g<<8)|((uint)color.b<<16)|((uint)color.a<<24);
            sys4_fill_rectangle(Address(destination,ref pin),width,height,left,top,right,bottom,packed);
            CallCount++;return true;
        }
        finally{if(pin.IsAllocated)pin.Free();}
    }
    [DllImport("sys4_pixel_kernels",CallingConvention=CallingConvention.Cdecl)]
    private static extern int sys4_pixel_properties(IntPtr pixels,int count);
    [DllImport("sys4_pixel_kernels",CallingConvention=CallingConvention.Cdecl)]
    private static extern int sys4_verify_divide255();
    internal static int VerifyDivisionForTest()=>Available?sys4_verify_divide255():-1;
    private static int PixelCount(object source)=>source switch
    {
        Color32[] pixels=>pixels.Length,
        Sys4MovieSurfacePixels movie when movie.ByteLength%4==0=>movie.ByteLength/4,
        _=>throw new ArgumentException("Native source must be owned RGBA pixels.")
    };
    private static GCHandle PinSource(object source)=>source is Sys4MovieSurfacePixels movie?
        movie.Pin():GCHandle.Alloc(source,GCHandleType.Pinned);
    internal static bool TryProperties(object pixels,out bool opaque,out bool uniform)
    {
        opaque=uniform=false;if(!Available)return false;
        var count=PixelCount(pixels);var pin=default(GCHandle);
        try
        {
            var flags=sys4_pixel_properties(Address(pixels,ref pin),count);
            opaque=(flags&1)!=0;uniform=(flags&2)!=0;return true;
        }
        finally{if(pin.IsAllocated)pin.Free();}
    }
    [DllImport("sys4_pixel_kernels",CallingConvention=CallingConvention.Cdecl)]
    private static extern void sys4_blit_mapped(IntPtr source,int sw,int sh,IntPtr destination,int dw,int dh,
        IntPtr columns,int columnCount,IntPtr rows,int rowCount,int left,int top,uint argb,int blend,int sourceTopDown);
    [DllImport("sys4_pixel_kernels",CallingConvention=CallingConvention.Cdecl)]
    private static extern void sys4_blit_identity(IntPtr source,int sw,int sh,IntPtr destination,int dw,int dh,
        int sx,int sy,int ox,int oy,int left,int top,int right,int bottom,uint argb,int blend,int opaque,int uniform,int sourceTopDown);

    internal static bool TryBlitMapped(object source,int sw,int sh,Color32[] destination,int dw,int dh,
        int[] columns,int[] rows,int left,int top,uint argb,int blend)
    {
        if(sw<=0||sh<=0||dw<=0||dh<=0||!Available)return false;
        if(checked(sw*sh)!=PixelCount(source)||checked(dw*dh)!=destination.Length||left<0||top<0||
            (long)left+columns.Length>dw||(long)top+rows.Length>dh)
            throw new ArgumentException("Native mapped pixel dimensions/clipping differ from owned buffers.");
        var sourcePin=default(GCHandle);var destinationPin=default(GCHandle);
        var columnsPin=default(GCHandle);var rowsPin=default(GCHandle);
        try
        {
            sys4_blit_mapped(Address(source,ref sourcePin),sw,sh,Address(destination,ref destinationPin),dw,dh,
                Address(columns,ref columnsPin),columns.Length,Address(rows,ref rowsPin),rows.Length,left,top,argb,blend,source is Sys4MovieSurfacePixels?1:0);
            CallCount++;return true;
        }
        finally
        {
            if(rowsPin.IsAllocated)rowsPin.Free();
            if(columnsPin.IsAllocated)columnsPin.Free();
            if(destinationPin.IsAllocated)destinationPin.Free();
            if(sourcePin.IsAllocated)sourcePin.Free();
        }
    }

    internal static bool TryBlit(object source,int sw,int sh,Color32[] destination,int dw,int dh,
        int sx,int sy,int ox,int oy,int left,int top,int right,int bottom,uint argb,int blend,bool opaque,bool uniform)
    {
        if(sw<=0||sh<=0||dw<=0||dh<=0||!Available)return false;
        if(checked(sw*sh)!=PixelCount(source)||checked(dw*dh)!=destination.Length||
            left<0||top<0||right>dw||bottom>dh)
            throw new ArgumentException("Native pixel dimensions/clipping differ from owned buffers.");
        var sourcePin=default(GCHandle);var destinationPin=default(GCHandle);
        try
        {
            sys4_blit_identity(Address(source,ref sourcePin),sw,sh,Address(destination,ref destinationPin),dw,dh,
                sx,sy,ox,oy,left,top,right,bottom,argb,blend,opaque?1:0,uniform?1:0,source is Sys4MovieSurfacePixels?1:0);
            CallCount++;return true;
        }
        finally
        {
            if(destinationPin.IsAllocated)destinationPin.Free();
            if(sourcePin.IsAllocated)sourcePin.Free();
        }
    }

    internal static int VerifyCompositionPinsForTest()
    {
        if(!Available)return 0;
        var prior=compositionPins;
        var pixels=new Color32[4];var other=new Color32[4];
        CompositionPins? parent=null;
        try
        {
            using(parent=new CompositionPins())
            {
                var owned=default(GCHandle);var first=Address(pixels,ref owned);
                if(owned.IsAllocated||first!=Address(pixels,ref owned)||parent.Count!=1)
                    throw new InvalidOperationException("Composition pin identity was not reused.");
                if(first==Address(other,ref owned)||parent.Count!=2)
                    throw new InvalidOperationException("Composition pin conflated distinct arrays.");
                using(var nested=new CompositionPins())
                {
                    if(Address(pixels,ref owned)!=first||nested.Count!=1||parent.Count!=2)
                        throw new InvalidOperationException("Nested composition changed parent pin ownership.");
                }
                if(!ReferenceEquals(compositionPins,parent))
                    throw new InvalidOperationException("Nested composition failed to restore parent pins.");
                CompositionPins? failing=null;
                try{using(failing=new CompositionPins()){Address(pixels,ref owned);throw new ArgumentException("fixture");}}
                catch(ArgumentException){}
                if(failing!.Count!=0||!ReferenceEquals(compositionPins,parent))
                    throw new InvalidOperationException("Composition exception leaked pins.");
            }
            if(parent.Count!=0||!ReferenceEquals(compositionPins,prior))
                throw new InvalidOperationException("Composition return leaked pins.");
            parent.Dispose(); // idempotent cleanup must retain the previous scope
            if(!ReferenceEquals(compositionPins,prior))throw new InvalidOperationException("Repeated pin cleanup changed ownership.");
        }
        finally{parent?.Dispose();}
        return 6;
    }
    internal static int VerifyRectangleFillForTest()
    {
        if(!Available)return 0;
        var random=new System.Random(0xC3F2);
        for(var fixture=0;fixture<512;fixture++)
        {
            var width=fixture%17+1;var height=fixture%11+1;
            var actual=new Color32[width*height];
            for(var index=0;index<actual.Length;index++)actual[index]=new Color32((byte)random.Next(256),
                (byte)random.Next(256),(byte)random.Next(256),(byte)random.Next(256));
            var expected=(Color32[])actual.Clone();
            var left=fixture%width;var right=Math.Min(width,left+fixture%7+1);
            var top=fixture%height;var bottom=Math.Min(height,top+fixture%5+1);
            var color=new Color32((byte)random.Next(256),(byte)random.Next(256),(byte)random.Next(256),(byte)(fixture%256));
            for(var y=top;y<bottom;y++)for(var x=left;x<right;x++)
            {
                var index=(height-y-1)*width+x;var prior=expected[index];
                if(color.a==0)continue;
                expected[index]=color.a==255?color:new Color32(
                    (byte)((color.r*color.a+prior.r*(255-color.a))/255),
                    (byte)((color.g*color.a+prior.g*(255-color.a))/255),
                    (byte)((color.b*color.a+prior.b*(255-color.a))/255),255);
            }
            TryFillRectangle(actual,width,height,left,top,right,bottom,color);
            for(var index=0;index<actual.Length;index++)
                if(!actual[index].Equals(expected[index]))throw new InvalidOperationException("Native rectangle pixels differ from scalar formula.");
        }
        return 512;
    }
}
}
