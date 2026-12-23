#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
// Fail-closed story boundary of a session restored from a property-admitted
// NON-STORY save. Such a session has no text/voice/image guard, so a story
// script may not be supplied to its VM at all: every resolution is refused
// before the prepared cache, the scenario loader and the VFS are consulted.
// Identities come from authored metadata only: the SCINIT event table already
// read by Sys4CanonicalAdvText, and literal writes of the global that SYSTEM4
// calls at its one scheduled-scenario site. Whatever that site requests is also
// refused, so a saved or computed value cannot name an unlisted script.
// Registered scenes keep their earlier, independent admission refusal.
internal sealed class Sys4CanonicalStoryRefusal946
{
    internal sealed class StoryScriptRefused:InvalidOperationException
    {
        internal int Resource{get;}
        internal StoryScriptRefused(int resource,bool scheduled)
            :base("Slot946 refuses story script "+resource+(scheduled?" at the SYSTEM4 scheduled scenario call":"")+": this non-story restore has no story presentation guard."){Resource=resource;}
    }
    private readonly Sys4Vm vm;
    private readonly Sys4CanonicalRegisteredSources registered;
    private readonly HashSet<int> refused;
    private readonly HashSet<int> scheduledSites;
    private readonly Func<int,Sys4ResolvedScript> resolver;
    internal IReadOnlyCollection<int> Refused=>refused;
    internal int Refusals{get;private set;}
    internal uint ScheduledGlobal{get;}
    // False as soon as another owner replaces the guarded resolver.
    internal bool Installed=>vm.ExternalScriptResolver==resolver;
    internal Sys4CanonicalStoryRefusal946(Sys4Vm vm,Sys4CanonicalRegisteredSources registered,Sys4Script system4,
        IReadOnlyCollection<int> eventScenarios,IReadOnlyDictionary<int,Sys4ResolvedScript> closure)
    {
        if(system4==null||eventScenarios==null||closure==null)throw new ArgumentNullException();
        this.vm=vm??throw new ArgumentNullException(nameof(vm));
        this.registered=registered??throw new ArgumentNullException(nameof(registered));
        var inner=vm.ExternalScriptResolver??throw new InvalidOperationException("Story refusal requires the prepared script resolver.");
        var sites=system4.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==3).ToArray();
        if(sites.Length!=1)throw new NotSupportedException("SYSTEM4 no longer authors one scheduled scenario call.");
        uint global=ScheduledGlobal=sites[0].Argument(0).RawValue;
        scheduledSites=new HashSet<int>{sites[0].ByteOffset};
        int[] Literals(Sys4Script script)=>script.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(0).RawValue==global&&i.Argument(1).Type==0)
            .Select(i=>unchecked((int)i.Argument(1).RawValue)).ToArray();
        // The New Game scenario is a literal SYSTEM4 write and must also be an
        // event-table entry; otherwise the table was not read as expected.
        var first=Literals(system4);
        if(first.Length==0||first.Any(id=>!eventScenarios.Contains(id)))
            throw new NotSupportedException("The event table does not contain SYSTEM4's own scheduled scenario.");
        refused=new HashSet<int>(eventScenarios);
        foreach(var source in closure.Values)refused.UnionWith(Literals(source.Script));
        resolver=id=>{Demand(id);return inner(id);};
        vm.ExternalScriptResolver=resolver;
    }
    // Also used by the restore preparation, whose callback and saved-source
    // calls read their sources without the VM's resolver.
    internal void Demand(int resource)
    {
        registered.DemandNumeric(resource); // The registered-scene refusal keeps its own reason.
        bool scheduled=vm.ReplayActiveScript698==0&&scheduledSites.Contains(vm.NativeSavedInstructionByte716);
        if(!scheduled&&!refused.Contains(resource))return;
        Refusals++;throw new StoryScriptRefused(resource,scheduled);
    }
}
internal sealed partial class Sys4CanonicalSession
{
    internal Sys4CanonicalStoryRefusal946? StoryRefusal946{get;private set;}
    private void InstallStoryRefusal946(Sys4NativeLoadPreparation733 preparation)
    {
        if(StoryRefusal946!=null||RestoreStoryGuard892!=null||RestoreUserStoryPrepared899||!RestoreTextPrepared820||Adv==null||!ReferenceEquals(preparation.Candidate,Core.Vm))
            throw new InvalidOperationException("Story refusal requires one fresh prepared non-story restore.");
        StoryRefusal946=new Sys4CanonicalStoryRefusal946(Core.Vm,preparation.RegisteredAdmission820,seams.System4,Adv.EventScenarios946,Closure);
        preparation.BindStoryRefusal946(StoryRefusal946);
    }
}
}
