from pathlib import Path

def edit(name,a,b):
 p=Path('Ported Game/Assets/Scripts')/name;s=p.read_bytes().decode();assert a in s,(name,a);p.write_bytes(s.replace(a,b).encode())
edit('Sys4CanonicalDevelopmentTiming.cs','internal int DebugFieldScript{get;set;}','internal int DebugFieldScript{get;set;}\r\n    internal bool PrepareTownTransition{get;set;}')
edit('Sys4CanonicalFieldDevelopment.cs','private static Sys4CanonicalDebugFieldEntry.Variant? debugMap;','private static Sys4CanonicalDebugFieldEntry.Variant? debugMap;\n    private static bool townTransition;')
# FieldDevelopment uses LF while most runtime files use CRLF: preserve existing bytes everywhere.
edit('Sys4CanonicalFieldDevelopment.cs','appendsRequested=Array.IndexOf(args,','townTransition=Array.IndexOf(args,"--canonical-debug-town-transition")>=0;\n        if(townTransition&&debugMap==null)throw new ArgumentException("Town transition requires an explicit debug Field Mode entry.");\n        appendsRequested=Array.IndexOf(args,')
edit('Sys4CanonicalFieldDevelopment.cs','EngineResetRestart=engineResetRestart},','EngineResetRestart=engineResetRestart,PrepareTownTransition=townTransition},')
edit('Sys4CanonicalSession.cs','internal int DebugFieldScript;','internal int DebugFieldScript;\r\n        internal bool PrepareTownTransition;')
edit('Sys4CanonicalBootstrapClient.cs','DebugFieldScript=host.Development?.DebugFieldScript??0,','DebugFieldScript=host.Development?.DebugFieldScript??0,PrepareTownTransition=host.Development?.PrepareTownTransition==true,')
edit('Sys4CanonicalSession.cs','DebugFieldScript = o.DebugFieldScript,','DebugFieldScript = o.DebugFieldScript, PrepareTownTransition = o.PrepareTownTransition,')
edit('Sys4CanonicalScriptClosure.cs','internal int DebugFieldScript;','internal int DebugFieldScript;\r\n        internal bool PrepareTownTransition;')
edit('Sys4CanonicalScriptClosure.cs','pending.Enqueue(o.DebugFieldScript);','pending.Enqueue(o.DebugFieldScript);\r\n                // 673: explicit development-only victory arrival; derive TOWN from the authored SYSTEM4 branch.\r\n                if(o.PrepareTownTransition)pending.Enqueue(Sys4CanonicalTownTransition673.TownResource(system4,vfs));')
edit('Sys4CanonicalScriptClosure.cs','if (o.PrepareTitleImages)\r\n        {','if (o.PrepareTitleImages)\r\n        {\r\n            Require(!o.PrepareTownTransition||o.DebugFieldScript!=0,"town transition requires debug entry");')
edit('Sys4CanonicalSession.cs','stage?.Invoke("fonts", this);','if(o.PrepareTownTransition)Sys4CanonicalTownTransition673.PrepareImages(Closure,PrepareImage!);\r\n            stage?.Invoke("fonts", this);')
