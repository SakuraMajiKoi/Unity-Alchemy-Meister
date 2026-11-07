"""Separate manual presentation from guarded agent preparation; preserve699."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/Room700';a.mkdir()
changed=[]
def change(name,old,new):
 p=r/name;s=p.read_text(encoding='utf-8');assert s.count(old)==1,(name,old[:90])
 q=a/'Before'/name
 if not q.exists():q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
 p.write_text(s.replace(old,new),encoding='utf-8');changed.append(name)
p='Ported Game/Assets/Scripts/'
change(p+'Sys4CanonicalDevelopmentTiming.cs','internal bool PrepareReplayPlayback698{get;set;}','internal bool PrepareReplayPlayback698{get;set;}\n    internal bool UserRoomPresentation700{get;set;}')
change(p+'Sys4CanonicalBootstrapClient.cs','PrepareReplayPlayback698=host.Development?.PrepareReplayPlayback698==true,','PrepareReplayPlayback698=host.Development?.PrepareReplayPlayback698==true,UserRoomPresentation700=host.Development?.UserRoomPresentation700==true,')
change(p+'Sys4CanonicalFieldDevelopment.cs','private static bool replayPlayback698;','private static bool userRoomPresentation700;private static bool replayPlayback698;')
change(p+'Sys4CanonicalFieldDevelopment.cs','if(Array.IndexOf(args,"--canonical-field-development")<0)return;','if(Array.IndexOf(args,"--canonical-field-development")<0)return;\n        userRoomPresentation700=Sys4UserRoomPresentation700.Read(args);')
change(p+'Sys4CanonicalFieldDevelopment.cs','PrepareReplayPlayback698=replayPlayback698},','PrepareReplayPlayback698=replayPlayback698,UserRoomPresentation700=userRoomPresentation700},')
change(p+'Sys4CanonicalSession.cs','internal bool PrepareGallery693;internal bool PrepareReplay696;internal bool PrepareReplayPlayback698;','internal bool PrepareGallery693;internal bool PrepareReplay696;internal bool PrepareReplayPlayback698;\n        internal bool UserRoomPresentation700;')
change(p+'Sys4CanonicalSession.cs','ExcludedPixelSource693=gallerySources693==null?null:gallerySources693.IsProtected,','ExcludedPixelSource693=o.UserRoomPresentation700||gallerySources693==null?null:gallerySources693.IsProtected,')
change(p+'Sys4CanonicalSession.cs','cold.Loader!.RequireNoPreparedProtected693(gallery693!.IsProtected);cold.Images!.ExcludedPixelSource693=gallery693.IsProtected;','if(!o.UserRoomPresentation700){cold.Loader!.RequireNoPreparedProtected693(gallery693!.IsProtected);cold.Images!.ExcludedPixelSource693=gallery693.IsProtected;}')
change(p+'Sys4CanonicalSession.cs','Host,keys,s.Vfs,PrepareImage!);','Host,keys,s.Vfs,PrepareImage!,!o.UserRoomPresentation700);')
change(p+'Sys4CanonicalSession.cs','Script,Host,Gallery693);','Script,Host,Gallery693,!o.UserRoomPresentation700);')
change(p+'Sys4CanonicalSession.cs','if(o.PrepareAppendix691)\n            {','if(o.PrepareAppendix691&&!o.UserRoomPresentation700)\n            {')
change(p+'Sys4CanonicalSession.cs','ReplayPlayback698=new Sys4CanonicalReplayPlayback698(this,s.RegisteredAdmission698!);','ReplayPlayback698=new Sys4CanonicalReplayPlayback698(this,s.RegisteredAdmission698!,o.UserRoomPresentation700);')
change(p+'Sys4CanonicalSession.cs','    // Step 8, after the host\'s own instruction observers','    // Step 8, after the host\'s own instruction observers') if False else None
# Place the user-only reached-image preparation hook after all owners exist.
change(p+'Sys4CanonicalSession.cs','ReplayPlayback698=new Sys4CanonicalReplayPlayback698(this,s.RegisteredAdmission698!,o.UserRoomPresentation700);','''ReplayPlayback698=new Sys4CanonicalReplayPlayback698(this,s.RegisteredAdmission698!,o.UserRoomPresentation700);
            if(o.UserRoomPresentation700)
                vm.ManagedInstruction+=(script,i)=>{
                    if(i.Opcode!=0x1F9)return;
                    var id=vm.ReadReplayOperand698(i.Argument(0));var key=unchecked((uint)vm.ReadReplayOperand698(i.Argument(2)));
                    if(!cold.Loader!.HasVariant(id,key,false))PrepareKeyedImage!(id,key);
                };''')
change(p+'Sys4CanonicalGallery693.cs','private readonly Func<int,bool,Sys4NativeImageRgba> prepareSafe;','private readonly Func<int,bool,Sys4NativeImageRgba> prepareSafe;private readonly bool quarantine;')
change(p+'Sys4CanonicalGallery693.cs','IReadOnlyVfs vfs,Func<int,bool,Sys4NativeImageRgba> prepareSafe)','IReadOnlyVfs vfs,Func<int,bool,Sys4NativeImageRgba> prepareSafe,bool quarantine=true)')
change(p+'Sys4CanonicalGallery693.cs','this.vm=vm;this.room=room;','this.quarantine=quarantine;this.vm=vm;this.room=room;')
change(p+'Sys4CanonicalGallery693.cs','loader.RequireNoPreparedProtected693(plan.IsProtected);images.ExcludedPixelSource693=plan.IsProtected;','if(quarantine){loader.RequireNoPreparedProtected693(plan.IsProtected);images.ExcludedPixelSource693=plan.IsProtected;}')
change(p+'Sys4CanonicalGallery693.cs','host.BlackenRecord693=id=>Guarded&&','host.BlackenRecord693=id=>quarantine&&Guarded&&')
change(p+'Sys4CanonicalGallery693.cs','id=>id==17716||prior?.Invoke(id)==true','id=>quarantine&&id==17716||prior?.Invoke(id)==true')
change(p+'Sys4CanonicalGallery693.cs',' private void PrepareProtected()\n {',' private void PrepareProtected()\n {\n  if(!quarantine)return;')
change(p+'Sys4CanonicalGallery693.cs','plan.IncludeLive(vm);loader.RequireNoPreparedProtected693(plan.IsProtected);','plan.IncludeLive(vm);if(quarantine)loader.RequireNoPreparedProtected693(plan.IsProtected);')
change(p+'Sys4CanonicalGallery693.cs','if(plan.Presentation695.Contains(id)||plan.Replay696?.IsProtected(id)==true)continue;','if(quarantine&&(plan.Presentation695.Contains(id)||plan.Replay696?.IsProtected(id)==true))continue;')
change(p+'Sys4CanonicalGallery693.cs','if(plan.IsProtected(id))throw','if(quarantine&&plan.IsProtected(id))throw')
change(p+'Sys4CanonicalReplay696.cs','Sys4CanonicalGallery693 prepared)','Sys4CanonicalGallery693 prepared,bool quarantine=true)')
change(p+'Sys4CanonicalReplay696.cs','id=>Guarded&&MustBlacken(id)','id=>quarantine&&Guarded&&MustBlacken(id)')
change(p+'Sys4CanonicalReplay696.cs','id=>id==17717||priorVoice?.Invoke(id)==true','id=>quarantine&&id==17717||priorVoice?.Invoke(id)==true')
change(p+'Sys4CanonicalReplayPlayback698.cs','internal bool Protected=>Policy.Protected;','internal bool UserPresentation700{get;}\n internal bool Quarantine700=>Protected&&!UserPresentation700;\n internal bool Protected=>Policy.Protected;')
change(p+'Sys4CanonicalReplayPlayback698.cs','Sys4CanonicalRegisteredSources admission)','Sys4CanonicalRegisteredSources admission,bool userPresentation700=false)')
change(p+'Sys4CanonicalReplayPlayback698.cs','this.session=session;vm=','UserPresentation700=userPresentation700;this.session=session;vm=')
change(p+'Sys4CanonicalReplayPlayback698.cs','vm.OpaqueNativePresentation698=()=>Protected;','vm.OpaqueNativePresentation698=()=>Quarantine700;')
change(p+'Sys4CanonicalReplayPlayback698.cs','session.Host.SuppressPhysicalRecords691=()=>Protected||','session.Host.SuppressPhysicalRecords691=()=>Quarantine700||')
change(p+'Sys4CanonicalReplayPlayback698.cs','session.Cold.Images.ExcludedPixelSource693=id=>Protected||','session.Cold.Images.ExcludedPixelSource693=id=>Quarantine700||')
change(p+'Sys4CanonicalReplayPlayback698.cs','SourceReads++;return resolved;','SourceReads++;return UserPresentation700?session.Adv!.PrepareReplayForUser700(resolved,this):resolved;')
change(p+'Sys4CanonicalReplayPlayback698.cs','if(i.Opcode==0x1F9)','if(!UserPresentation700&&i.Opcode==0x1F9)')
change(p+'Sys4CanonicalReplayPlayback698.cs','if(!Protected)return false;if(destination.Length','if(!Quarantine700)return false;if(destination.Length')
change(p+'Sys4CanonicalAdvText.cs','    internal Sys4ResolvedScript? PrepareScenario(int id)\n    {','''    internal Sys4ResolvedScript? PrepareScenario(int id)=>PrepareScenarioCore700(id,null,null);
    internal Sys4ResolvedScript PrepareReplayForUser700(Sys4ResolvedScript source,Sys4CanonicalReplayPlayback698 origin)
    {
        if(!origin.UserPresentation700||!origin.Owns(vm)||source.NumericId!=Sys4ReplayPlaybackPolicy698.FirstScene)
            throw new InvalidOperationException("User Replay preparation requires the exact live user-only source capability");
        return PrepareScenarioCore700(source.NumericId,source,origin)!;
    }
    private Sys4ResolvedScript? PrepareScenarioCore700(int id,Sys4ResolvedScript? userSource,Sys4CanonicalReplayPlayback698? userOrigin)
    {''')
change(p+'Sys4CanonicalAdvText.cs','if (!eventScenarios.Contains(id)) return null;','if (userSource==null&&!eventScenarios.Contains(id)) return null;')
change(p+'Sys4CanonicalAdvText.cs','if (ReplaySceneCatalog.Read(vm, _ => true).SelectableEntries.Any(e => e.SceneId == id)) return null;','if (userSource==null&&ReplaySceneCatalog.Read(vm, _ => true).SelectableEntries.Any(e => e.SceneId == id)) return null;')
change(p+'Sys4CanonicalAdvText.cs','sourceGuard.DemandUnregistered(id); // recheck after the hook, before any resolver/decode','''if(userSource==null)sourceGuard.DemandUnregistered(id); // default source admission unchanged
        else if(userOrigin?.UserPresentation700!=true||!userOrigin.Owns(vm))throw new InvalidOperationException("User source capability expired during preparation");''')
change(p+'Sys4CanonicalAdvText.cs','''            sourceGuard.DemandUnregistered(res);
            if (closure.ContainsKey(res) || unparsable.Contains(res) || !IsScript(res)) continue;
            var entry = sourceGuard.ResolveNumeric(res);byte[] parsedBytes; Sys4Script parsed; try { parsedBytes=entry.ReadAllBytes();parsed = Sys4ScriptParser.Parse(parsedBytes); } catch (Sys4FormatException) { unparsable.Add(res); continue; }
            scriptIdentities?.Record(parsed,res,entry,parsedBytes);
            closure.Add(res, new Sys4ResolvedScript(res, entry.LogicalId, parsed)); load.Added.Add(res);''','''            Sys4Script parsed;
            if(res==id&&userSource!=null)
            {
                // Already exact-hash admitted through698. No new registered
                // dependency is resolved; ordinary children retain their guard.
                parsed=userSource.Script;closure[res]=userSource;load.Added.Add(res);
            }
            else
            {
                sourceGuard.DemandUnregistered(res);
                if (closure.ContainsKey(res) || unparsable.Contains(res) || !IsScript(res)) continue;
                var entry = sourceGuard.ResolveNumeric(res);byte[] parsedBytes; try { parsedBytes=entry.ReadAllBytes();parsed = Sys4ScriptParser.Parse(parsedBytes); } catch (Sys4FormatException) { unparsable.Add(res); continue; }
                scriptIdentities?.Record(parsed,res,entry,parsedBytes);
                closure.Add(res, new Sys4ResolvedScript(res, entry.LogicalId, parsed)); load.Added.Add(res);
            }''')
(a/'changed-paths.json').write_text(json.dumps(sorted(set(changed)),indent=2),encoding='utf-8')
print('Prepared700 owner changes',len(set(changed)))
