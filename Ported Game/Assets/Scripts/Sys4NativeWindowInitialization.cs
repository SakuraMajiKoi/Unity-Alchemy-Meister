#nullable enable
using System;

namespace Kamidori.Scripting
{
internal readonly struct Sys4NativeWindowSize
{
    internal readonly int Width,Height;
    internal Sys4NativeWindowSize(int width,int height){Width=width;Height=height;}
}
internal readonly struct Sys4NativeWindowPreferences
{
    internal readonly int ScreenMode,VirtualFullScreen,VirtualFullScreenType,AspectMode,FullScreenWidth,FullScreenHeight;
    internal Sys4NativeWindowPreferences(int screen,int virtualMode,int type,int aspect,int width,int height)
    {ScreenMode=screen;VirtualFullScreen=virtualMode;VirtualFullScreenType=type;AspectMode=aspect;FullScreenWidth=width;FullScreenHeight=height;}
    internal static Sys4NativeWindowPreferences Resolve(Func<string,int?> readStored)
    {
        if(readStored==null)throw new ArgumentNullException(nameof(readStored));
        //00471270 initializes each display key to0;00472530 overwrites only
        //present stored integers via0042DD80. Caller owns source and replay.
        return new Sys4NativeWindowPreferences(readStored("display_ScreenMode")??0,
            readStored("display_VirtualFullScreen")??0,readStored("display_VirtualFullScreenType")??0,
            readStored("display_AspectMode")??0,readStored("display_FullScreenWidth")??0,
            readStored("display_FullScreenHeight")??0);
    }
}
internal static class Sys4NativeWindowInitialization
{
    //00477C20 numeric state initialization only. Required adapter snapshot and
    //00477B20 display-selection result are supplied by the owning device host.
    //Device creation/failure, backbuffer sizing and client rectangles remain
    //separate owners. No OS query or display change is made here.
    internal static Sys4NativeWindowState Initialize(int logicalWidth,int logicalHeight,
        Sys4NativeWindowPreferences preferences,Sys4NativeWindowPrecision precision,Func<Sys4NativeWindowSize> readAdapterDisplay,
        Func<Sys4NativeWindowSize,Sys4NativeWindowSize?> selectDisplay)
    {
        if(readAdapterDisplay==null||selectDisplay==null)
            throw new ArgumentException("Native window initialization requires explicit adapter and display-selection owners.");
        // Native always queries adapter0 mode before either geometry branch.
        var adapter=readAdapterDisplay();
        if(adapter.Width<=0||adapter.Height<=0||logicalWidth<=0||logicalHeight<=0)
            throw new NotSupportedException("Native initialization requires successful positive logical/adapter dimensions.");
        var words=new uint[32];words[0]=unchecked((uint)logicalWidth);words[1]=unchecked((uint)logicalHeight);
        words[4]=unchecked((uint)preferences.VirtualFullScreen);
        words[5]=unchecked((uint)preferences.FullScreenWidth);words[6]=unchecked((uint)preferences.FullScreenHeight);
        words[7]=unchecked((uint)preferences.AspectMode);
        //004063E0 consults virtual type only when VirtualFullScreen equals1.
        words[9]=preferences.VirtualFullScreen==1?unchecked((uint)preferences.VirtualFullScreenType):0u;
        if(words[4]!=0&&words[9]>2)
            throw new NotSupportedException("Cold native unknown virtual mode requires retained preinitialization size recovery.");
        words[12]=words[0];words[13]=words[1];words[14]=words[15]=0x3f800000u;
        for(var n=0;n<16;n++)words[16+n]=n%5==0?0x3f800000u:0u;
        Sys4NativeWindowSize dimensions;
        if(words[4]==0)
        {
            // Either nonzero requested dimension selects BOTH requested words.
            var request=preferences.FullScreenWidth!=0||preferences.FullScreenHeight!=0
                ?new Sys4NativeWindowSize(preferences.FullScreenWidth,preferences.FullScreenHeight)
                :new Sys4NativeWindowSize(logicalWidth,logicalHeight);
            var selected=selectDisplay(request);
            if(!selected.HasValue)throw new InvalidOperationException("Native required display selection failed.");
            dimensions=selected.Value;
            if(dimensions.Width<=0||dimensions.Height<=0)
                throw new NotSupportedException("Native selected display result requires successful positive dimensions.");
            words[2]=unchecked((uint)dimensions.Width);words[3]=unchecked((uint)dimensions.Height);
        }
        else dimensions=adapter;
        var state=new Sys4NativeWindowState(words,precision);state.Update(dimensions.Width,dimensions.Height);
        //00477E92 publishes canonicalized ScreenMode after geometry update.
        state.SetInitializedScreenMode(preferences.ScreenMode!=0?1:0);
        return state;
    }
}
}
