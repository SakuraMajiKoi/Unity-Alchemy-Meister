"""One-shot parsed native lookup proof; no production/C3 promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/"Tools/Artifacts/CombatC3Animated"
def read(p):return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(p):assert pin(r/p["path"])["sha256"]==p["sha256"].upper(),p["path"]
metadata=read(r/"Doc/ProjectProgress.metadata.json")
for suffix,folder,status,cases,bytes_,hash_,stage in [
 ("453","NativeParsedResidueLook453Compared","PASS_SCOPED_NATIVE_PARSED_RESIDUE_LOOK_ORACLE",2560,60068352,"0A172069B1A7739C0127BFF6F95566D5E3DE5C9000869E9F9E9E87DCB55447B3","16profiles/1505344radix rows/106176stage slots; independent packed/radix/bookbit models"),
 ("456","NativeParsedFloorLook456Compared","PASS_SCOPED_NATIVE_PARSED_FLOOR_LOOK_ORACLE",1152,3022848,"4EC4A5573CA8DA6C8E21DF71393F2F52C524D8F755957AAA27EDACC6F8B60199","nearest24,53/full public lookup plus independent packed/sort/neighbors/quant models")]:
 identity=a/folder/"identity.json";i=read(identity);assert i["status"]==status;b=read(r/i["build"]["path"]);manifest=a/f"NativeParsedLookup{suffix}Acceptance.json";assert not manifest.exists()
 for p in i["protected"]+[i["binary"],i["build"],i["runner"]]+b["publicSources"]+b["sourcePins"]+b["generatedIncludes"]+b["audits"]+b["acceptances"]+b["responseFiles"]:verify(p)
 reports=[]
 for repeat in range(2):
  p=identity.parent/f"repeat-{repeat}.json";q=read(p);assert q==i["reports"][repeat]["result"] and q["cases"]==cases and q["comparedBytes"]==bytes_ and q["outputSha256"]==hash_;reports.append(pin(p))
 failures=[pin(a/"NativeParsedResidueLook453Build/x86/build.stdout.log")] if suffix=="453" else []
 manifest.write_text(json.dumps(dict(status=status,scope=i["scope"],reports=reports,regressions=[pin(identity),i["build"],i["binary"]],sources=b["sourcePins"]+[pin(r/"Doc/NativeCodecParsedLookup.md")],static=b["audits"],dependencies=b["acceptances"],protected=i["protected"],retainedFailures=failures,productionFactoryInstalled=False,limitations=["Native CRT sort/invalid domains/full header/shared DSP/live context/audio/persistence/Unity/production/C3 unproved"]),indent=2)+"\n",encoding="utf-8")
 metadata["boundaries"].append(dict(id=f"Native parsed {'residue' if suffix=='453' else 'floor1'} lookup ownership composition",manifest=manifest.relative_to(r).as_posix(),sha256=pin(manifest)["sha256"].lower(),scope=i["scope"],stages=dict(native="frozen452 native parse/free then448 residue/446 floor lookup/free",oracle=f"{cases}cases/{bytes_}bytes twice; "+stage,managed="not exercised",unity="not exercised",production="not integrated",acceptance="open"),blockers="Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open."))
(r/"Doc/ProjectProgress.metadata.json").write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
p=r/"Doc/Plan.md";s=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:";assert s.count(marker)==1 and "Progress453/456:" not in s
note="Progress453/456: actual native parsed residue/floor1 data feeds native lookups, remains readonly/alive through lookup retirement, then separately zeros/frees. Two PASS2560residue cases/60068352bytes/16profiles and1152floor cases/3022848lookup bytes/nearest24,53; full public objects/rows/cursors plus independent packed/radix/ordering/neighbor models. Hash-pointer compile failure retained; no executed mismatch. Evidence:NativeParsedLookup453Acceptance.json and NativeParsedLookup456Acceptance.json under Tools/Artifacts/CombatC3Animated; Doc/NativeCodecParsedLookup.md. Next mapping parser/full setup cleanup/shared decoder initialization; live audio/Unity/C3 unproved; factory off.\n\n"
p.write_text(s.replace(marker,note+marker,1),encoding="utf-8")
print("PASS parsed lookup453/456 proofs published; C3 remains open")
