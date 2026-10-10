"""Numeric metadata for complete native mapping parser."""
from pathlib import Path
import argparse,json,hashlib,subprocess,sys
r=Path.cwd();a=r/"Tools/Artifacts/CombatC3Animated";ap=argparse.ArgumentParser();ap.add_argument("--output-directory",required=True);out=(r/ap.parse_args().output_directory).resolve();assert out.is_relative_to(r/"Tools/Artifacts")
subprocess.run([sys.executable,str(r/"Tools/Automation/Generate-NativeSetupParse452Headers.py"),"--output-directory",str(out)],check=True)
m=json.loads((a/"NativeMappingParse455CorrectedAudit/audit.json").read_text(encoding="utf-8-sig"));assert m["status"]=="PASS_STATIC_NATIVE_MAPPING_PARSE_AUDIT"
for p in m["evidence"]:assert hashlib.sha256((r/p["path"]).read_bytes()).hexdigest().upper()==p["sha256"].upper()
rows=["#pragma once","struct MappingParseSpan{unsigned start;size_t raw,length;const char*hash;};","static const MappingParseSpan MappingParseSpans[]={"]
for s in m["spans"]:rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows += ["};","struct MappingParseCall{unsigned instruction,target;size_t displacement;};","static const MappingParseCall MappingParseCalls[]={"]
for c in m["directCalls"]:rows.append(f'{{{c["instruction"]}u,{c["target"]}u,{c["displacementOffset"]}u}},')
rows += ["};"];(out/"mapping_parse_audit458.h").write_text("\n".join(rows)+"\n",encoding="utf-8")
print("PASS native mapping numeric metadata; no execution")
