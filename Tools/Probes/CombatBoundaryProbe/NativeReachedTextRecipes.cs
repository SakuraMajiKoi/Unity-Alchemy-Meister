using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Unknown original strings remain in memory only. Artifacts expose counts/hashes.
internal static class NativeReachedTextRecipes
{
    internal sealed record Captured(Dictionary<long,Sys4TextDrawCommand> Draws,List<(long At,int First,int Second)> Layouts);
    internal static Captured Capture(string root,IReadOnlyVfs vfs)
    {
        TitleAssetResolver.WorkspaceRoot=root;var draws=new Dictionary<long,Sys4TextDrawCommand>();var layouts=new List<(long,int,int)>();
        var session=new GameSession(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true};
        session.PreparedPrologueVmObserver=vm=>{
            vm.BeforeInstruction+=item=>{if(item.Instruction.Opcode==0x1a4)layouts.Add((draws.Count,MovieEntryReview.Integer(vm,item.Instruction.Arguments[0]).Value??throw new InvalidOperationException("Unresolved layout first"),MovieEntryReview.Integer(vm,item.Instruction.Arguments[1]).Value??throw new InvalidOperationException("Unresolved layout second")));};
            vm.AfterInstruction+=item=>{if(item.Instruction.Opcode is 0x204 or 0x205)draws.Add(item.ExecutedInstructionCount,vm.TextState.LastDrawCommand??throw new InvalidOperationException("Reached direct draw absent"));};
        };
        WorkspaceSaveService.LoadQuick(session,vfs);if(session.RecordedInputs.Count!=142371||session.Prologue!.Vm.RandomState!=2888055511||draws.Count!=345)throw new InvalidOperationException("Reached text replay boundary differs");
        return new Captured(draws,layouts);
    }
    internal static void Run(string workspace,string destination)
    {
        var root=Path.GetFullPath(workspace);var output=Path.GetFullPath(destination);
        if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||Directory.Exists(output))throw new ArgumentException("Fresh workspace text evidence required");Directory.CreateDirectory(output);TitleAssetResolver.WorkspaceRoot=root;
        var data=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativePrefixOwnership300Targets/repeat-0/native-prefix-ownership-inventory.json"));
        if(Hash(data)!="B560E4DA99FE9EE75F95A9CDD05EAF1B222E03839022ADC542260D09FBCB6736")throw new InvalidOperationException("Reached inventory changed");
        using var inventory=JsonDocument.Parse(data);var events=inventory.RootElement.GetProperty("events").EnumerateArray().ToArray();
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));var captured=new Dictionary<long,Sys4TextDrawCommand>();
        var session=new GameSession(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true};
        session.PreparedPrologueVmObserver=vm=>vm.AfterInstruction+=item=>{if(item.Instruction.Opcode is 0x204 or 0x205)captured.Add(item.ExecutedInstructionCount,vm.TextState.LastDrawCommand??throw new InvalidOperationException("Reached direct draw absent"));};
        WorkspaceSaveService.LoadQuick(session,vfs);if(session.RecordedInputs.Count!=142371||session.Prologue!.Vm.RandomState!=2888055511||captured.Count!=345)throw new InvalidOperationException("Reached text replay boundary differs");
        var prepared=NativeReachedFontPreparation.Prepare(events,"ＭＳ 明朝");var graph=prepared.Graph;var step=0;var node=0;var checks=0;var ordinary=0;var numeric=0;
        var requests=new SortedDictionary<string,(Sys4PreparedNativeFontNode Node,HashSet<uint> Characters)>();var extents=new HashSet<uint>();var ellipses=new HashSet<(int X,int Y)>();
        using var corpus=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach(var item in events){
            var boundary=item.GetProperty("boundary").GetString();var op=item.GetProperty("opcode").GetInt32();
            if(boundary=="after-font"){node=prepared.Steps[step++].Node;continue;}
            if(boundary!="after-text"||op is not (0x204 or 0x205))continue;
            var draw=captured[item.GetProperty("ExecutedInstructionCount").GetInt64()];var expected=item.GetProperty("draw");
            checks++;if(Hash(Encoding.UTF8.GetBytes(draw.Text))!=expected.GetProperty("textSha256").GetString()||draw.Text.Length!=expected.GetProperty("textLength").GetInt32()||draw.LayerId!=expected.GetProperty("LayerId").GetInt32()||draw.X!=expected.GetProperty("X").GetInt32()||draw.Y!=expected.GetProperty("Y").GetInt32())throw new InvalidOperationException("Captured direct draw differs from pinned hash/metadata");
            var font=graph.Node(node);checks++;if(draw.FontSize!=font.Size||draw.FontWeight!=font.Weight||draw.FontFace!=font.Face||font.Aspect!=0)throw new InvalidOperationException("Reached direct font profile mismatch");
            var raw=font.Layout.CopyRecord(0);var key=Hash(raw)+":"+font.Size+":"+font.CatalogIndex+":"+font.CatalogPitch+":"+font.Layout.ReadIntReferenceBox();
            if(!requests.TryGetValue(key,out var request)){request=(font,new HashSet<uint>());requests.Add(key,request);}
            byte[] ansi;
            if(op==0x204){ordinary++;ansi=Sys4TextEncoding.ShiftJis.GetBytes(draw.Text);}
            else{numeric++;ansi=new byte[32];var scratch=new byte[32];var x=draw.X;var length=Sys4NativeNumericText.Format(draw.NumericValue,draw.NumericWidth,unchecked((uint)draw.NumericFlags),0,ref x,ansi,scratch);Array.Resize(ref ansi,length);extents.Add(0x20);extents.Add(0x8140);}
            corpus.AppendData(ansi);
            for(int at=0;at<ansi.Length&&ansi[at]!=0;){var first=ansi[at++];uint character=first;if(first>=0x80&&(first<0xa0||first>0xdf)){if(at==ansi.Length)throw new NotSupportedException("Incomplete reached CP932 glyph");character=((uint)first<<8)|ansi[at++];}
                if(character<=0x20||character==0x7f||character==0x8140){extents.Add(character);continue;}request.Characters.Add(character);
            }
            if(draw.NativeField55C==3)ellipses.Add((draw.LayoutFirst,draw.LayoutSecond));
        }
        if(step!=1049||ordinary!=289||numeric!=56)throw new InvalidOperationException("Incomplete font/direct command corpus");
        var packets=0;var calls=0;var bitmapBytes=0;using var glyphDigest=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach(var request in requests.Values){
            var font=request.Node;var gm=Enumerable.Range(0,20).Select(b=>font.Layout.ReadByte(336+b)).ToArray();
            foreach(var character in request.Characters.Order()){
                var packet=Sys4PreparedNativeDirectGlyph.Prepare(font.Layout.CopyRecord(0),font.Size,0,font.Weight,font.CatalogIndex,font.CatalogPitch,unchecked((uint)font.Layout.ReadIntReferenceBox()),0,character,5,gm);
                packets++;calls+=packet.NativeCallCount;bitmapBytes+=packet.Glyph.CopyBitmap().Length;glyphDigest.AppendData(packet.CopySelectedRecord());glyphDigest.AppendData(packet.Glyph.CopyBitmap());
            }
            var metrics=Sys4PreparedNativeFont.Prepare(font.Layout.CopyRecord(0),extents.Order().ToArray(),new[]{0});calls+=metrics.NativeCallCount;
            foreach(var character in extents){var extent=metrics.GetGlyph(character,0).TextExtent;glyphDigest.AppendData(BitConverter.GetBytes(extent.Width));glyphDigest.AppendData(BitConverter.GetBytes(extent.Height));}
        }
        foreach(var ellipse in ellipses)Sys4PreparedNativeTextEllipse.Prepare(ellipse.X,ellipse.Y,Sys4NativeWindowPrecision.Single24);
        File.WriteAllText(Path.Combine(output,"native-reached-text-recipes321.json"),JsonSerializer.Serialize(new{status="PASS_REACHED_COLD_TEXT_RECIPES_ONLY",checks,ordinary,numeric,digitEventsExcluded=1021,rawQueryProfiles=requests.Count,glyphPackets=packets,bitmapBytes,extentCharacters=extents.Count,ellipses=ellipses.Count,preparationGdiCalls=calls,corpusSha256=Convert.ToHexString(corpus.GetHashAndReset()),glyphSha256=Convert.ToHexString(glyphDigest.GetHashAndReset()),inputs=session.RecordedInputs.Count,rng=session.Prologue.Vm.RandomState,scope="Pinned345 actual direct draws captured internally; exact bytes/query profiles prepared under explicit319 MS Mincho/scales1/AA format5/proportional1/empty-filter fixture. Unknown text/bitmaps never published. Native numeric blank extent/origin and active same-source text/cache replay/startup/clock/save/factory/video/gameplay remain separate gates."}));
    }
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes));
}

