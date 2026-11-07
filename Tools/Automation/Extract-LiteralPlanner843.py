"""Extract the existing loop verbatim under explicit parameters;retain review correction."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save843'
p=ROOT/'Ported Game/Assets/Scripts/Sys4CanonicalMapImages.cs';s=p.read_text()
before=(ROOT/'Tools/Artifacts/Save842/BeforeA/Ported Game/Assets/Scripts/Sys4CanonicalMapImages.cs').read_text();assert s==before
start=s.index('        foreach (var s in scripts.Values.ToArray())',s.index('// Literal kind0 creations'))
end=s.index('        if (r.TargetCreations > 0)',start)
block=s[start:end]
shared=block.replace('r.LiteralCreations','recipes').replace('r.TargetCreations++','targets++')
assert 'r.LiteralCreations' not in shared and 'r.TargetCreations' not in shared
s=s[:start]+'        r.TargetCreations+=PrepareLiteralCreations842(scripts,device,raster,sprite,creator,keys,r.LiteralCreations);\n'+s[end:]
at=s.rindex('\n}\n\n}\n')
method='''
    // Same source-derived ordinary literal creation/queue recipe, shared with
    // restored cold preparation. Caller restores selected target afterwards.
    internal static int PrepareLiteralCreations842(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4CanonicalDeviceStack device,
        Sys4PreparedTargetRaster raster,Sys4PreparedSpriteRasterHost sprite,Sys4PreparedNativeSurfaceCreation creator,Sys4HostKeyCursor keys,
        SortedSet<(int,int,int,int)> recipes)
    {
        int targets=0;
'''+shared+'''        return targets;
    }
'''
p.write_text(s[:at]+method+s[at:])
proof=OUT/'literal-planner-extraction-A.json'
with proof.open('x') as f:json.dump(dict(status='VERBATIM_BODY_EXTRACTED',beforeSha256=hashlib.sha256(before.encode()).hexdigest(),originalBlockSha256=hashlib.sha256(block.encode()).hexdigest(),sharedBlockSha256=hashlib.sha256(shared.encode()).hexdigest(),
    transformations=['r.LiteralCreations→explicit recipes parameter','r.TargetCreations++→local returned targets++'],scope='Ordinary caller keeps same loop position/selected-target reset. Restored caller reuses exact logic,owner arguments and known recipes. Static equality is not runtime/native acceptance.',
    editReviewCorrection='An earlier broad patch matched the first foreach instead of the literal-creation loop. Reversed only that own insertion and proved byte equality to the pre-edit snapshot before this anchored extraction. No build/test used the intermediate edit.'),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='842literal planner patch anchoring',build='pre-build842',subsystem='workflow',classification='Source review caught ambiguous own patch;corrected before build',normalized_signature='Broad foreach patch matched wrong MapImages loop',raw_signature=proof.read_text(),evidence=dict(path=proof.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(proof.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Extracted exact existing literal creation loop under explicit owners;ordinary order preserved;own patch correction retained.')
