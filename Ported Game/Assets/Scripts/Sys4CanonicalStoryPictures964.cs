#nullable enable
using System;
using System.Linq;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
// Pictures and render targets of a story that no setup plan contains: each one is
// prepared by the authored command that loads or creates it, from the operands of
// that command, and only while such a story runs. Used by a restored session for
// every story, and by a session from the Title for the registered scenes.
internal sealed class Sys4CanonicalStoryPictures964
{
    private readonly Sys4CanonicalSession session;
    internal int Targets{get;private set;}
    internal int Pictures{get;private set;}internal double PictureWorstMilliseconds{get;private set;}
    internal Sys4CanonicalStoryPictures964(Sys4CanonicalSession session,Func<bool> running)
    {
        this.session=session;var vm=session.Core.Vm;
        vm.ManagedInstruction+=(script,i)=>
        {
            if(i.Opcode==0x1F8&&i.ArgumentCount==4&&running())
            {Target(vm.ReadReplayOperand698(i.Argument(0)),vm.ReadReplayOperand698(i.Argument(1)),vm.ReadReplayOperand698(i.Argument(2)),vm.ReadReplayOperand698(i.Argument(3)));return;}
            if(i.Opcode is not (0x1F9 or 0x249)||i.ArgumentCount!=3||!running())return;
            Picture(vm.ReadReplayOperand698(i.Argument(0)),Sys4NativeImagePreparation701.PackKey(vm.ReadReplayOperand698(i.Argument(2))),i.Opcode==0x249);
        };
    }
    // The recipe of Sys4CanonicalMapImages.PrepareLiteralCreations842 for one reached
    // creation: the authored kind, and the kind that 0x223 re-creates it with.
    // Kind 0 has its own on-demand owner. The device keeps its selected target.
    private void Target(int slot,int width,int height,int kind)
    {
        var device=session.Device!;var raster=session.Raster;
        if(kind is not (1 or 2)||(uint)slot>=1000||width<=0||height<=0)return; // the creation command answers
        int queueKind=device.QueueHost.ShaderLevelB614<2?2:1;var kinds=new[]{kind,queueKind}.Distinct().Where(k=>!session.Creator.HasOccurrenceRecipe(slot,width,height,k)).ToArray();
        if(kinds.Length==0)return;
        var selected=raster.RequireSelectedTarget();
        try
        {
            foreach(int k in kinds)
            {
                var physical=session.Keys.Next();session.Creator.PrepareOccurrence32(slot,width,height,k,physical,device.Profile.OpaqueCapability464);
                var token=raster.PreparedTarget(physical);raster.SelectNativeTarget(physical,token);session.Sprite.PrepareSelectedDestinationForSetup(physical,token);
                device.QueueHost.PrepareCreatedDestination(slot,physical);Targets++;
            }
        }
        finally{raster.SelectNativeTarget(selected.Key,selected.Token);}
    }
    private void Picture(int id,uint key,bool divided)
    {
        if(session.Cold.Loader!.HasVariant(id,key,divided))return;
        long began=System.Diagnostics.Stopwatch.GetTimestamp();
        if(session.SceneSafety964 is{Active:true} safety)safety.Picture(id,key,divided);else{session.StoryAhead971?.Join(id);session.Cold.Images!.Prepare(id,key,divided,session.Keys.Next());}
        Pictures++;PictureWorstMilliseconds=Math.Max(PictureWorstMilliseconds,(System.Diagnostics.Stopwatch.GetTimestamp()-began)*1000.0/System.Diagnostics.Stopwatch.Frequency);
    }
}
}
