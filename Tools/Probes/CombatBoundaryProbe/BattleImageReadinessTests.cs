using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class BattleImageReadinessTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var vm=new Sys4Vm();
        vm.SetGlobalInteger(0x53C48,0);
        vm.SetGlobalInteger(0x538C4+11,14180);
        vm.SetGlobalInteger(0x538C4+12,14181);
        vm.SetGlobalInteger(0x538C4+13,0);
        vm.SetGlobalInteger(0x538C4+14,-1);
        // Appearance scratch may be absent until CALCDMG. Declared portrait
        // alternatives still require readiness without running that script.
        vm.SetGlobalInteger(0x538C4+15+11,14200);
        vm.SetGlobalInteger(0x538C4+15+8,14180);
        vm.SetGlobalInteger(0x53C48+10*3,7);
        vm.SetGlobalInteger(0x538C4+10*15+14,14201);
        var battle=new Sys4Script(header,new[]{new Sys4Instruction(Sys4Header.Size,0x1F9,"declared-image",
            new[]{new Sys4Argument(0,500),new Sys4Argument(0,192),new Sys4Argument(0,uint.MaxValue)})},Sys4Header.Size+28);
        var before=vm.CaptureGlobalDataSnapshot().Integers.ToArray();var random=vm.RandomState;var draws=vm.RandomModuloCount;
        var actual=Sys4BattleMovieCatalog.CurrentBattleImageSources(vm,battle);
        if(!actual.SequenceEqual(new[]{500,14180,14181,14200,14201})||
            !before.SequenceEqual(vm.CaptureGlobalDataSnapshot().Integers)||random!=vm.RandomState||draws!=vm.RandomModuloCount)
            throw new InvalidOperationException("Image readiness changed zero/absent rows, authored alternatives or VM/RNG.");
        vm.TextState.SetFontFace("fixture-face");vm.TextState.SetFontSize(14);vm.TextState.SetFontWeightEnabled(1);
        vm.SetGlobalString(0x27A,"fixture-face-2");
        var fonts=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x75,"size",new[]{new Sys4Argument(0,16)}),
            new Sys4Instruction(72,0x1A5,"face",new[]{new Sys4Argument(5,0x27A)}),
            new Sys4Instruction(84,0x2BD,"weight",new[]{new Sys4Argument(0,0)}),
            new Sys4Instruction(96,0x204,"text",new[]{new Sys4Argument(0,1),new Sys4Argument(0,0),new Sys4Argument(0,0),new Sys4Argument(2,17)})
        },132,dataStrings:new Dictionary<uint,string>{{17,"HP"}});
        var styles=Sys4BattleMovieCatalog.CurrentBattleFontStyles(vm,fonts);
        var characters=Sys4BattleMovieCatalog.CurrentBattleGlyphCharacters(vm,fonts);
        if(styles.Count!=8||!styles.Contains(("fixture-face-2",16,0))||
            !styles.Contains(("fixture-face",14,700))||"0123456789+-# HPabcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".Any(character=>!characters.Contains(character))||
            random!=vm.RandomState||draws!=vm.RandomModuloCount||!before.SequenceEqual(vm.CaptureGlobalDataSnapshot().Integers))
            throw new InvalidOperationException("Font readiness changed declarations, glyph alphabet or VM/RNG.");
        var scene=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x1F9,"image",new[]{new Sys4Argument(3,0xFD41B)}),
            new Sys4Instruction(72,0x55,"declaration",new[]{new Sys4Argument(3,0xFD41B),new Sys4Argument(0,122)}),
            new Sys4Instruction(92,0x55,"declaration",new[]{new Sys4Argument(3,0xFD41B),new Sys4Argument(0,175)}),
            new Sys4Instruction(112,0x55,"unrelated",new[]{new Sys4Argument(3,0xFD41C),new Sys4Argument(0,118)}),
            new Sys4Instruction(132,0x55,"local",new[]{new Sys4Argument(9,0xFD41B),new Sys4Argument(0,120)}),
            new Sys4Instruction(152,0x55,"nonpositive",new[]{new Sys4Argument(3,0xFD41B),new Sys4Argument(0,uint.MaxValue)})
        },172);
        if(!Sys4BattleMovieCatalog.DeclaredImageSources(scene).SequenceEqual(new[]{122,175})||
            random!=vm.RandomState||draws!=vm.RandomModuloCount||!before.SequenceEqual(vm.CaptureGlobalDataSnapshot().Integers))
            throw new InvalidOperationException("Declared image alternatives changed source-cell identity or VM/RNG.");
        var audio=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0xB4,"indexed-PCM",new[]{new Sys4Argument(0,13364),new Sys4Argument(0,3)}),
            new Sys4Instruction(80,0xB4,"indexed-zero",new[]{new Sys4Argument(0,0),new Sys4Argument(0,4)}),
            new Sys4Instruction(100,0xB4,"sentinel",new[]{new Sys4Argument(0,uint.MaxValue),new Sys4Argument(0,4)}),
            new Sys4Instruction(120,0xB4,"dynamic",new[]{new Sys4Argument(12,0),new Sys4Argument(0,3)}),
            new Sys4Instruction(140,0xBA,"channel-only",new[]{new Sys4Argument(0,9)}),
            new Sys4Instruction(152,0xC4,"indexed-voice",new[]{new Sys4Argument(0,570)}),
            new Sys4Instruction(164,0xB7,"track-not-ordinal",new[]{new Sys4Argument(0,29)})
        },176);
        if(!Sys4BattleMovieCatalog.DeclaredSoundSources(audio).SequenceEqual(new[]{0,570,13364})||
            random!=vm.RandomState||draws!=vm.RandomModuloCount||!before.SequenceEqual(vm.CaptureGlobalDataSnapshot().Integers))
            throw new InvalidOperationException("Declared sound readiness confused channel/track/ordinal or changed VM/RNG.");
        var music=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0xBF,"music-global",new[]{new Sys4Argument(3,0x4FDC4)}),
            new Sys4Instruction(72,0xB7,"retained-track",new[]{new Sys4Argument(0,0)}),
            new Sys4Instruction(84,0xB9,"music-literal",new[]{new Sys4Argument(0,14)})},96);
        var producer=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x55,"music-option",new[]{new Sys4Argument(3,0x4FDC4),new Sys4Argument(0,32)}),
            new Sys4Instruction(80,0x55,"music-option",new[]{new Sys4Argument(3,0x4FDC4),new Sys4Argument(0,8)}),
            new Sys4Instruction(100,0x55,"unrelated",new[]{new Sys4Argument(3,0x4FDC5),new Sys4Argument(0,99)}),
            new Sys4Instruction(0x23740,0x50,"music-element",new[]{new Sys4Argument(3,0x4FDC4),new Sys4Argument(0,32),new Sys4Argument(9,0x2F61)})},0x2375C);
        vm.SetGlobalInteger(0x4FDC4,31);vm.SetGlobalInteger(0x53BB2+10,2);vm.SetGlobalInteger(0x2B66AC+2,-2);
        var musicBefore=vm.CaptureGlobalDataSnapshot().Integers;
        if(!Sys4BattleMovieCatalog.DeclaredBgmTracks(vm,music,producer).SequenceEqual(new[]{8,14,31,32})||
            !Sys4BattleMovieCatalog.CurrentUnitBattleBgmAlternatives(vm,producer).SequenceEqual(new[]{34})||
            random!=vm.RandomState||draws!=vm.RandomModuloCount||!musicBefore.SequenceEqual(vm.CaptureGlobalDataSnapshot().Integers))
            throw new InvalidOperationException("Battle music readiness chose future branch or changed declared/current classification sources.");
        File.WriteAllText(Path.Combine(output,"battle-image-readiness.txt"),
            "PASS: zero-valued initialized unit, absent row, FIELD/HP alternatives, literal image, nonpositive source exclusion, declared global-source alternatives, declared/reached font styles and Basic Latin glyph material, unchanged VM/RNG.\n");
    }
}
