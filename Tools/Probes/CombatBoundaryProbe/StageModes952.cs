// Run-SaveMilestone.py starts every stage with exactly one plain option. These
// names stand for the modes that carry a part, a case or a slot list; they add
// no test and change no expectation.
internal static class StageModes952
{
    private const string Prefix="--stage952-";
    private static readonly Dictionary<string,string[]> Modes=new(StringComparer.Ordinal)
    {
        ["store-base"]=new[]{"--shared-store952:base"},["store-io"]=new[]{"--shared-store952:io"},["store-code"]=new[]{"--shared-store952:code"},["store-cancel"]=new[]{"--shared-store952:cancel"},
        ["store-kills"]=new[]{"--shared-store952:kills"},["store-random"]=new[]{"--shared-store952:random"},["store-cost"]=new[]{"--shared-store952:cost"},
        ["live-contracts"]=new[]{"--shared-live952:contracts"},["live-installed"]=new[]{"--shared-live952:Installed"},["live-new"]=new[]{"--shared-live952:New"},["live-failures"]=new[]{"--shared-live952:Failures"},
        ["review-foreign"]=new[]{"--review952-files","foreign"},["review-lost"]=new[]{"--review952-files","lost"},["review-recover"]=new[]{"--review952-files","recover"},
        ["review-live32"]=new[]{"--review952-live","32"},["review-live5"]=new[]{"--review952-live","5"},
        ["picture-game"]=new[]{"--save-thumbnail955-live","game"},["picture-guarded"]=new[]{"--save-thumbnail955-live","guarded"},["picture-guarded-late"]=new[]{"--save-thumbnail955-live","guarded-late"},
        ["picture-unproved"]=new[]{"--save-thumbnail955-live","unproved"},["picture-user"]=new[]{"--save-thumbnail955-live","user"},["picture-overdrawn"]=new[]{"--save-thumbnail955-live","overdrawn"},["picture-cost"]=new[]{"--save-thumbnail955-live","cost"},
        ["save956-contracts"]=new[]{"--save956:contracts"},["save956-workshop"]=new[]{"--save956:workshop"},["save956-town"]=new[]{"--save956:town"},["save956-failures"]=new[]{"--save956:failures"},
        ["save956-quit"]=new[]{"--save956:quit"},["save956-restart"]=new[]{"--save956:restart"},["save956-loadmenu"]=new[]{"--save956:loadmenu"},
        ["glyph-realization953"]=new[]{"--glyph-realization953","100"},["save956-title"]=new[]{"--save956:title"},["save956-pictures"]=new[]{"--save956:pictures"},["save956-notice"]=new[]{"--save956:notice"},["save956-damaged"]=new[]{"--save956:damaged"},
        // 957: menus after a load. Saves 1, 2, 5 and 32 are Field, Map, Town and Workshop.
        ["menu957-entries-1"]=new[]{"--menu-entries957","1"},["menu957-entries-2"]=new[]{"--menu-entries957","2"},["menu957-entries-5"]=new[]{"--menu-entries957","5"},
        ["menu957-entries-32"]=new[]{"--menu-entries957","32"},["menu957-equivalence-1"]=new[]{"--menu-equivalence957","1"},["menu957-equivalence-2"]=new[]{"--menu-equivalence957","2"},
        ["menu957-equivalence-32"]=new[]{"--menu-equivalence957","32"},["menu957-admission"]=new[]{"--menu-admission957","32"},["menu957-text"]=new[]{"--restored-text957","1,5,32,59,100,133"},
        ["menu957-text-unusual"]=new[]{"--restored-text-unusual957","133"},["menu957-closure-2"]=new[]{"--menu-image-closure957","2"},["menu957-closure-5"]=new[]{"--menu-image-closure957","5"},
        ["menu957-closure-32"]=new[]{"--menu-image-closure957","32"},["menu957-closure-133"]=new[]{"--menu-image-closure957","133"},["menu957-stage-lists"]=new[]{"--menu-stage-lists957","23,170,41,78,199,205,116"},
        ["menu957-organize-23"]=new[]{"--menu-organize957","23"},["menu957-organize-41"]=new[]{"--menu-organize957","41"},["menu957-reader-failed-load"]=new[]{"--menu-image-reader957","2:failed-load"},
        ["menu957-reader-second-load"]=new[]{"--menu-image-reader957","2:second-load"},["menu957-reader-dispose"]=new[]{"--menu-image-reader957","2:dispose"},["menu957-reader-missing"]=new[]{"--menu-image-reader957","2:missing"},
        ["menu957-reader-locked"]=new[]{"--menu-image-reader957","2:locked"},["menu957-reader-garbage"]=new[]{"--menu-image-reader957","2:garbage"},["menu957-reader-truncated"]=new[]{"--menu-image-reader957","2:truncated"},
        ["menu957-reader-empty"]=new[]{"--menu-image-reader957","2:empty"},
        // 962: a memory failure of one reader, a damaged menu sheet, the first passes of a restored session, and the font graph keys of 961.
        ["menu957-reader-memory"]=new[]{"--menu-image-reader957","2:memory"},["menu957-reader-sheet"]=new[]{"--menu-image-reader957","2:sheet"},
        ["play963-drag1"]=new[]{"--restored-play963","1:drag"},["play963-stage5"]=new[]{"--restored-play963","5:stage"},["play963-battle130"]=new[]{"--restored-play963","130:battle"},["load-textures953"]=new[]{"--load-textures953","5,32,106"},
        ["equip-route963"]=new[]{"--equip-route963"},["movies963-5"]=new[]{"--restored-movies963","5"},["movies963-1"]=new[]{"--restored-movies963","1"},["movies963-32"]=new[]{"--restored-movies963","32"},
        ["menu962-passes-32"]=new[]{"--menu-image-passes962","32"},["font-graph-keys961"]=new[]{"--font-graph-keys961","32,5,106"},
        ["pairs-eight"]=new[]{"--save-thumbnail955-pairs","1,2,3,11,16,32,63,106"},
        // Open failures of 955: no whole-file match in the group. Kept as they are.
        ["pairs-open-field"]=new[]{"--save-thumbnail955-pairs","74,145"},["pairs-open-map"]=new[]{"--save-thumbnail955-pairs","200,201"},["load-caches963"]=new[]{"--load-caches963"},
        // 964: stop notice, story after a load, live glyphs, repairs of the load, the routes of the player tests.
        ["save956-stop"]=new[]{"--save956:stop"},["blur964-5"]=new[]{"--blur964","5"},["story964-5"]=new[]{"--restored-story964","5:0"},
        ["story964-admission"]=new[]{"--restored-story964","5:admission"},["save956-frames964-plain"]=new[]{"--save956:frames964-plain"},["save956-frames964-story"]=new[]{"--save956:frames964-story"},
        ["repairs964-facts"]=new[]{"--load-repairs964","facts"},["repairs964-pictures"]=new[]{"--load-repairs964","pictures"},["repairs964-riff5"]=new[]{"--load-repairs964","riff:5:BGM040.OGG"},
        ["repairs964-riff32"]=new[]{"--load-repairs964","riff:32:BGM004.OGG"},["repairs964-damaged32"]=new[]{"--load-repairs964","damaged:32:BGM004.OGG"},["play963-pictures1"]=new[]{"--restored-play963","1:pictures"},
        ["play963-pictures130"]=new[]{"--restored-play963","130:pictures"},["play963-lost24"]=new[]{"--restored-play963","24:lost"},["glyphs964-5"]=new[]{"--glyphs-on-demand964","5:1"},
        ["glyphs964-story"]=new[]{"--glyphs-on-demand964","story:9"},["glyphs964-1"]=new[]{"--glyphs-on-demand964","1:0"},["drive964-workshop"]=new[]{"--drive-route964","workshop"},
        ["drive964-story"]=new[]{"--drive-route964","story"},["drive964-lost"]=new[]{"--drive-route964","lost"},["drive964-back"]=new[]{"--drive-route964","back"}
    };
    // 965: any mode with its arguments as one plain option, written by chain965.py from the readable line in lanes.json:
    // __ next argument, _is_ equal sign, _dot_ point, _ colon. FLAGS964=... becomes the environment variable of that name.
    private const string Any965="--stage965-",Flags965="FLAGS964=";
    private static string[] Expand965(string[] args)
    {
        var all=args[2][Any965.Length..].Split("__").Select(x=>x.Replace("_is_","=").Replace("_dot_",".").Replace("_",":")).ToArray();
        foreach(var f in all.Where(x=>x.StartsWith(Flags965,StringComparison.Ordinal)))Environment.SetEnvironmentVariable("FLAGS964",f[Flags965.Length..]);
        return new[]{args[0],args[1],"--"+all[0]}.Concat(all.Skip(1).Where(x=>!x.StartsWith(Flags965,StringComparison.Ordinal))).ToArray();
    }
    internal static string[] Expand(string[] args)
    {
        if(args.Length==3&&args[2].StartsWith(Any965,StringComparison.Ordinal))return Expand965(args);
        if(args.Length!=3||!args[2].StartsWith(Prefix,StringComparison.Ordinal))return args;
        if(!Modes.TryGetValue(args[2][Prefix.Length..],out var mode))throw new ArgumentException("Unknown 952 stage.");
        return new[]{args[0],args[1]}.Concat(mode).ToArray();
    }
}
