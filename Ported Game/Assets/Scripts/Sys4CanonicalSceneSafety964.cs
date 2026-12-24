#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
// The player's own optional filter (--registered-scene-safety, default off) in a
// canonical session. While a registered scene runs, its messages are opaque IDs,
// its voices are mute, its pictures are black (from their headers) and the output
// is black. Control flow, choices, flags, unlocks and saves are not touched, and
// nothing outside a registered scene changes.
internal sealed class Sys4CanonicalSceneSafety964
{
    internal const string Flag="--registered-scene-safety";
    internal static bool Read(string[] args)=>Array.IndexOf(args,Flag)>=0;
    private readonly Sys4CanonicalSession session;private readonly Sys4Vm vm;private readonly Sys4CanonicalRegisteredSources registered;
    private readonly Dictionary<(int,int,int),Sys4PreparedRecordRasterHost.PreparedSourcePayload> blacks=new Dictionary<(int,int,int),Sys4PreparedRecordRasterHost.PreparedSourcePayload>();
    private readonly HashSet<(int,int)> registeredBlacks=new HashSet<(int,int)>();
    internal bool Active=>vm.TryFindActiveScriptId(registered.IsRegistered,out _);
    internal Sys4CanonicalSceneSafety964(Sys4CanonicalSession session,Sys4CanonicalRegisteredSources registered)
    {
        this.session=session;this.registered=registered;vm=session.Core.Vm;
        var text=vm.OpaqueNativePresentation698;var voice=vm.SuppressVoiceForExternalCallPredicate;var records=session.Host.SuppressPhysicalRecords691;
        vm.OpaqueNativePresentation698=()=>Active||text?.Invoke()==true;
        vm.SuppressVoiceForExternalCallPredicate=id=>registered.IsRegistered(id)||voice?.Invoke(id)==true;
        session.Host.SuppressPhysicalRecords691=()=>Active||records?.Invoke()==true;
        session.Direct?.PrepareStrings(new[]{Sys4Vm.ReplayOpaqueText698});
        if(session.Adv!=null)session.Adv.SceneSafety964=this;
    }
    internal bool TryCapture(byte[] frame)
    {
        if(!Active)return false;
        for(int n=0;n<frame.Length;n++)frame[n]=(byte)(n%4==3?255:0);return true;
    }
    // The header alone; no pixel section is read.
    internal void Picture(int id,uint key,bool divided)
    {
        if(session.Cold.Loader!.HasVariant(id,key,divided))return;
        var fact=Sys4CollectionHeader693.Read(session.Vfs,id,_=>true);int edge=divided?session.Cold.Images!.Division:Math.Max(fact.Width,fact.Height);
        if(!blacks.TryGetValue((fact.Width,fact.Height,edge),out var black))
        {
            var physical=session.Keys.Next();var pixels=new byte[checked(fact.Width*fact.Height*4)];for(int n=3;n<pixels.Length;n+=4)pixels[n]=255;
            session.Raster.PrepareSource(physical,fact.Width,fact.Height,edge,pixels);black=session.Host.PrepareSourcePayload(physical,session.Raster.PreparedSource(physical),edge);
            if(registeredBlacks.Add((fact.Width,fact.Height)))session.Host.PrepareBlackPayload693(fact.Width,fact.Height,black);
            blacks.Add((fact.Width,fact.Height,edge),black);
        }
        session.Cold.Loader.PrepareOpaqueVariant698(id,key,fact.Width,fact.Height,fact.HeaderSha256,black,divided);
    }
}
}
