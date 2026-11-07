from pathlib import Path
r=Path.cwd()
def change(path,old,new):
 p=r/path;s=p.read_text(encoding='utf-8');assert s.count(old)==1,(path,old);p.write_text(s.replace(old,new),encoding='utf-8')
path='Ported Game/Assets/Scripts/Sys4CanonicalRegisteredSources.cs'
change(path,'private Sys4CanonicalRegisteredSources() { }','''private IReadOnlyVfs sourceVfs698=null!;
    private Sys4CanonicalRegisteredSources() { }
    internal Sys4ResolvedScript ReadFirstReplay698(int id,Sys4Vm vm,Sys4CanonicalReplayPlayback698 origin,Sys4CanonicalScriptIdentityCatalog? identities)
    {
        if(id!=Sys4ReplayPlaybackPolicy698.FirstScene||!registered.Contains(id)||!origin.Owns(vm)||vm.ReplayActiveScript698!=17717)
            throw new AdmissionFailure("Replay source capability refused before source resolution");
        var entry=sourceVfs698.ResolveNumeric(id);var bytes=entry.ReadAllBytes();
        using(var hash=System.Security.Cryptography.SHA256.Create())
            if(BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-","")!="AF9E7BB1C00A443360E7AA1DECEEB44F033E1050D6BF383AE5B7220202D79BB0")
                throw new AdmissionFailure("Replay first-scene control metadata identity differs from verified capability");
        var script=Sys4ScriptParser.Parse(bytes);identities?.Record(script,id,entry,bytes);return new Sys4ResolvedScript(id,entry.LogicalId,script);
    }''')
change(path,'var result=new Sys4CanonicalRegisteredSources();','var result=new Sys4CanonicalRegisteredSources(){sourceVfs698=vfs};')
path='Ported Game/Assets/Scripts/Sys4PreparedCachedImageLoader.cs'
change(path,'    internal Sys4PreparedCachedImageLoader(Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedRecordRasterHost host)','''    internal void PrepareOpaqueVariant698(int id,uint key,int width,int height,string headerSha,Sys4PreparedRecordRasterHost.PreparedSourcePayload black)
    {
        RequirePreparationHost(host);host.RequirePayload(black);
        if(width<=0||height<=0||black.Token.Width!=width||black.Token.Height!=height||headerSha.Length!=64)throw new InvalidOperationException("Opaque source requires explicit bounded geometry");
        if(!images.TryGetValue(id,out var image)){image=new Image(width,height,"quarantined-header:"+headerSha){Quarantined693=true};images.Add(id,image);}
        if(image.Width!=width||image.Height!=height)throw new InvalidOperationException("Opaque source geometry differs from cached source");
        if(!image.Variants.ContainsKey((key,false)))image.Variants.Add((key,false),black);
    }
    internal Sys4PreparedCachedImageLoader(Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedRecordRasterHost host)''')
path='Ported Game/Assets/Scripts/Sys4CanonicalGallery693.cs'
change(path,' internal void CompleteAtTitle()',''' internal void PrepareOpaqueSource698(int id,uint key)
 {
  if(loader.HasVariant(id,key,false))return;
  var fact=Sys4CollectionHeader693.Read(vfs,id,_=>true);
  loader.PrepareOpaqueVariant698(id,key,fact.Width,fact.Height,fact.HeaderSha256,Black(fact.Width,fact.Height));
 }
 internal void CompleteAtTitle()''')
path='Ported Game/Assets/Scripts/Sys4NativeAdvText.cs';p=r/path;s=p.read_text(encoding='utf-8');assert s.count('ReadString(script,instruction.Argument(')==5
s=s.replace('ReadString(script,instruction.Argument(1),out error)','ReadNativePresentation698(script,instruction.Argument(1),out error)').replace('ReadString(script,instruction.Argument(2),out error)','ReadNativePresentation698(script,instruction.Argument(2),out error,ruby:true)');p.write_text(s,encoding='utf-8')
change('Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','var text = ReadString(script, instruction.Argument(3), out error);','var text = ReadNativePresentation698(script, instruction.Argument(3), out error);')
change('Ported Game/Assets/Scripts/Sys4CanonicalDevelopmentTiming.cs','internal bool PrepareReplay696{get;set;}','internal bool PrepareReplay696{get;set;}\n    internal bool PrepareReplayPlayback698{get;set;}')
path='Ported Game/Assets/Scripts/Sys4CanonicalSession.cs'
change(path,'internal bool PrepareGallery693;internal bool PrepareReplay696;','internal bool PrepareGallery693;internal bool PrepareReplay696;internal bool PrepareReplayPlayback698;')
change(path,'internal Action<int>? ScriptAdmission;','internal Sys4CanonicalRegisteredSources? RegisteredAdmission698;\n        internal Action<int>? ScriptAdmission;')
change(path,'internal Sys4CanonicalReplay696? Replay696{get;private set;}','''internal Sys4CanonicalReplay696? Replay696{get;private set;}
    internal Sys4CanonicalReplayPlayback698? ReplayPlayback698{get;private set;}
    internal Sys4CanonicalScriptIdentityCatalog? ScriptIdentities698=>seams.ScriptIdentities;''')
change(path,'if(o.PrepareReplay696)Sys4CanonicalRoomPreparation689.AddReplayText696(Closure,partyPlan!);','if(o.PrepareReplay696)Sys4CanonicalRoomPreparation689.AddReplayText696(Closure,partyPlan!);\n            if(o.PrepareReplayPlayback698)partyPlan!.UiStrings.Add(Sys4Vm.ReplayOpaqueText698);')
change(path,'        }\n    }\n\n    // Step 8, after', '''        }
        if(o.PrepareReplayPlayback698)
        {
            Require(o.PrepareReplay696&&Adv!=null&&s.RegisteredAdmission698!=null,"Guarded Replay requires complete canonical owners");
            Direct?.PrepareStrings(new[]{Sys4Vm.ReplayOpaqueText698});
            ReplayPlayback698=new Sys4CanonicalReplayPlayback698(this,s.RegisteredAdmission698!);
        }
    }

    // Step 8, after''')
path='Ported Game/Assets/Scripts/Sys4CanonicalBootstrapClient.cs'
change(path,'ScriptAdmission=RegisteredSources==null?null:RegisteredSources.DemandNumeric,','RegisteredAdmission698=RegisteredSources,ScriptAdmission=RegisteredSources==null?null:RegisteredSources.DemandNumeric,')
change(path,'PrepareReplay696=host.Development?.PrepareReplay696==true,','PrepareReplay696=host.Development?.PrepareReplay696==true,PrepareReplayPlayback698=host.Development?.PrepareReplayPlayback698==true,')
change('Ported Game/Assets/Scripts/Sys4CanonicalUnityBootstrap.cs','if(client.Prepared.Appendix691?.TryCapture(bytes)==true)return;','if(client.Prepared.ReplayPlayback698?.TryCapture(bytes)==true)return;\n            if(client.Prepared.Appendix691?.TryCapture(bytes)==true)return;')
path='Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs'
change(path,'private static CanonicalReplay697? replay697;','private static bool replayPlayback698;private static CanonicalReplay698? replay698;\n    private static CanonicalReplay697? replay697;')
change(path,'replayDevelopment696=Array.IndexOf(args,"--canonical-replay696")>=0;','replayDevelopment696=Array.IndexOf(args,"--canonical-replay696")>=0;\n        replayPlayback698=Array.IndexOf(args,"--canonical-replay-playback698")>=0;\n        if(replayPlayback698&&!replayDevelopment696)throw new ArgumentException("Guarded playback requires Replay profile");')
change(path,'and not "replaynavigation")','and not "replaynavigation" and not "replayentry")')
change(path,'PrepareReplay696=replayDevelopment696},','PrepareReplay696=replayDevelopment696,PrepareReplayPlayback698=replayPlayback698},')
change(path,'        if((roomTest689=="replayshell"||roomTest689=="replaynavigation")','''        if(roomTest689=="replayentry"&&!replayPlayback698)throw new InvalidOperationException("Replay entry diagnostic requires producer quarantine");
        if(roomTest689=="replayentry"&&(replay698!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(replay698==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");replay698=new CanonicalReplay698(client,s=>staged=s,()=>prepared.Presenter.Publication.PublishedFrames,device,message=>UnityEngine.Debug.Log(message));}
            replay698.Observe(trace);
            if(replay698.Completed){if(reportDirectory.Length!=0)WriteEvents("replay698-events.txt",replay698.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_REPLAY698_READY; local ROOM input; no protected exports");}
            return;
        }
        if((roomTest689=="replayshell"||roomTest689=="replaynavigation")''')
print('PASS prepared explicit698 canonical presentation capability')
