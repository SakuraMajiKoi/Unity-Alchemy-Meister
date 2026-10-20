using System.Text.Json;
using Kamidori.Scripting;

internal static class ViewCheckpoint609Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("ViewCheckpoint609: "+name);}
        uint Raw(float v)=>unchecked((uint)BitConverter.SingleToInt32Bits(v));
        byte[] Capture(Sys4NativeConfiguredViewState v,Sys4NativeGraphicsWaitState m)
        {using var s=new MemoryStream();using(var w=new BinaryWriter(s,System.Text.Encoding.UTF8,true))v.WriteWorkspaceState(w,m);return s.ToArray();}
        Sys4NativeConfiguredViewState Restore(byte[] bytes,Sys4NativeGraphicsWaitState m)
        {using var s=new MemoryStream(bytes);using var r=new BinaryReader(s);var v=Sys4NativeConfiguredViewState.ReadWorkspaceState(r,m);Check(s.Position==s.Length,"component exact extent");return v;}
        Sys4NativeGraphicsWaitState CopyManager(Sys4NativeGraphicsWaitState m,Sys4TransitionState c)
        {using var s=new MemoryStream();using(var w=new BinaryWriter(s,System.Text.Encoding.UTF8,true))m.WriteWorkspaceState(w,c);s.Position=0;using var r=new BinaryReader(s);return Sys4NativeGraphicsWaitState.ReadWorkspaceState(r,out _);}
        void Put(byte[] b,int at,uint word)=>BitConverter.GetBytes(word).CopyTo(b,at);
        // Independent explicit fixed layout includes arbitrary raw float bits.
        var bytes=new byte[945];bytes[0]=(byte)'K';bytes[1]=(byte)'C';bytes[2]=(byte)'V';bytes[3]=(byte)'1';bytes[4]=1;
        Put(bytes,5,0x80000000);Put(bytes,9,0xffffffff);
        for(var n=0;n<185;n++)Put(bytes,13+n*4,unchecked(0x80000000u+(uint)n*0x1020304u));
        for(var n=0;n<48;n++)Put(bytes,753+n*4,unchecked(0x7f800001u+(uint)n*0x10203u));
        Put(bytes,13+0x18,0x80000000);Put(bytes,753,0x7fc01234);
        var control=new Sys4TransitionState();var manager=new Sys4NativeGraphicsWaitState(control);
        var view=Restore(bytes,manager);
        Check(view.IsOwnedBy(manager)&&view.First428==int.MinValue&&view.Count42C==-1,"fresh same-manager owner and raw signed range");
        for(var n=0;n<185;n++)Check(view.RecordWord(n*4)==BitConverter.ToUInt32(bytes,13+n*4),"all185 raw words");
        for(var n=0;n<48;n++)Check(view.PreparedWord(n/16,n%16)==BitConverter.ToUInt32(bytes,753+n*4),"all48 prepared words, including IEEE payloads");
        Check(Capture(view,manager).SequenceEqual(bytes)&&manager.DirtyB574==0&&manager.PendingB57C==0,"exact packet; restore avoids constructor/setter manager mutation");
        void Refused(Sys4NativeGraphicsWaitState expected,string name)
        {using var s=new MemoryStream();using var w=new BinaryWriter(s);var refused=false;try{view.WriteWorkspaceState(w,expected);}catch(InvalidOperationException){refused=true;}Check(refused&&s.Length==0,name);}
        Refused(new Sys4NativeGraphicsWaitState(),"foreign manager refused before bytes");manager.BeginManager(true);Refused(manager,"active pass refused before bytes");
        using(var s=new MemoryStream(bytes))using(var r=new BinaryReader(s))
        {var refused=false;try{Sys4NativeConfiguredViewState.ReadWorkspaceState(r,manager);}catch(InvalidOperationException){refused=true;}Check(refused&&s.Position==0,"active restore refused before read");}manager.EndManager();
        Check(Capture(view,manager).SequenceEqual(bytes),"refusal leaves view unchanged");
        bool Pass(Sys4NativeConfiguredViewState v,Sys4NativeGraphicsWaitState m,uint clock)
        {m.CaptureManagerClock(clock);Check(m.BeginManager(true),"matching manager pass begins");try{return v.PrepareFiniteMatrices(clock);}finally{m.EndManager();}}
        var liveControl=new Sys4TransitionState();var liveManager=new Sys4NativeGraphicsWaitState(liveControl);var live=new Sys4NativeConfiguredViewState(liveManager);
        live.SetRange(-3,-1);live.SetTimedTranslation(10,20,20,40,60);
        Check(Pass(live,liveManager,100)&&Pass(live,liveManager,120),"valid finite view prepares without layer active bit");
        Check(live.RecordWord(0x34)==100&&live.RecordWord(0x19c)==0&&live.PreparedWord(2,12)==Raw(10)&&live.PreparedWord(2,13)==Raw(20)&&liveManager.PendingB57C==1,"explicit midpoint output differs from retained base");
        var rm=CopyManager(liveManager,liveControl);var restored=Restore(Capture(live,liveManager),rm);
        Check(Capture(restored,rm).SequenceEqual(Capture(live,liveManager))&&rm.PendingB57C==1,"paired intermediate state copied without recomputation");
        Check(Pass(live,liveManager,130)&&Pass(restored,rm,130),"both continuation passes complete");
        Check(Capture(restored,rm).SequenceEqual(Capture(live,liveManager))&&restored.RecordWord(0x19c)==Raw(20)&&restored.PreparedWord(2,12)==Raw(20)&&restored.RecordWord(0x58)==0&&restored.RecordWord(0x34)==0&&rm.PendingB57C==0&&rm.DirtyB574==1,"explicit endpoint and byte-exact record/output continuation");
        live.SetRange(int.MinValue,0);var retained=live.PreparedWord(2,12);var zeroManager=CopyManager(liveManager,liveControl);var zero=Restore(Capture(live,liveManager),zeroManager);
        Check(zero.Count42C==0&&zero.First428==int.MinValue&&zero.PreparedWord(2,12)==retained&&retained==Raw(20),"zero count preserves stale prepared output");
        Check(!Pass(zero,zeroManager,999)&&zero.PreparedWord(2,12)==retained&&zeroManager.PendingB57C==0,"zero-count continuation skips recomputation");
        live.Reset();var resetManager=CopyManager(liveManager,liveControl);var reset=Restore(Capture(live,liveManager),resetManager);
        Check(reset.Count42C==0&&reset.RecordWord(0x19c)==0&&reset.PreparedWord(2,12)==Raw(20),"raw reset retains prior prepared matrices in packet");
        var lazyControl=new Sys4TransitionState();var lm=new Sys4NativeGraphicsWaitState(lazyControl);var lazy=new Sys4NativeConfiguredViewState(lm);lazy.SetRange(0,1);lazy.SetTimedScale(0,10,2,3,4);
        var cm=CopyManager(lm,lazyControl);var cl=Restore(Capture(lazy,lm),cm);
        Check(cl.RecordWord(0x34)==0&&Pass(cl,cm,0)&&cl.RecordWord(0x34)==0&&Pass(cl,cm,1)&&cl.RecordWord(0x34)==1,"unstarted and zero-clock lazy sentinel preserved");
        cm.RequestForceCompletion();Check(Pass(cl,cm,2)&&cl.RecordWord(0x6c)==Raw(2)&&cl.RecordWord(0x50)==0&&cm.PendingB57C==0,"restored paired manager force completes finite scale");
        foreach(var offset in new[]{0,4})
        {var bad=(byte[])bytes.Clone();bad[offset]=2;var refused=false;try{Restore(bad,manager);}catch(InvalidDataException){refused=true;}Check(refused,"invalid header/version rejected");}
        for(var length=0;length<bytes.Length;length++)
        {var refused=false;try{Restore(bytes.AsSpan(0,length).ToArray(),manager);}catch(EndOfStreamException){refused=true;}Check(refused,"every truncation rejected");}
        Check(Capture(view,manager).SequenceEqual(bytes),"failed parsing leaves existing view untouched");
        File.WriteAllText(Path.Combine(output,"view-checkpoint609.json"),JsonSerializer.Serialize(new{status="PASS",checks,packetBytes=945,
            scope="Pure signed-range/raw185/prepared48 component; explicit bit-layout and midpoint/endpoint/lazy/stale output oracles, paired607manager, capture refusal/truncation. No physical B5D0/window/raster, complete VM/save or native acceptance."}));
        Console.WriteLine($"PASS {checks} configured-view component checks");
    }
    internal static void ExistingRegressions(string output)
    {
        Directory.CreateDirectory(output);NativeConfiguredViewTests.Run(output);PreparedConfiguredViewTests.Run(output);
        var bytes=new byte[60];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);bytes[0x20]=0x1c;NativeConfiguredViewVmTests.Run(Sys4Header.Parse(bytes),output);
    }
}
