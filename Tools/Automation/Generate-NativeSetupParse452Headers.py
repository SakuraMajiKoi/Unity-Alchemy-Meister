"""Owned setup-parser helpers; numeric metadata only."""
from pathlib import Path
import argparse,json,hashlib,subprocess,sys
r=Path.cwd();a=r/"Tools/Artifacts/CombatC3Animated";ap=argparse.ArgumentParser();ap.add_argument("--output-directory",required=True);out=(r/ap.parse_args().output_directory).resolve();assert out.is_relative_to(r/"Tools/Artifacts")
subprocess.run([sys.executable,str(r/"Tools/Automation/Generate-NativeStaticBook442Headers.py"),"--output-directory",str(out)],check=True)
rows=["#pragma once", "struct SetupParseSpan{unsigned start;size_t raw,length;const char*hash;};", "static const SetupParseSpan SetupParseSpans[]={"]
ms=[]
for name,status in (("NativeResidueParse449ClosedAudit","PASS_STATIC_NATIVE_RESIDUE_PARSE_AUDIT"),("NativeFloorParse451ClosedAudit","PASS_STATIC_NATIVE_FLOOR_PARSE_AUDIT")):
 m=json.loads((a/name/"audit.json").read_text(encoding="utf-8-sig"));assert m["status"]==status;ms.append(m)
 for pin in m["evidence"]:assert hashlib.sha256((r/pin["path"]).read_bytes()).hexdigest().upper()==pin["sha256"].upper()
 for s in m["spans"]:rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows += ["};", "struct SetupParseCall{unsigned instruction,target;size_t displacement;};", "static const SetupParseCall SetupParseCalls[]={"]
for m in ms:
 for c in m["directCalls"]:rows.append(f'{{{c["instruction"]}u,{c["target"]}u,{c["displacementOffset"]}u}},')
rows += ["};"]
(out/"setup_parse_audit452.h").write_text("\n".join(rows)+"\n",encoding="utf-8")
print("PASS setup parser numeric metadata; no execution")
