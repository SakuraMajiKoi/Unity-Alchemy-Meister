"""Create exclusive740 test stages; no build/player launch."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def create(p,s):
    with p.open('x',encoding='utf-8') as f:f.write(s)
s=(ROOT/'Tools/Probes/CombatBoundaryProbe/NativeCallerSound739Tests.cs').read_text().replace('NativeCallerSound739Tests','NativePreparedSound740Tests').replace('Caller739:','Prepared740:').replace('caller-sound739.json','prepared-sound740.json').replace('PASS caller-sound739:','PASS prepared-sound740:')
anchor='            Sys4NativeLoadSoundCoherence739.Require(vm,sound,input);checks++;'
addition='''
            const int Budget=64*1024*1024;
            var dat=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE05.DAT"));
            int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
            var prepared=Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,Arity,Budget,Budget);
            Sys4NativeLoadSoundCoherence739.RequirePrepared740(vm,sound,prepared);checks++;
            Refuse(()=>Sys4NativeLoadSoundCoherence739.RequirePrepared740(prepared.Candidate,sound,prepared),"caller cannot be candidate");
            foreach(string changedKey in new[]{"Volume0","Volume1","Volume2","Volume3","Music","SE","Voice"})
            {
                // Synthetic INI preserves all known Sound keys, replacing one
                // value. Never write the original or claim this is native data.
                string[] keys={"Sound","Music","SE","Voice","Movie","Volume0","Volume1","Volume2","Volume3","Volume4","MusicFadeOnVoicePlaying","MusicFadeOnVoicePlayingVolume","UseDirectSound","UseDirectSoundEmuration","DirectSoundCooperativeLevel"};
                var text=new StringBuilder("[sound]\\r\\n");
                foreach(string key in keys)if(input.TryRead(key,out int value))
                    text.Append(key).Append('=').Append(key==changedKey?(key=="SE"||key=="Voice"?0:value+1):value).Append("\\r\\n");
                var changed=Sys4NativeLoadPreparation733.Prepare(vfs,dat,Encoding.ASCII.GetBytes(text.ToString()),Arity,Budget,Budget);
                int master=sound.Protocol.Master530;long frames=vm.FrameCount;
                Refuse(()=>Sys4NativeLoadSoundCoherence739.RequirePrepared740(vm,sound,changed),"different privately parsed input "+changedKey);
                Check(!changed.StoredSoundAttempted738&&!changed.PrefixAttempted&&changed.Candidate.NativeInitializationInstructions718==0&&
                    sound.Protocol.Master530==master&&vm.FrameCount==frames,"mismatch before candidate setup/execution or caller mutation");
            }
'''
assert s.count(anchor)==3
s=s.replace(anchor,anchor+addition,1)
s=s.replace('Both original input canonical SoundSeam boot-before-facade and changed master/all12category/paired/enable/selector refusals.','Both original caller profiles and actual private preparations, seven different parsed settings each refused before private devices; retained caller SoundSeam and changed gain/enable/selector checks.')
create(ROOT/'Tools/Probes/CombatBoundaryProbe/NativePreparedSound740Tests.cs',s)
s=(ROOT/'Tools/Automation/Run-CallerSound739.py').read_text().replace("ROOT/'Tools/Artifacts/Save739'","ROOT/'Tools/Artifacts/Save740'").replace("[('caller739'","[('prepared740','--native-prepared-sound740'),('caller739'").replace('frozen739','frozen740')
create(ROOT/'Tools/Automation/Run-PreparedSound740.py',s)
s=(ROOT/'Tools/Automation/Test-TitleLoad739.py').read_text()
s=s.replace("if 'CANONICAL_TITLE_LOAD739_CALLER_COHERENT", "if 'CANONICAL_TITLE_LOAD740_PREPARED_SOUND_COHERENT beforePrivateDevices=True guarded=True shippingLoad=False' not in log or 'CANONICAL_TITLE_LOAD739_CALLER_COHERENT")
create(ROOT/'Tools/Automation/Test-TitleLoad740.py',s)
create(ROOT/'Tools/Automation/Ledger-Save740.py',(ROOT/'Tools/Automation/Ledger-Save739.py').read_text().replace('739','740'))
print('Created exclusive740 tests/runners; no execution.')
