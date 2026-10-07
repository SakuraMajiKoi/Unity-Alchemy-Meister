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
    private readonly Dictionary<int,int> familySounds=new();
    public Sys4BattleMovieCatalog(Sys4Script script)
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
        return result.Values.OrderBy(s=>s.ResourceId).ToArray();
    }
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
