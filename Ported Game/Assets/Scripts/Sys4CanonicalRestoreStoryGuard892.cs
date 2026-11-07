#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
// Immutable private diagnostic origin. It never enables normal scene pixels,
// text, voices, arbitrary registered sources, public frames or adoption.
internal sealed class Sys4CanonicalRestoreStoryGuard892
{
    private readonly Sys4CanonicalSession session;
    private readonly Sys4NativeLoadPreparation733 preparation;
    internal Sys4CanonicalStoryRestoreProfile907 Profile{get;}
    private bool installed;
    private readonly Dictionary<(int,int,int),Sys4PreparedRecordRasterHost.PreparedSourcePayload> blacks=new();
    private readonly HashSet<(int,int)> registeredBlacks912=new();
    private readonly byte[] frame;
    internal bool Prepared{get;private set;}
    internal int HeaderPreparations{get;private set;}
    internal int Captures{get;private set;}
    internal Sys4CanonicalImageCost917? ImageCosts917{get;private set;}
    internal Sys4CanonicalRestoreStoryGuard892(Sys4CanonicalSession session,Sys4NativeLoadPreparation733 preparation,bool beforeReload907=false)
    {
        Profile=Sys4CanonicalStoryRestoreProfile907.Demand(preparation);
        this.session=session;this.preparation=preparation;
        if(!ReferenceEquals(session.Core.Vm,preparation.Candidate)||session.Core.Vm.FrameCount!=0||session.Movies!=null||
            session.SavedImageReload877==null||
            (beforeReload907?session.SavedImageReload877.Attempted:!session.SavedImageReload877.Completed||session.SavedImageReload877.AppliedCount!=Profile.Source.Secondary)||
            session.Adv==null||session.Cold.Images==null||session.Cold.Loader==null)
            throw new InvalidOperationException("Story guard requires its prepared private pre-frame owner graph.");
        frame=BlackBytes(Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height);
    }
    private static byte[] BlackBytes(int width,int height)
    {var pixels=new byte[checked(width*height*4)];for(int n=3;n<pixels.Length;n+=4)pixels[n]=255;return pixels;}
    private void DemandLive()
    {
        if(!ReferenceEquals(session.Core.Vm,preparation.Candidate)||session.Core.Vm.NativeRestoreFaulted817)
            throw new InvalidOperationException("Restored story guard owner is retired or invalid.");
    }
    internal bool Owns(Sys4CanonicalSession candidate)=>Prepared&&ReferenceEquals(candidate,session)&&!session.Core.Vm.NativeRestoreFaulted817;
    internal void DemandPreparation(Sys4Vm vm,int source)
    {DemandLive();if(Prepared||!ReferenceEquals(vm,preparation.Candidate)||!Profile.IsPreparationSource915(source))throw new InvalidOperationException("Guarded story preparation source capability absent.");}
    internal void VerifyPreparationBytes915(int id,string name,byte[] bytes)
    {DemandPreparation(session.Core.Vm,id);Profile.VerifyPreparationBytes915(id,name,bytes);}
    internal void Install907()
    {
        DemandLive();if(installed)throw new InvalidOperationException("Story protection is already installed.");
        var vm=session.Core.Vm;
        vm.OpaqueNativePresentation698=()=>true;
        vm.SuppressVoiceForExternalCallPredicate=_=>true;
        session.Host.SuppressPhysicalRecords691=()=>true;
        session.Cold.Images!.ExcludedPixelSource693=_=>true;
        vm.ManagedInstruction+=(script,i)=>{
            DemandLive();
            if(i.Opcode is 0x1F9 or 0x249)
                PrepareOpaqueImage(vm.ReadReplayOperand698(i.Argument(0)),Sys4NativeImagePreparation701.PackKey(vm.ReadReplayOperand698(i.Argument(2))),i.Opcode==0x249);
        };
        installed=true;
    }
    internal void Prepare()
    {
        DemandPreparation(session.Core.Vm,unchecked((int)Profile.Source.Id));
        if(!installed)Install907();
        if(session.SavedImageReload877 is not {Completed:true}||session.SavedImageReload877.AppliedCount!=Profile.Source.Secondary)
            throw new InvalidOperationException("Story saved image restoration is incomplete.");
        session.Adv!.PrepareRestoreStoryGuarded892(unchecked((int)Profile.Source.Id),this);
        if(Profile.RequiredSuccessor915 is int successor)
        {
            preparation.RegisteredAdmission820.DemandNumeric(successor);
            if(session.Closure.ContainsKey(successor))throw new InvalidOperationException("Guarded successor unexpectedly precedes its pinned preparation.");
            session.Adv.PrepareRestoreStoryGuarded892(successor,this);
        }
        var vm=session.Core.Vm;
        // Keep this origin through prepared helper calls and returns. A new
        // unprepared child is refused before ordinary text/image preparation.
        vm.ExternalScriptResolver=id=>{
            DemandLive();preparation.RegisteredAdmission820.DemandNumeric(id);
            if(session.Closure.TryGetValue(id,out var source))return source;
            throw new NotSupportedException("Unprepared guarded restored-story child: resource="+id);
        };
        Prepared=true;
    }
    internal void PrepareOpaqueImage(int id)=>PrepareOpaqueImage(id,0);
    internal void PrepareOpaqueImage(int id,uint key)=>PrepareOpaqueImage(id,key,false);
    private void PrepareOpaqueImage(int id,uint key,bool divided)
    {
        DemandLive();var vm=session.Core.Vm;var probe=vm.ExecutionCostProbe902;
        Sys4CanonicalImageCost917.Sample? cost=probe==null?null:new Sys4CanonicalImageCost917.Sample{
            PassBefore=probe.Passes,Frame=vm.FrameCount,Source=vm.NativeRestoreActiveSource857,Resource=id,Key=key,Divided=divided};
        int before=HeaderPreparations;
        try{PrepareOpaqueImageCore917(id,key,divided,cost);if(cost!=null)cost.Completed=true;}
        finally{if(cost!=null){cost.HeaderDelta=HeaderPreparations-before;(ImageCosts917??=new Sys4CanonicalImageCost917()).Record(cost);}}
    }
    private void PrepareOpaqueImageCore917(int id,uint key,bool divided,Sys4CanonicalImageCost917.Sample? cost)
    {
        DemandLive();var loader=session.Cold.Loader!;
        if(loader.HasVariant(id,key,divided)){if(cost!=null)cost.Cached=true;return;}
        // All new images in this private origin are conservatively protected.
        // Header API never reads bitmap/alpha sections; no scene pixel decode.
        long began=cost==null?0:System.Diagnostics.Stopwatch.GetTimestamp();
        var fact=Sys4CollectionHeader693.Read(session.Vfs,id,_=>true);
        if(cost!=null)cost.HeaderMs=Sys4CanonicalImageCost917.Sample.Elapsed(began);
        int edge=divided?session.Cold.Images!.Division:Math.Max(fact.Width,fact.Height);
        if(cost!=null){cost.Width=fact.Width;cost.Height=fact.Height;cost.Edge=edge;}
        if(!blacks.TryGetValue((fact.Width,fact.Height,edge),out var payload))
        {
            if(cost!=null){cost.NewBlack=true;began=System.Diagnostics.Stopwatch.GetTimestamp();}
            var physical=session.Keys.Next();
            session.Raster.PrepareSource(physical,fact.Width,fact.Height,edge,BlackBytes(fact.Width,fact.Height));
            payload=session.Host.PrepareSourcePayload(physical,session.Raster.PreparedSource(physical),edge);
            if(registeredBlacks912.Add((fact.Width,fact.Height)))session.Host.PrepareBlackPayload693(fact.Width,fact.Height,payload);
            blacks.Add((fact.Width,fact.Height,edge),payload);
            if(cost!=null)cost.BlackMs=Sys4CanonicalImageCost917.Sample.Elapsed(began);
        }
        if(cost!=null)began=System.Diagnostics.Stopwatch.GetTimestamp();
        loader.PrepareOpaqueVariant698(id,key,fact.Width,fact.Height,fact.HeaderSha256,payload,divided);HeaderPreparations++;
        if(cost!=null)cost.VariantMs=Sys4CanonicalImageCost917.Sample.Elapsed(began);
    }
    internal void Capture(byte[] destination)
    {
        DemandLive();if(!Prepared||destination.Length!=frame.Length)throw new InvalidOperationException("Guarded story capture capability/geometry absent.");
        Buffer.BlockCopy(frame,0,destination,0,frame.Length);Captures++;
    }
}
internal sealed partial class Sys4CanonicalSession
{
    internal Sys4CanonicalRestoreStoryGuard892? RestoreStoryGuard892{get;private set;}
    internal string? RestoreStorySource907=>RestoreStoryGuard892?.Profile.Source.Name??(RestoreUserStoryPrepared899?Sys4CanonicalStoryRestoreProfile891.SourceName:null);
    internal void InstallNativeRestoreStoryEarly907(Sys4NativeLoadPreparation733 preparation)
    {
        if(RestoreStoryGuard892!=null||RestoreUserStoryPrepared899)throw new InvalidOperationException("Story protection cannot replace an existing origin.");
        RestoreStoryGuard892=new Sys4CanonicalRestoreStoryGuard892(this,preparation,true);
        RestoreStoryGuard892.Install907();
    }
    internal void PrepareNativeRestoreStory892(Sys4NativeLoadPreparation733 preparation)
    {
        if(RestoreUserStoryPrepared899||RestoreStoryGuard892?.Prepared==true||
            RestoreStoryGuard892!=null&&!ReferenceEquals(RestoreStoryGuard892.Profile.Preparation,preparation))
            throw new InvalidOperationException("Restored story origin already attached;guard toggling is forbidden.");
        try{RestoreStoryGuard892??=new Sys4CanonicalRestoreStoryGuard892(this,preparation);RestoreStoryGuard892.Prepare();}
        catch{Core.Vm.FaultNativeRestoreConstruction790();throw;}
    }
}
}
