using System.Text.Json;
using Kamidori.Scripting;

internal static class RegistryCheckpoint611Tests
{
    private sealed class Host : ISys4PreparedNativeRecordDrawHost
    {
        internal readonly Sys4NativeRecordRegistry Registry;internal readonly Sys4NativeGraphicsWaitState Manager;internal Func<bool> Action=()=>false;
        internal Host(Sys4NativeRecordRegistry r,Sys4NativeGraphicsWaitState m){Registry=r;Manager=m;}
        public bool IsOwnedBy(Sys4NativeGraphicsWaitState m,Sys4NativeRecordMatrices r)=>ReferenceEquals(m,Manager)&&ReferenceEquals(r,Registry.CopiedRecord);
        public bool Draw(int id)=>Action();
    }
    private sealed class Writer : ISys4PreparedNativeSurfaceWriter,ISys4PreparedNativeSurfaceLock
    {
        private readonly Sys4NativeSurfaceGeometryRegistry sources;internal Writer(Sys4NativeSurfaceGeometryRegistry s)=>sources=s;
        public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry s)=>ReferenceEquals(s,sources);
        public int Fill(int slot,Sys4NativeSurfaceGeometry g,Sys4NativeSourceRectangle r,uint rgb,int alpha)=>throw new InvalidOperationException("No fill");
        public int Lock(int slot,Sys4NativeSurfaceGeometry g,out int pitch){pitch=4;return 0;}
        public int Unlock(int slot,Sys4NativeSurfaceGeometry g)=>0;
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("RegistryCheckpoint611: "+name);}
        void Put(byte[] b,int at,int value)=>BitConverter.GetBytes(value).CopyTo(b,at);
        byte[] Record(int seed)
        {var b=new byte[1235];b[0]=(byte)'K';b[1]=(byte)'R';b[2]=(byte)'M';b[3]=(byte)'1';b[4]=1;for(var n=0;n<306;n++)Put(b,11+n*4,unchecked(seed+n*0x1020304));return b;}
        byte[] Capture(Sys4NativeRecordRegistry r,Sys4NativeGraphicsWaitState m,int limit=8)
        {using var s=new MemoryStream();using(var w=new BinaryWriter(s,System.Text.Encoding.UTF8,true))r.WriteWorkspaceState(w,m,limit);return s.ToArray();}
        Sys4NativeRecordRegistry Restore(byte[] b,Sys4NativeGraphicsWaitState m,Sys4NativeSurfaceGeometryRegistry surfaces,int limit=8)
        {using var s=new MemoryStream(b);using var r=new BinaryReader(s);var v=Sys4NativeRecordRegistry.ReadWorkspaceState(r,m,surfaces,limit);Check(s.Position==s.Length,"component exact extent");return v;}
        var bytes=new byte[5207];bytes[0]=(byte)'K';bytes[1]=(byte)'R';bytes[2]=(byte)'G';bytes[3]=(byte)'1';bytes[4]=1;Put(bytes,5,int.MaxValue);Put(bytes,10,2);
        for(var n=0;n<370;n++)Put(bytes,14+n*4,unchecked((int)0x80000000+n*0x10203));
        Record(3).CopyTo(bytes,1494);Put(bytes,2729,int.MinValue);Record(7).CopyTo(bytes,2733);Put(bytes,3968,int.MaxValue);Record(11).CopyTo(bytes,3972);
        var control=new Sys4TransitionState();var manager=new Sys4NativeGraphicsWaitState(control);var supplied=new Sys4NativeSurfaceGeometryRegistry(manager);
        var geometry=supplied.CaptureForSetup(7,1,1,new Sys4NativeSourceRectangle(0,0,1,1));
        var registry=Restore(bytes,manager,supplied);
        Check(ReferenceEquals(registry.Surfaces,supplied)&&supplied.IsCurrent(7,geometry)&&registry.IsOwnedBy(manager),"exact supplied source owner retained, no blank replacement");
        Check(registry.Count==2&&registry.IdAt(0)==int.MinValue&&registry.IdAt(1)==int.MaxValue&&registry.StructuralRevision==int.MaxValue,"fixed signed ordering/revision without replaying inserts");
        for(var n=0;n<185;n++)Check(registry.RequireExisting(int.MinValue).Word(n*4)==BitConverter.ToUInt32(bytes,2744+n*4),"nested first record all185words");
        Check(registry.CopiedRecord.Word(0)==3&&registry.RequireExisting(int.MaxValue).Word(0)==11&&manager.DirtyB574==0&&manager.PendingB57C==0,"distinct copied/storage owners and unchanged manager");
        Check(Capture(registry,manager).SequenceEqual(bytes),"exact packet preserves caches and both scratch arrays");
        registry.EnsureForCommand(0);Check(registry.StructuralRevision==int.MinValue&&registry.IdAt(1)==0,"restored revision wraps on next real insertion");
        var liveManager=new Sys4NativeGraphicsWaitState();var live=new Sys4NativeRecordRegistry(liveManager);live.EnsureForCommand(5).SetDraw(7,0,0,1,1,0,0,0);live.CopyForCommand(5,-9);live.CopyForCommand(5,7);live.EraseForCommand(5);
        var liveBytes=Capture(live,liveManager);var rebound=Restore(liveBytes,liveManager,live.Surfaces);
        Check(rebound.Count==2&&rebound.IdAt(0)==-9&&rebound.IdAt(1)==7&&rebound.StructuralRevision==4&&rebound.QueryActiveSource(-9)==7,"functional copy/erase order and revision survive same-runtime reconstruction");
        Check(!ReferenceEquals(rebound.CopiedRecord,live.CopiedRecord)&&!ReferenceEquals(rebound.RequireExisting(7),live.RequireExisting(7)),"new record identities require new draw hosts");
        var oldHost=new Host(live,liveManager);var rejected=false;try{rebound.DrawCopied(7,oldHost);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&Capture(rebound,liveManager).SequenceEqual(liveBytes),"old copied-record host rejected without faulting restored registry");
        var currentHost=new Host(rebound,liveManager);
        void Refused(Sys4NativeRecordRegistry r,Sys4NativeGraphicsWaitState expected,int limit,string name)
        {using var s=new MemoryStream();using var w=new BinaryWriter(s);var denied=false;try{r.WriteWorkspaceState(w,expected,limit);}catch(InvalidOperationException){denied=true;}Check(denied&&s.Length==0,name);}
        currentHost.Action=()=>{Refused(rebound,liveManager,8,"copied callback capture refused even outside active manager");rebound.CopiedRecord.SetColor(0,0x12345678);Check(rebound.QueryColor(7)==0xffffffff,"copied mutation stays unpublished inside callback");return false;};
        Check(!rebound.DrawCopied(7,currentHost)&&!rebound.CopiedDrawActive&&rebound.QueryColor(7)==0x12345678,"false draw return copies back completed mutation");
        Check(Capture(rebound,liveManager).Length>0,"completed copied draw capture allowed");
        var failure=new IOException("Owned copied draw failure");currentHost.Action=()=>throw failure;var retained=false;
        try{rebound.DrawCopied(7,currentHost);}catch(IOException ex){retained=ReferenceEquals(ex,failure);}Check(retained,"copied failure identity preserved");
        Refused(rebound,liveManager,8,"faulted registry cannot serialize as healthy");
        Refused(live,new Sys4NativeGraphicsWaitState(),8,"foreign manager refused before bytes");Refused(live,liveManager,1,"capture record budget refused before bytes");
        liveManager.BeginManager(true);Refused(live,liveManager,8,"active manager capture refused");
        using(var s=new MemoryStream(liveBytes))using(var r=new BinaryReader(s)){rejected=false;try{Sys4NativeRecordRegistry.ReadWorkspaceState(r,liveManager,live.Surfaces,8);}catch(InvalidOperationException){rejected=true;}Check(rejected&&s.Position==0,"active manager restore refused before read");}liveManager.EndManager();
        var foreign=new Sys4NativeSurfaceGeometryRegistry(new Sys4NativeGraphicsWaitState());using(var s=new MemoryStream(liveBytes))using(var r=new BinaryReader(s))
        {rejected=false;try{Sys4NativeRecordRegistry.ReadWorkspaceState(r,liveManager,foreign,8);}catch(InvalidOperationException){rejected=true;}Check(rejected&&s.Position==0,"foreign source owner refused before parse");}
        live.Surfaces.CaptureForSetup(1,1,1,new Sys4NativeSourceRectangle(0,0,1,1));live.Surfaces.PrepareWriter(new Writer(live.Surfaces));
        Check(live.Surfaces.BeginTextureWriteForCommand(1,out var pitch)&&pitch==4,"owned synthetic texture-lock boundary");
        Refused(live,liveManager,8,"locked source capture refused");using(var s=new MemoryStream(liveBytes))using(var r=new BinaryReader(s))
        {rejected=false;try{Sys4NativeRecordRegistry.ReadWorkspaceState(r,liveManager,live.Surfaces,8);}catch(InvalidOperationException){rejected=true;}Check(rejected&&s.Position==0,"locked source restore refused before parse");}
        Check(live.Surfaces.EndTextureWriteForCommand(1)&&Capture(live,liveManager).Length>0,"lock exit restores eligibility without resource reconstruction");
        // Marker true exercises the established CPU helper ABI, after parsing.
        live.PrepareRotationCommands();var rotation=Capture(live,liveManager);var withRotation=Restore(rotation,liveManager,live.Surfaces);
        Check(withRotation.RotationCommandsPrepared&&Capture(withRotation,liveManager).SequenceEqual(rotation),"rotation capability explicitly prepared, not just copied marker");
        foreach(var offset in new[]{0,4,9,1499})
        {var bad=(byte[])bytes.Clone();bad[offset]=2;rejected=false;try{Restore(bad,manager,supplied);}catch(InvalidDataException){rejected=true;}Check(rejected,"bad registry/nested format marker");}
        foreach(var count in new[]{-1,9,int.MaxValue})
        {var bad=(byte[])bytes.Clone();Put(bad,10,count);rejected=false;try{Restore(bad,manager,supplied);}catch(InvalidDataException){rejected=true;}Check(rejected,"negative/over-budget record count");}
        foreach(var id in new[]{int.MinValue,int.MinValue+1})
        {var bad=(byte[])bytes.Clone();Put(bad,2729,0);Put(bad,3968,id);rejected=false;try{Restore(bad,manager,supplied);}catch(InvalidDataException){rejected=true;}Check(rejected,"duplicate/descending signed IDs rejected");}
        // Duplicate separately; previous two cases deliberately descend.
        var duplicate=(byte[])bytes.Clone();Put(duplicate,3968,int.MinValue);rejected=false;try{Restore(duplicate,manager,supplied);}catch(InvalidDataException){rejected=true;}Check(rejected,"duplicate ID rejected");
        for(var length=0;length<bytes.Length;length++)
        {rejected=false;try{Restore(bytes.AsSpan(0,length).ToArray(),manager,supplied);}catch(EndOfStreamException){rejected=true;}Check(rejected,"every registry truncation rejected");}
        Check(supplied.IsCurrent(7,geometry)&&manager.ClockB56C==0&&manager.PendingB57C==0,"failed restores preserve supplied source/manager");
        File.WriteAllText(Path.Combine(output,"registry-checkpoint611.json"),JsonSerializer.Serialize(new{status="PASS",checks,baseBytes=2729,recordBytes=1239,
            scope="Numeric registry order/revision/copied+record state with explicit existing same-manager source owner; healthy draw/fault/lock and limits/refusal/format/truncation. Same-runtime source reuse and CPU helper ABI only; no source graph/physical hosts/full VM/save/native acceptance."}));
        Console.WriteLine($"PASS {checks} registry component checks");
    }
}
