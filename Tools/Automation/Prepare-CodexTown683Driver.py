"""Focused opt-in diagnostic wiring; refuses mismatched source before editing."""
from pathlib import Path
p=Path('Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs');s=p.read_text(encoding='utf-8')
replacements=[
 ('private static bool mapTransition,mapDirect,mapTourRequested,shopTourRequested;', 'private static string townTour683="";private static bool mapTransition,mapDirect,mapTourRequested,shopTourRequested;'),
 ('shopTourRequested=Array.IndexOf(args,"--canonical-shop-tour")>=0;', '''var townTourAt=Array.IndexOf(args,"--canonical-town-tour683");
        if(townTourAt>=0){if(townTourAt+1>=args.Length)throw new ArgumentException("Town683 tour value missing");townTour683=args[townTourAt+1];if(townTour683 is not ("repeat-shop" or "arena"))throw new ArgumentException("Unsupported Town683 tour");}
        shopTourRequested=townTour683.Length!=0||Array.IndexOf(args,"--canonical-shop-tour")>=0;'''),
 ('startsInMap:true,continueChurch:shopTourRequested)', 'startsInMap:true,continueChurch:shopTourRequested,townTour683:townTour683)'),
 ('UnityEngine.Debug.Log(shopTourRequested?', 'UnityEngine.Debug.Log(townTour683.Length!=0?"CANONICAL_TOWN683_READY; authored menu tour; local input; shipping Save/Load disabled":shopTourRequested?'),
 ('mapTransition=mapDirect=mapTourRequested=shopTourRequested=false;mapTour=null;', 'mapTransition=mapDirect=mapTourRequested=shopTourRequested=false;mapTour=null;townTour683="";')]
for old,new in replacements:
 assert s.count(old)==1,old;s=s.replace(old,new)
p.write_text(s,encoding='utf-8');print('Wired isolated Town683 input drivers')
