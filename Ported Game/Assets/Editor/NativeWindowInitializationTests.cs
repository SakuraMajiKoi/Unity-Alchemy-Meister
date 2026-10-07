using System;
using System.Collections.Generic;
using System.IO;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class NativeWindowInitializationTests
{
    internal static void Run(IReadOnlyVfs vfs,string output,Sys4NativeWindowPrecision precision=Sys4NativeWindowPrecision.Single24)
    {
        var checks=0;void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Native window initialization: "+message);}
        var catalog=vfs.ReadAllBytes("SYS4INI.BIN");
        var lw=Sys4IndexReader.ReadStartupInteger(catalog,"ScreenX");var lh=Sys4IndexReader.ReadStartupInteger(catalog,"ScreenY");
        Check(lw==1024&&lh==576,"effective authored logical size");
        var requested=new List<string>();
        var defaults=Sys4NativeWindowPreferences.Resolve(key=>{requested.Add(key);return null;});
        Check(requested.Count==6&&new HashSet<string>(requested).Count==6,"only six known numeric preference keys");
        Check(defaults.ScreenMode==0&&defaults.VirtualFullScreen==0&&defaults.VirtualFullScreenType==0&&
            defaults.AspectMode==0&&defaults.FullScreenWidth==0&&defaults.FullScreenHeight==0,"proved native defaults");
        var calls=new List<string>();
        var state=Sys4NativeWindowInitialization.Initialize(lw.GetValueOrDefault(),lh.GetValueOrDefault(),defaults,precision,
            ()=>{calls.Add("adapter");return new Sys4NativeWindowSize(1920,1080);},
            size=>{calls.Add("select");Check(size.Width==1024&&size.Height==576,"default logical display request");return new Sys4NativeWindowSize(1280,720);});
        Check(calls.Count==2&&calls[0]=="adapter"&&calls[1]=="select","adapter snapshot before selection");
        Check(state.Word(2)==1280&&state.Word(3)==720&&state.Word(10)==128&&state.Word(11)==72&&
            state.Word(12)==1024&&state.Word(13)==576,"selected mode dimensions own nonvirtual centering");
        Check(state.Word(5)==0&&state.Word(6)==0&&state.Word(8)==0&&state.Word(16)==0x3f800000u&&
            state.Word(21)==0x3f800000u&&state.Word(14)==0x3f800000u,"nonvirtual initialized identity and retained request");
        var overrides=new Dictionary<string,int>{{"display_FullScreenWidth",1920},{"display_ScreenMode",-7}};
        var configured=Sys4NativeWindowPreferences.Resolve(key=>overrides.TryGetValue(key,out var value)?value:(int?)null);
        state=Sys4NativeWindowInitialization.Initialize(1024,576,configured,precision,()=>new Sys4NativeWindowSize(1280,720),
            size=>{Check(size.Width==1920&&size.Height==0,"one nonzero request selects both raw dimensions");return new Sys4NativeWindowSize(1920,1080);});
        Check(state.Word(5)==1920&&state.Word(6)==0&&state.Word(8)==1,"preferences override and canonical screen flag");
        state=Sys4NativeWindowInitialization.Initialize(1024,576,new Sys4NativeWindowPreferences(0,1,2,0,0,0),precision,
            ()=>new Sys4NativeWindowSize(1280,800),size=>throw new InvalidOperationException("Virtual mode must not select display"));
        Check(state.Word(2)==1280&&state.Word(3)==800&&state.Word(5)==1280&&state.Word(6)==800&&
            state.Word(11)==40&&state.Word(13)==720&&state.Word(14)==0x3fa00000u,"virtual mode2 retained adapter geometry");
        state=Sys4NativeWindowInitialization.Initialize(1024,576,new Sys4NativeWindowPreferences(1,1,1,0,0,0),precision,
            ()=>new Sys4NativeWindowSize(1920,1080),size=>throw new InvalidOperationException("Virtual mode must not select display"));
        Check(state.Word(2)==1024&&state.Word(3)==576&&state.Word(14)==0x3f800000u&&
            state.Word(16)==0x3ff00000u&&state.Word(21)==0x3ff00000u&&state.Word(8)==1,"mode1 matrix distinct from pivot factors");
        state=Sys4NativeWindowInitialization.Initialize(1024,576,new Sys4NativeWindowPreferences(0,2,999,1,9,17),precision,
            ()=>new Sys4NativeWindowSize(1920,1080),size=>throw new InvalidOperationException("Virtual mode must not select display"));
        Check(state.Word(9)==0&&state.Word(5)==1920&&state.Word(6)==1080&&state.Word(16)==0x3f800000u,
            "virtual type only queried for flag exactly1; update replaces old request");
        var rejected=false;
        try{Sys4NativeWindowInitialization.Initialize(1024,576,defaults,precision,()=>new Sys4NativeWindowSize(1920,1080),size=>null);}
        catch(InvalidOperationException){rejected=true;}Check(rejected,"selection failure blocks numeric publication");
        rejected=false;
        try{Sys4NativeWindowInitialization.Initialize(1024,576,new Sys4NativeWindowPreferences(0,1,3,0,0,0),precision,
            ()=>new Sys4NativeWindowSize(1920,1080),size=>throw new InvalidOperationException("Unreached selection"));}
        catch(NotSupportedException){rejected=true;}Check(rejected,"unknown cold mode needs prior retained size");
        rejected=false;try{Sys4NativeWindowInitialization.Initialize(1024,576,defaults,precision,null!,size=>null);}
        catch(ArgumentException){rejected=true;}Check(rejected,"required adapter owner");
        File.WriteAllText(Path.Combine(output,precision==Sys4NativeWindowPrecision.Double53?"native-window-initialization-53-tests.json":"native-window-initialization-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"logicalWidth\":"+lw+",\"logicalHeight\":"+lh+",\"scope\":\"Numeric native defaults/initialization and required provider order; no installed preferences/device creation/display enumeration/production/FPS acceptance\"}");
    }
}
