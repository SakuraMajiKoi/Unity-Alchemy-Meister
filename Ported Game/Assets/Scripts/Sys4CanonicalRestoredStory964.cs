#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
// The story owner of a restored session, attached to every one of them: the same
// presentation as in a session from the Title. Every event scenario of the SCINIT
// table and every registered scene is prepared by the ordinary load boundary
// (Sys4CanonicalAdvText) when it is called; its pictures and render targets wait
// for the authored command that loads or creates them. Any other script that the
// load did not prepare keeps the technical refusal of the ordinary resolver.
internal sealed class Sys4CanonicalRestoredStory964
{
    private readonly Sys4CanonicalSession session;private readonly Sys4Vm vm;private readonly Action<Sys4Script> prepareMusic;
    private readonly Dictionary<int,Sys4ResolvedScript> admitted=new Dictionary<int,Sys4ResolvedScript>();
    private readonly Sys4CanonicalStoryPictures964 pictures;
    private int preparing=-1;
    internal IReadOnlyCollection<int> Admitted=>admitted.Keys;
    internal int Targets=>pictures.Targets;internal int Pictures=>pictures.Pictures;internal double PictureWorstMilliseconds=>pictures.PictureWorstMilliseconds;
    internal double PreparationWorstMilliseconds{get;private set;}internal Sys4CanonicalAdvText.ScenarioLoad? LastLoad972{get;private set;} // diagnostics
    // The scenario or anything it called is running.
    internal bool Running=>admitted.Count!=0&&vm.TryFindActiveScriptId(admitted.ContainsKey,out _);
    internal Sys4CanonicalRestoredStory964(Sys4CanonicalSession session,Sys4CanonicalRegisteredSources registered,Action<Sys4Script> prepareMusic)
    {
        this.session=session??throw new ArgumentNullException(nameof(session));this.prepareMusic=prepareMusic??throw new ArgumentNullException(nameof(prepareMusic));vm=session.Core.Vm;
        if(registered==null)throw new ArgumentNullException(nameof(registered));
        if(vm.FrameCount!=0||session.RestoreStoryGuard892!=null||session.Adv==null||session.Cold.Images==null||session.Cold.Loader==null)
            throw new InvalidOperationException("Story presentation requires a fresh restored session.");
        var inner=vm.ExternalScriptResolver??throw new InvalidOperationException("Story presentation requires the prepared script resolver.");
        vm.ExternalScriptResolver=id=>{registered.DemandNumeric(id);return session.Adv.EventScenarios946.Contains(id)||registered.IsRegistered(id)?Admit(id):inner(id);};
        pictures=new Sys4CanonicalStoryPictures964(session,()=>Running);session.Adv.IndexScriptsAhead964();
        // Like the original, the glyphs of a line are asked for when the line is shown, not for the whole story at its call.
        vm.ManagedInstruction+=(script,i)=>{if(i.Opcode is 0x6E or 0x196&&Running)session.Adv!.PrepareShown964(script,i);};
    }
    // 965: the save was made inside this story. It is already loaded and continues at its saved
    // place, so its next music is the one behind that place.
    internal void AdmitSaved965(int id,int place)
    {
        if(vm.FrameCount!=0||admitted.Count!=0||vm.NativeSavedSource716(1) is not {} saved||saved.NumericId!=id)
            throw new InvalidOperationException("The saved story belongs to the first frame of its own load.");
        Admit(id,false);session.RestoredMusic964!.PrepareSavedStory965(saved.Script,place);session.VoiceAhead968?.PrepareStory(saved.Script,place);
        if(!Running)throw new InvalidOperationException("The saved story is not the active source of its load.");
    }
    private Sys4ResolvedScript Admit(int id,bool music=true)
    {
        if(admitted.TryGetValue(id,out var known))return known;
        long began=System.Diagnostics.Stopwatch.GetTimestamp();Sys4ResolvedScript? source;Sys4CanonicalAdvText.ScenarioLoad? load;
        preparing=id;try{source=session.Adv!.PrepareRestoredStory964(id,this,out load);}finally{preparing=-1;}
        if(source==null||load==null)throw new NotSupportedException("Story script "+id+" could not be prepared.");
        admitted.Add(id,source);LastLoad972=load;
        if(music)foreach(int part in load.Added.Append(id).Distinct())prepareMusic(session.Closure[part].Script);
        PreparationWorstMilliseconds=Math.Max(PreparationWorstMilliseconds,(System.Diagnostics.Stopwatch.GetTimestamp()-began)*1000.0/System.Diagnostics.Stopwatch.Frequency);
        return source;
    }
    internal void DemandPreparation(Sys4Vm owner,int id)
    {if(!ReferenceEquals(owner,vm)||preparing!=id)throw new InvalidOperationException("Restored story preparation lacks its call.");}
}
internal sealed partial class Sys4CanonicalSession
{
    internal Sys4CanonicalRestoredStory964? RestoredStory964{get;private set;}
    internal Sys4CanonicalSceneSafety964? SceneSafety964{get;private set;} // Null: the player's filter is off.
    // After the saved callback and source prefix, before the first frame.
    internal void AttachRestoredStory964(Sys4NativeLoadPreparation733 preparation,bool sceneSafety,Action<Sys4Script> prepareMusic)
    {
        if(RestoredStory964!=null||!ReferenceEquals(preparation.Candidate,Core.Vm))throw new InvalidOperationException("Story presentation belongs to one restore.");
        if(sceneSafety)SceneSafety964=new Sys4CanonicalSceneSafety964(this,preparation.RegisteredAdmission820);
        RestoredStory964=new Sys4CanonicalRestoredStory964(this,preparation.RegisteredAdmission820,prepareMusic);
    }
}
}
