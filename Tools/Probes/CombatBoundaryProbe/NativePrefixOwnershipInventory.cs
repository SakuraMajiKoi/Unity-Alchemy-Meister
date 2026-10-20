using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Numeric ownership research only. Existing VM resolves its witnessed replay;
// this observer records metadata/hashes, never text, images, audio or preferences.
internal static class NativePrefixOwnershipInventory
{
    private static bool Source(uint op)=>op is 0x1f8 or 0x1f9 or 0x1fa or 0x207 or 0x208 or 0x209 or 0x20b or 0x216 or 0x236 or 0x249;
    private static bool Font(uint op)=>op is 0x75 or 0x76 or 0x77 or 0x78 or 0x1a5 or 0x2bd or 0x2db or 0x2dc or 0x2dd or 0x2de;
    private static bool Text(uint op)=>op is 0x204 or 0x205 or 0x23b or 0x2da;
    private static bool Manager(uint op)=>op is 0x1f4 or 0x1f5 or 0x20c or 0x20d or 0x20e or 0x221 or 0x222 or 0x224 or 0x229 or 0x22a or 0x22c or 0x22d or 0x22f;
    private static string Digest(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes));
    private static string StringDigest(string value)=>Digest(Encoding.UTF8.GetBytes(value));
    private static object FontSnapshot(Sys4Vm vm)=>new{
        vm.TextState.FontSize,vm.TextState.FontWeight,vm.TextState.NativeField55C,vm.TextState.NativeField313D0,
        vm.TextState.LayoutFirst,vm.TextState.LayoutSecond,vm.TextState.PrimaryColorBgr,vm.TextState.SecondaryColorBgr,
        faceSha256=StringDigest(vm.TextState.FontFace),faceLength=vm.TextState.FontFace.Length,
        vm.FontCatalogReadCount,vm.FontIndexQueryCount,catalogCount=vm.FontCatalog.Count};
    internal static void Run(IReadOnlyVfs vfs,string output,int? instructionLimitPerFrame=null)
    {
        var events=new List<object>();var sourceEvents=0;var fontEvents=0;var textEvents=0;var managerEvents=0;
        var scripts=new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        var nameField=typeof(Sys4Vm).GetField("_activeScriptName",BindingFlags.Instance|BindingFlags.NonPublic)!;
        var rootSources=new Dictionary<string,byte[]>{{"GAMESTART.BIN",vfs.ReadAllBytes("GAMESTART.BIN")},{"SYSTEM4.BIN",vfs.ReadAllBytes("SYSTEM4.BIN")}};
        bool ExactInstruction(byte[] bytes,Sys4Instruction instruction)
        {
            var at=instruction.ByteOffset;if(at<60||at>bytes.Length-4-8*instruction.ArgumentCount||Sys4Header.ReadU32(bytes,at)!=instruction.Opcode)return false;
            for(var index=0;index<instruction.ArgumentCount;index++)
                if(Sys4Header.ReadU32(bytes,at+4+8*index)!=instruction.Arguments[index].Type||Sys4Header.ReadU32(bytes,at+8+8*index)!=instruction.Arguments[index].RawValue)return false;
            return true;
        }

        var session=new GameSession(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true};
        if(instructionLimitPerFrame.HasValue)session.InstructionLimitPerFrame=instructionLimitPerFrame.Value;
        session.PreparedPrologueVmObserver=vm=>{
            vm.BeforeInstruction+=item=>{
                var i=item.Instruction;if(!Source(i.Opcode)&&!Font(i.Opcode)&&!Text(i.Opcode)&&!Manager(i.Opcode))return;
                var name=(string)nameField.GetValue(vm)!;
                //Extracted SYSTEM4 surface bootstrap and GAMESTART both use
                //vm.Start's anonymous root label. Match full numeric instruction
                //against effective bytes; reject missing or ambiguous provenance.
                if(name=="root")
                {
                    var matches=rootSources.Where(p=>ExactInstruction(p.Value,i)).Select(p=>p.Key).ToArray();
                    if(matches.Length!=1)throw new InvalidOperationException("Inventory anonymous root numeric provenance missing/ambiguous at "+i.ByteOffset);
                    name=matches[0];
                }
                scripts.Add(name);
                events.Add(new{boundary="before",script=name,offset=i.ByteOffset,opcode=i.Opcode,item.ExecutedInstructionCount,
                    legacyClockObservationOnly=vm.TimerState.VirtualTimeMilliseconds,
                    divisionEdge=vm.RenderState.TiledSurfaceEdgeLength,
                    arguments=i.Arguments.Select(a=>new{type=a.Type,raw=a.RawValue,integer=MovieEntryReview.Integer(vm,a).Value,
                        floatWord=a.Type==1?unchecked((int)a.RawValue):a.Type==4?BitConverter.SingleToInt32Bits(vm.TryGetGlobalFloat(a.RawValue,out var g)?g:0f):
                            a.Type==10?BitConverter.SingleToInt32Bits(vm.TryGetLocalFloat(a.RawValue,out var l)?l:0f):(int?)null}).ToArray()});
            };
            vm.AfterInstruction+=item=>{
                var i=item.Instruction;
                if(Source(i.Opcode)){
                    sourceEvents++;
                    events.Add(new{boundary="after-source",offset=i.ByteOffset,opcode=i.Opcode,item.ExecutedInstructionCount,
                        //Legacy metadata is inventory evidence, never raw native field adoption.
                        textures=vm.RenderState.Textures.Select(t=>new{t.Id,t.Width,t.Height,t.Kind,t.SourceId,t.ColorKey,t.LoadMode,
                            t.NativeMovieStatus,t.NativeResourceId,t.PersistentAcrossScenarioHandoff}).ToArray()});
                }
                if(Font(i.Opcode)){
                    fontEvents++;events.Add(new{boundary="after-font",offset=i.ByteOffset,opcode=i.Opcode,item.ExecutedInstructionCount,state=FontSnapshot(vm)});
                }
                if(Text(i.Opcode)){
                    textEvents++;var draw=vm.TextState.LastDrawCommand;
                    events.Add(new{boundary="after-text",offset=i.ByteOffset,opcode=i.Opcode,item.ExecutedInstructionCount,state=FontSnapshot(vm),
                        draw=draw==null?null:new{draw.LayerId,draw.X,draw.Y,draw.Numeric,draw.NumericValue,draw.NumericWidth,draw.NumericFlags,
                            textLength=draw.Text.Length,textSha256=StringDigest(draw.Text),faceSha256=StringDigest(draw.FontFace)}});
                }
                if(Manager(i.Opcode)){
                    managerEvents++;events.Add(new{boundary="after-manager",offset=i.ByteOffset,opcode=i.Opcode,item.ExecutedInstructionCount,
                        vm.RenderState.CurrentRenderTargetId,vm.RenderState.LastClearedRenderTargetId,
                        vm.NativeHostField635D8,vm.NativeHostFlagsA5198,vm.TransitionState.NativeField55DFC,
                        vm.TransitionState.NativeField55E04,vm.TransitionState.NativeField55E08,vm.TransitionState.NativeField55E0C});
                }
            };
        };
        WorkspaceSaveService.LoadQuick(session,vfs);var vm=session.Prologue!.Vm;
        if(session.RecordedInputs.Count!=142371||vm.RandomState!=2888055511)throw new InvalidOperationException("Ownership inventory saved boundary changed");
        var resources=new List<object>();
        foreach(var id in vm.RenderState.Textures.Where(t=>t.SourceId.HasValue).Select(t=>t.SourceId!.Value).Distinct().OrderBy(x=>x)){
            var entry=vfs.ResolveNumeric(id);var bytes=entry.ReadAllBytes();resources.Add(new{resourceId=id,payloadBytes=bytes.Length,sha256=Digest(bytes)});
        }
        var manifest=new List<object>();
        foreach(var name in scripts){
            if(!name.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Inventory reached unproved non-BIN root identity");
            manifest.Add(new{script=name,sha256=Digest(vfs.ReadAllBytes(name))});
        }
        var packet=JsonSerializer.SerializeToUtf8Bytes(new{
            status="INVENTORIED",inputs=session.RecordedInputs.Count,rng=vm.RandomState,instructionLimitPerFrame=session.InstructionLimitPerFrame,
            sourceEvents,fontEvents,textEvents,managerEvents,eventCount=events.Count,
            scripts=manifest,resources,events,
            finalSources=vm.RenderState.Textures.Select(t=>new{t.Id,t.Width,t.Height,t.Kind,t.SourceId,t.ColorKey,t.LoadMode,t.NativeMovieStatus,t.NativeResourceId}).ToArray(),
            finalFont=FontSnapshot(vm),
            scope="Reached saved-prefix source/font/text/manager metadata and payload hashes only. Legacy clock and source metadata are observations, not native ownership, pixel contents, timing or boundary reconstruction. No original code execution, unknown text/image/audio viewing, installed preference access, production factory/save/native-video/gameplay acceptance."});
        File.WriteAllBytes(Path.Combine(output,"native-prefix-ownership-inventory.json"),packet);
        File.WriteAllText(Path.Combine(output,"native-prefix-ownership-summary.json"),JsonSerializer.Serialize(new{
            status="PASS",inputs=session.RecordedInputs.Count,rng=vm.RandomState,sourceEvents,fontEvents,textEvents,managerEvents,
            scripts=manifest.Count,resources=resources.Count,finalSources=vm.RenderState.Textures.Count,eventCount=events.Count,
            inventorySha256=Digest(packet),scope="Numeric/hash-only saved-prefix research; no native boundary adoption."}));
    }
}
