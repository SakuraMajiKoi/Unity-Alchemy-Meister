#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Static BTANINIT literal assignments plus current CALCDMG catalog reads.
// No execution of a future branch, gameplay writer, input or RNG.
public sealed class Sys4BattleMovieCatalog
{
    public sealed class Source
    {
        public int ResourceId {get;}
        public int Width {get;}
        public int Height {get;}
        internal Source(int resource,int width,int height){ResourceId=resource;Width=width;Height=height;}
    }
    private readonly Dictionary<int,Source> families=new();
    // 669F: BTL plays only kind 0 (G3B6E31) as a movie (effective BTL 8687a3d9…: preparation loop 0x61@0xF3B4 requires kind 0). Kind 1/2 families are frame
    // sheets: BTL 0x249@0x10B44 (kind 1, key 0xFF00) / 0x249@0x10BA4 (other kinds, key -1) then the 0x239 frame record. They are never movie sources.
    private readonly Dictionary<int,(int Resource,int Kind)> imageFamilies=new();
    public IReadOnlyList<(int Resource,int Kind)> ImageSources=>imageFamilies.Values.Distinct().OrderBy(v=>v.Resource).ToArray();
    private readonly Dictionary<int,int> familySounds=new();
    public Sys4BattleMovieCatalog(Sys4Script script)=>AddFamilies(script);
    // 669I: base BTANINIT then each mounted $n$BTANINIT (BTL 0x3@0xEC14/0xEE4C call every 3D41A0 dispatch entry in order; same family-block pattern), later
    // scripts overriding a family id they also author.
    public Sys4BattleMovieCatalog(IReadOnlyList<Sys4Script> scripts,Sys4Script btl):this(scripts[0],btl)
    {
        for(var n=1;n<scripts.Count;n++)AddFamilies(scripts[n]);
    }
    private void AddFamilies(Sys4Script script)
    {
        var instructions=script.Instructions;
        for(var index=0;index<instructions.Count;index++)
        {
            var first=instructions[index];
            if(first.Opcode!=0x5A||first.Arguments.Count!=3||first.Arguments[0].Type!=9||first.Arguments[0].RawValue!=2||
                first.Arguments[1].Type!=9||first.Arguments[1].RawValue!=0||first.Arguments[2].Type!=0)continue;
            var values=new Dictionary<uint,int>();
            for(var n=index+1;n<instructions.Count&&instructions[n].Opcode!=5;n++)
            {
                var pointer=instructions[n];
                if(pointer.Opcode!=0x61||pointer.Arguments.Count!=3||pointer.Arguments[0].Type!=12||pointer.Arguments[0].RawValue!=0||
                    pointer.Arguments[1].Type!=3||pointer.Arguments[2].Type!=9||pointer.Arguments[2].RawValue!=1||n+1>=instructions.Count)continue;
                var assignment=instructions[n+1];
                if(assignment.Opcode==0x55&&assignment.Arguments.Count==2&&assignment.Arguments[0].Type==12&&
                    assignment.Arguments[0].RawValue==0&&assignment.Arguments[1].Type==0)
                    values[pointer.Arguments[1].RawValue]=unchecked((int)assignment.Arguments[1].RawValue);
            }
            if(values.TryGetValue(0x3B6E73,out var sound)&&sound>=0)
                familySounds[unchecked((int)first.Arguments[2].RawValue)]=sound;
            var kind=values.TryGetValue(0x3B6E31,out var k)?k:0;
            if(kind!=0){if(values.TryGetValue(0x3B6E2B,out var image)&&image!=0)imageFamilies[unchecked((int)first.Arguments[2].RawValue)]=(image,kind);continue;}
            if(values.TryGetValue(0x3B6E2B,out var resource)&&resource!=0&&values.TryGetValue(0x3B6E3D,out var width)&&
                values.TryGetValue(0x3B6E43,out var height)&&width>0&&height>0)
                families[unchecked((int)first.Arguments[2].RawValue)]=new Source(resource,width,height);
        }
    }
    public IReadOnlyList<Source> CurrentUnitSources(Sys4Vm vm)
    {
        var result=new Dictionary<(int,int,int),Source>();
        foreach(var selector in CurrentUnitSelectors(vm))
            if(families.TryGetValue(selector,out var source))result[(source.ResourceId,source.Width,source.Height)]=source;
        foreach(var source in CutInSources(vm))result[(source.ResourceId,source.Width,source.Height)]=source;
        return result.Values.OrderBy(s=>s.ResourceId).ToArray();
    }
    // 669I: the row BTANINIT is about to load. BTANINIT@0x200 (effective DATA1 BTANINIT) fills slot V1 = 0..5 from family G[3B3B63 + G[3B3B61]*6 + V1]
    // (0x12C width G[3B3B61], row 6, column V1); BTL picks G[3B3B61] at run time from several skill/literal rows, so the row is read when BTANINIT starts.
    public IReadOnlyList<Source> CurrentRowSources(Sys4Vm vm)
    {
        var result=new Dictionary<(int,int,int),Source>();
        var row=Global(vm,0x3B3B61u);
        for(var column=0;column<6;column++)
            if(families.TryGetValue(Global(vm,unchecked(0x3B3B63u+(uint)(row*6+column))),out var source))
                result[(source.ResourceId,source.Width,source.Height)]=source;
        return result.Values.OrderBy(s=>s.ResourceId).ToArray();
    }

    // 669I: BTL's own movie loads outside BTANINIT (effective BTL 8687a3d9…: 0x1F8@0x110E4 slot44 512x200 -> 0x236@0x1115C, 0x1F8@0x122DC slot45 512x288
    // -> 0x236@0x12354). Each load reads V[T + G[53D10 + G[F29C8 + G[3B2BAD]]]] (three 0x61 pointer steps), and the tables T (V FDB.., V FE3..) are written only
    // by BTL's leading literal 0x55 prologue. Both participants (F29C8 + 0/1) are planned; unwritten globals read 0 exactly as the VM's operand read does
    // (zero-initialized bank). A table cell without a prologue literal plans nothing (the load fails closed).
    private readonly List<(uint Table,int Width,int Height)> cutInSites=new();
    // 669O: each cut-in site's 0x1F8 create instruction (the load follows four instructions later), for the exact wait at the native load point.
    private readonly List<Sys4Instruction> cutInCreates=new();
    public IReadOnlyList<Sys4Instruction> CutInCreates=>cutInCreates;
    private readonly Dictionary<uint,int> btlPrologue=new();
    public int CutInSiteCount=>cutInSites.Count;
    public Sys4BattleMovieCatalog(Sys4Script script,Sys4Script btl):this(script)
    {
        var b=btl.Instructions;
        for(var n=0;n<b.Count&&b[n].Opcode==0x55;n++)
            if(b[n].ArgumentCount==2&&b[n].Argument(0).Type==9&&b[n].Argument(1).Type==0)btlPrologue[b[n].Argument(0).RawValue]=unchecked((int)b[n].Argument(1).RawValue);
        static bool Is(Sys4Instruction i,uint op,params (uint Type,uint Value)[] args)=>i.Opcode==op&&i.ArgumentCount==args.Length&&
            args.Select((a,k)=>i.Argument(k).Type==a.Type&&i.Argument(k).RawValue==a.Value).All(x=>x);
        for(var n=4;n<b.Count;n++)
        {
            var load=b[n];var create=b[n-4];
            if(load.Opcode!=0x236||load.ArgumentCount!=4||load.Argument(1).Type!=0||create.Opcode!=0x1f8||create.ArgumentCount!=4||
                !create.Arguments.All(a=>a.Type==0)||create.Argument(0).RawValue!=load.Argument(1).RawValue||create.Argument(3).RawValue!=0)continue;
            if(!Is(b[n-3],0x61,(12,3),(3,0xF29C8),(3,0x3B2BAD))||!Is(b[n-2],0x61,(12,1),(3,0x53D10),(12,3))||b[n-1].Opcode!=0x61||b[n-1].ArgumentCount!=3||
                b[n-1].Argument(0).Type!=12||b[n-1].Argument(0).RawValue!=0||b[n-1].Argument(1).Type!=9||b[n-1].Argument(2).Type!=12||b[n-1].Argument(2).RawValue!=1||
                load.Argument(0).Type!=12||load.Argument(0).RawValue!=0)continue;
            var table=b[n-1].Argument(1).RawValue;
            if(!btlPrologue.ContainsKey(table))continue;
            cutInSites.Add((table,unchecked((int)create.Argument(1).RawValue),unchecked((int)create.Argument(2).RawValue)));cutInCreates.Add(create);
        }
    }
    private IEnumerable<Source> CutInSources(Sys4Vm vm)
    {
        foreach(var (table,width,height) in cutInSites)
            for(var side=0u;side<2;side++)
            {
                var unit=Global(vm,0xF29C8u+side);var index=Global(vm,unchecked(0x53D10u+(uint)unit));
                if(btlPrologue.TryGetValue(unchecked(table+(uint)index),out var resource)&&resource>0)yield return new Source(resource,width,height);
            }
    }
    // The exact source the cut-in load after `create` will read: V[T + G[53D10 + G[F29C8 + G[3B2BAD]]]] with the VM's current globals.
    public IReadOnlyList<Source> CutInSourceAt(Sys4Vm vm,Sys4Instruction create)
    {
        var site=cutInCreates.IndexOf(create);if(site<0)return Array.Empty<Source>();
        var (table,width,height)=cutInSites[site];
        var unit=Global(vm,unchecked(0xF29C8u+(uint)Global(vm,0x3B2BADu)));var index=Global(vm,unchecked(0x53D10u+(uint)unit));
        return btlPrologue.TryGetValue(unchecked(table+(uint)index),out var resource)&&resource>0?new[]{new Source(resource,width,height)}:Array.Empty<Source>();
    }
    private static int Global(Sys4Vm vm,uint index)=>vm.TryGetGlobalInteger(index,out var value)?value:0;
    public IReadOnlyList<int> CurrentUnitSoundSources(Sys4Vm vm)
        =>CurrentUnitSelectors(vm).Where(familySounds.ContainsKey).Select(selector=>familySounds[selector]).Distinct().OrderBy(id=>id).ToArray();
    private static IReadOnlyList<int> CurrentUnitSelectors(Sys4Vm vm)
    {
        var result=new HashSet<int>();
        void Row(int row)
        {
            for(var column=0;column<6;column++) // BTANINIT @200 column loop.
                if(vm.TryGetGlobalInteger(unchecked(0x3B3B63u+(uint)(row*6+column)),out var selector))result.Add(selector);
        }
        // Current initialized appearance-bank cells, bounded by adjacent level
        // bank; stride3 is CALCDMG@7A4, not a guessed live participant count.
        for(uint cell=0x53C48;cell<0x53CDE;cell+=3)
            if(vm.TryGetGlobalInteger(cell,out var appearance)&&appearance!=0&&
                vm.TryGetGlobalInteger(unchecked(0x30E938u+(uint)appearance),out var row))Row(row);
        for(var side=0;side<2;side++)
            if(vm.TryGetGlobalInteger(0xF29CAu+(uint)side,out var skill)&&skill!=0&&
                vm.TryGetGlobalInteger(unchecked(0x3B06E0u+(uint)skill),out var row))Row(row);
        return result.OrderBy(id=>id).ToArray();
    }

    public static IReadOnlyList<int> DeclaredSoundSources(Sys4Script script)
    {
        var sources=new HashSet<int>();
        foreach(var instruction in script.Instructions)
            // B4 prepares indexed PCM;C4 requests indexed voice. BA/B5 are
            // channel controls, never source ordinals. Do not decode strings.
            if(instruction.Opcode is 0xB4 or 0xC4&&instruction.ArgumentCount>0&&
                instruction.Argument(0) is var argument&&argument.Type==0&&unchecked((int)argument.RawValue)>=0)
                sources.Add(unchecked((int)argument.RawValue));
        return sources.OrderBy(id=>id).ToArray();
    }
    public static IReadOnlyList<int> DeclaredBgmTracks(Sys4Vm vm,Sys4Script script,Sys4Script? producer=null)
    {
        var tracks=new HashSet<int>();var globals=new HashSet<uint>();
        foreach(var instruction in script.Instructions)
            if(instruction.Opcode is 0xB7 or 0xB9 or 0xBF&&instruction.ArgumentCount==1)
            {
                var argument=instruction.Argument(0);
                if(argument.Type==0&&unchecked((int)argument.RawValue)>0)tracks.Add(unchecked((int)argument.RawValue));
                if(argument.Type==3)
                {
                    globals.Add(argument.RawValue);
                    if(vm.TryGetGlobalInteger(argument.RawValue,out var track)&&track>0)tracks.Add(track);
                }
            }
        foreach(var instruction in producer==null?script.Instructions:script.Instructions.Concat(producer.Instructions))
            if(instruction.Opcode==0x55&&instruction.ArgumentCount==2&&instruction.Argument(0).Type==3&&
                globals.Contains(instruction.Argument(0).RawValue)&&instruction.Argument(1).Type==0&&
                unchecked((int)instruction.Argument(1).RawValue)>0)tracks.Add(unchecked((int)instruction.Argument(1).RawValue));
        return tracks.OrderBy(id=>id).ToArray();
    }
    public static IReadOnlyList<int> CurrentUnitBattleBgmAlternatives(Sys4Vm vm,Sys4Script field)
    {
        // FIELD@23740 uses the maximum absolute participant classification.
        // Prepare alternatives from current initialized units, never choose a
        // future participant/branch or execute FIELD's pending action.
        if(!field.TryGetInstruction(0x23740,out var add)||add.Opcode!=0x50||add.ArgumentCount!=3||
            add.Argument(0).Type!=3||add.Argument(0).RawValue!=0x4FDC4||add.Argument(1).Type!=0||
            add.Argument(2).Type!=9||add.Argument(2).RawValue!=0x2F61)
            throw new InvalidOperationException("FIELD battle BGM producer contract changed.");
        var basis=unchecked((int)add.Argument(1).RawValue);var tracks=new HashSet<int>();
        for(uint cell=0x53C48;cell<0x53CDE;cell+=3)
            if(vm.TryGetGlobalInteger(cell,out var appearance)&&appearance!=0)
            {
                var unit=(cell-0x53C48)/3;
                if(vm.TryGetGlobalInteger(0x53BB2+unit,out var species)&&
                    vm.TryGetGlobalInteger(unchecked(0x2B66ACu+(uint)species),out var classification))
                {
                    var absolute=classification<0?unchecked(-classification):classification;
                    // FIELD@236B0 routes classification4 to declared literal8.
                    if(absolute>0&&absolute!=4)tracks.Add(unchecked(basis+absolute));
                }
            }
        return tracks.Where(id=>id>0).OrderBy(id=>id).ToArray();
    }

    public static IReadOnlyList<int> CurrentBattleImageSources(Sys4Vm vm,Sys4Script battle)
    {
        var result=new HashSet<int>(DeclaredImageSources(battle));
        // BTL@6A94/B01C/C578 read current portrait bank538C4, stride15;
        // HP branches choose columns11..14. FIELD@1BEC4 redraw also reads8;
        // DRAWCH/DRAWCHP use7..10. Cache these declared render alternatives.
        // Appearance scratch rows may not exist until CALCDMG executes. Asset
        // readiness must use the already declared portrait bank independently.
        // Row extent follows the adjacent50-unit appearance/level bank layout.
        for(uint unit=0;unit<(0x53CDE-0x53C48)/3;unit++)
            for(uint column=7;column<=14;column++)
                if(vm.TryGetGlobalInteger(0x538C4+unit*15+column,out var resource)&&resource>0)result.Add(resource);
        return result.OrderBy(i=>i).ToArray();
    }

    public static IReadOnlyList<int> DeclaredImageSources(Sys4Script script)
    {
        var sources=new HashSet<int>();var globals=new HashSet<uint>();
        foreach(var instruction in script.Instructions)
            if(instruction.Opcode is 0x1F9 or 0x249&&instruction.Arguments.Count>0)
            {
                var argument=instruction.Arguments[0];
                if(argument.Type==0&&unchecked((int)argument.RawValue)>0)sources.Add(unchecked((int)argument.RawValue));
                if(argument.Type==3)globals.Add(argument.RawValue);
            }
        // Immutable declared alternatives for exact global image-source cells.
        // No propagation, branch selection, VM writes, or numeric prediction.
        foreach(var instruction in script.Instructions)
            if(instruction.Opcode==0x55&&instruction.Arguments.Count==2&&
                instruction.Arguments[0].Type==3&&globals.Contains(instruction.Arguments[0].RawValue)&&
                instruction.Arguments[1].Type==0&&unchecked((int)instruction.Arguments[1].RawValue)>0)
                sources.Add(unchecked((int)instruction.Arguments[1].RawValue));
        return sources.OrderBy(id=>id).ToArray();
    }

    public static IReadOnlyList<(string Face,int Size,int Weight)> CurrentBattleFontStyles(Sys4Vm vm,Sys4Script battle)
    {
        var faces=new HashSet<string>{vm.TextState.FontFace};
        var sizes=new HashSet<int>{vm.TextState.FontSize};
        var weights=new HashSet<int>{vm.TextState.FontWeight};
        foreach(var command in vm.RenderState.TextDrawCommands)
        {faces.Add(command.FontFace);sizes.Add(command.FontSize);weights.Add(command.FontWeight);}
        foreach(var instruction in battle.Instructions)
        {
            if(instruction.Arguments.Count!=1)continue;
            var argument=instruction.Arguments[0];
            if(instruction.Opcode==0x75&&argument.Type==0)sizes.Add(unchecked((int)argument.RawValue));
            if(instruction.Opcode==0x2BD&&argument.Type==0)weights.Add(argument.RawValue!=0?700:0);
            if(instruction.Opcode!=0x1A5)continue;
            if(argument.Type==5&&vm.TryGetGlobalString(argument.RawValue,out var face))faces.Add(face);
            if(argument.Type==2&&battle.TryGetDataString(argument.RawValue,out face))faces.Add(face);
        }
        return (from face in faces where !string.IsNullOrWhiteSpace(face)
            from size in sizes where size!=0 from weight in weights
            select (face,size,weight)).ToArray();
    }

    public static string CurrentBattleGlyphCharacters(Sys4Vm vm,Sys4Script battle)
    {
        // Exact ASCII alphabet of Sys4Vm.FormatNativeDecimal; no predicted RNG
        // or numeric outcome. Other glyphs come only from reached/declarative text.
        var characters=new HashSet<char>("0123456789+-# ");
        // Pure Basic Latin font material, independent of any branch/result.
        // Localized names/labels may be reached only after preparation.
        for(var character=' ';character<='~';character++)characters.Add(character);
        void Add(string value){foreach(var character in value)characters.Add(character);}
        foreach(var command in vm.RenderState.TextDrawCommands)Add(command.Text);
        foreach(var instruction in battle.Instructions)
            if(instruction.Opcode==0x204&&instruction.Arguments.Count==4)
            {
                var argument=instruction.Arguments[3];
                if(argument.Type==2&&battle.TryGetDataString(argument.RawValue,out var text))Add(text);
                if(argument.Type==5&&vm.TryGetGlobalString(argument.RawValue,out text))Add(text);
            }
        return new string(characters.OrderBy(character=>character).ToArray());
    }
}
}
