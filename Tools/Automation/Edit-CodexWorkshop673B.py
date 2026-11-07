from pathlib import Path

def e(path,a,b):
 p=Path(path);s=p.read_bytes().decode();assert a in s,(path,a);p.write_bytes(s.replace(a,b).encode())
e('Ported Game/Assets/Scripts/Sys4CanonicalTownTransition673.cs','r.Name==','r.LogicalId==')
p='Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalDebugObjects671.cs'
e(p,'"tour" or "mission" or','"tour" or "mission" or "mission-town" or')
e(p,'mode=="mission"','mode.StartsWith("mission",StringComparison.Ordinal)')
e(p,'var phase=G(Phase);if(phase!=lastPhase)', '''if(mode=="mission-town"&&pass.ActiveScriptName=="TOWN.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0xBAC))
        {
            Require(G(0)==3&&G(0x43655+(uint)(G(Stage)*50+46))==1,"authored victory reached town with captured Home Base");
            visitAt=visits.Count;Finish("mission-town");return;
        }
        var phase=G(Phase);if(phase!=lastPhase)'''.replace('\n','\r\n'))
e('Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs','"tour" or "mission" or','"tour" or "mission" or "mission-town" or')
e('Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs','if(objectsRequested)objectsMode=args[objectsAt+1];','if(objectsRequested)objectsMode=args[objectsAt+1];\n        if(objectsMode=="mission-town"&&Array.IndexOf(args,"--canonical-debug-town-transition")<0)throw new ArgumentException("mission-town needs the opt-in town transition.");')
e('Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs','objectsWritten=true;UnityEngine.Debug.Log("OBJECTS671_COMPLETE outcome="+objects.Outcome+" failures="+objects.Failures.Count);}', '''objectsWritten=true;UnityEngine.Debug.Log("OBJECTS671_COMPLETE outcome="+objects.Outcome+" failures="+objects.Failures.Count);
                if(objects.Outcome=="mission-town")
                {
                    if(objects.Failures.Count!=0)throw new InvalidOperationException("Town transition fixture failed.");
                    HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);
                    Capture("workshop-town-ready");UnityEngine.Debug.Log("CANONICAL_WORKSHOP_TOWN_READY; authored victory; local input; shipping Save/Load disabled");return;
                }}'''.replace('\n','\r\n'))
