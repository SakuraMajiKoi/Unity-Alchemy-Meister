using System.Buffers.Binary;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class SavedImageReload877Tests
{
    private sealed class Image(int id):Sys4NativeResolvedImage(id){}
    private sealed class Loader(Sys4NativeSurfaceGeometryRegistry registry):ISys4PreparedNativeSurfaceLoader
    {
        internal readonly List<string> Events=new();internal bool Fail;
        public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry r)=>ReferenceEquals(registry,r);
        public Sys4NativeResolvedImage Resolve(int id){Events.Add("resolve:"+id);return new Image(id);}
        public Sys4NativeCreatedSurface Construct(int slot,bool divided){Events.Add("construct:"+slot+":"+divided);return new(()=>Events.Add("retire:"+slot));}
        public bool Initialize(Sys4NativeCreatedSurface s,Sys4NativeResolvedImage image,uint key,bool divided)
        {Events.Add("initialize:"+image.SourceId+":"+key);if(Fail)return false;s.Geometry.InitializeCreated(2,3,0);return true;}
        public void Bind(int slot,Sys4NativeCreatedSurface s)=>Events.Add("bind:"+slot);
        public void Release(Sys4NativeResolvedImage image)=>Events.Add("release:"+image.SourceId);
    }
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("ImageReload877: "+why);}
        void Refuse(Action a,string why){bool failed=false;try{a();}catch(Exception e)when(e is InvalidOperationException or NotSupportedException){failed=true;}Check(failed,why);}
        const int Budget=64*1024*1024;
        var dat=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE66.DAT"));
        var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(dat,Budget));
        var actual=new Sys4CanonicalSavedImageReload877(slot.Resources764);
        Check(actual.Entries.Count==1&&actual.Entries[0].Slot==4&&actual.Entries[0].Resource==68&&actual.Entries[0].PackedKey==0,"independent actual66numeric row projection");
        var payload=new byte[0x5304];
        void Set(int at,int value)=>BinaryPrimitives.WriteInt32LittleEndian(payload.AsSpan(at,4),value);
        void Row(int n,int id,uint key,int flag){int at=0x4E4+n*20;Set(at,id);Set(at+4,unchecked((int)key));Set(at+8,flag);Set(at+12,123);Set(at+16,456);}
        Row(9,42,0xFFFFFFFF,1);Row(2,17,0,1);Row(1,-1,88,1);Row(4,19,99,2);
        var plan=new Sys4CanonicalSavedImageReload877(new Sys4NativeSaveResources764(payload));
        Check(plan.Entries.Count==2&&plan.Entries[0].Slot==2&&plan.Entries[1].Slot==9&&plan.Entries[1].PackedKey==0xFFFFFFFF,"selection/order/raw key and ignored flags/words");
        var registry=new Sys4NativeSurfaceGeometryRegistry(new Sys4NativeGraphicsWaitState());registry.InitializeFreshNativeOwnership();registry.InitializeFreshNativeDescriptors();var loader=new Loader(registry);registry.PrepareLoader(loader);
        plan.Apply(registry,(id,key)=>loader.Events.Add("prepare:"+id+":"+key));
        Check(plan.Completed&&!plan.Faulted&&plan.AppliedCount==2,"ordered application completes");
        Check(loader.Events.SequenceEqual(new[]{"prepare:17:0","resolve:17","construct:2:False","initialize:17:0","bind:2","release:17","prepare:42:4294967295","resolve:42","construct:9:False","initialize:42:4294967295","bind:9","release:42"}),"exact prepare/lease/construct/init/bind/release sequence");
        Check(registry.TryReadResourceIdentity(9,out int id)&&id==42&&registry.TryReadColorKey71C(9,out uint key)&&key==0xFFFFFFFF,"identity and packed key publish through canonical owner");
        int before=loader.Events.Count;Refuse(()=>plan.Apply(registry,(_,_)=>{}),"repeat refuses before effects");Check(loader.Events.Count==before,"repeat unchanged");
        var failed=new Sys4CanonicalSavedImageReload877(new Sys4NativeSaveResources764(payload));loader.Fail=true;
        Refuse(()=>failed.Apply(registry,(_,_)=>{}),"initializer failure refuses");
        Check(failed.Faulted&&!failed.Completed&&failed.AppliedCount==0&&loader.Events.Last()=="release:17","failed image lease released and transaction terminal");
        Refuse(()=>failed.Apply(registry,(_,_)=>{}),"failed transaction cannot retry");
        Set(0x34,1);Set(0x38,1);Refuse(()=>new Sys4CanonicalSavedImageReload877(new Sys4NativeSaveResources764(payload)),"unproved primary receiver rejected");
        File.WriteAllText(Path.Combine(output,"saved-image-reload877.json"),JsonSerializer.Serialize(new{status="PASS_PLAN_AND_FAKE_OWNER_ONLY",checks,scope="Actual66row metadata plus synthetic backend sequencing/key/refusal/lease lifetime. No asset decoding,GPU/native load/session continuation or gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS877 saved image row/order/key/lease/refusal:{checks}checks");
    }
    internal static void VerifyPhysical(Sys4NativeLoadPreparation733 prep,Sys4CanonicalSession session,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("ImageReload877physical: "+why);}
        var plan=session.SavedImageReload877??throw new InvalidDataException("Missing same-owner reload transaction");
        Check(plan.Completed&&plan.AppliedCount==1&&plan.Entries[0].Slot==4&&plan.Entries[0].Resource==68&&plan.Entries[0].PackedKey==0,"actual saved image row applied once");
        var sources=session.Core.Registry.Surfaces;
        Check(sources.TryReadResourceIdentity(4,out int id)&&id==68,"canonical resource identity");
        Check(sources.TryReadColorKey71C(4,out uint key)&&key==0,"canonical raw packed key");
        Check(sources.TryReadTextSource(4,out var geometry)&&geometry!=null&&geometry.Width>0&&geometry.Height>0,"decoded image geometry known");
        var binding=session.Host.RequireCurrentSourceForRead(4,geometry!);Check(binding.Token.PixelsDefined,"current physical source content is defined");
        Check(ReferenceEquals(session.Core.Vm,prep.Candidate)&&prep.Candidate.FrameCount==0&&prep.Candidate.NativeInitializationInstructions718==0&&!prep.PrefixAttempted,"same candidate before callback/source/frame execution");
        File.WriteAllText(Path.Combine(output,"saved-image-reload877-physical.json"),JsonSerializer.Serialize(new{status="PASS_PRIVATE_CONSTRUCTION_RESOURCE_ONLY",checks,id,key,width=geometry!.Width,height=geometry.Height,
            scope="Actual saved66row loaded through same canonical registry/loader/privateD3D owners before callback. No framebuffer capture,scene text/CG/voice viewing,audio playback,source execution,ordinaryframe,input/adoption/native pixel or gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS877 private actual saved resource descriptor/knowncontent:{checks}checks;no frame/content output");
    }
}
