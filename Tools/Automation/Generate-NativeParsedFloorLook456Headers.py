"""Frozen native parsed residue-to-look composition; no proprietary payload."""
from pathlib import Path
import argparse,json,hashlib,subprocess,sys
r=Path.cwd();a=r/"Tools/Artifacts/CombatC3Animated";ap=argparse.ArgumentParser();ap.add_argument("--output-directory",required=True);out=(r/ap.parse_args().output_directory).resolve();assert out.is_relative_to(r/"Tools/Artifacts")
def verify(p):assert hashlib.sha256((r/p["path"]).read_bytes()).hexdigest().upper()==p["sha256"].upper()
for name,status in (("NativeResidueLook448Acceptance.json","PASS_SCOPED_NATIVE_RESIDUE_LOOK_ORACLE"),("NativeSetupParse452Acceptance.json","PASS_SCOPED_NATIVE_SETUP_PARSE_ORACLE")):
 m=json.loads((a/name).read_text(encoding="utf-8-sig"));assert m["status"]==status
 for section in ("sources","static","reports","regressions","dependencies"):
  for p in m[section]:verify(p)
subprocess.run([sys.executable,str(r/"Tools/Automation/Generate-NativeResidueLook448Headers.py"),"--output-directory",str(out)],check=True)
b=json.loads((a/"NativeSetupParse452HeaderBuild/identity.json").read_text(encoding="utf-8-sig"));p=next(p for p in b["generatedIncludes"] if p["path"].endswith("/setup_parse_audit452.h"));verify(p);(out/"setup_parse_audit452.h").write_bytes((r/p["path"]).read_bytes())
s=(r/"Tools/Native/CodecOverlapOracle/codec_residue_lookup_oracle.cpp").read_text(encoding="utf-8").split("int wmain(",1)[0];(out/"residue448_helpers.h").write_text(s,encoding="utf-8")
s=(r/"Tools/Native/CodecOverlapOracle/codec_setup_parse_oracle.cpp").read_text(encoding="utf-8").split("int wmain(",1)[0];s="\n".join(line for line in s.splitlines() if not line.startswith("#include"));(out/"setup452_helpers.h").write_text('#include "setup_parse_audit452.h"\n'+s+"\n",encoding="utf-8")
print("PASS frozen452 parser and448 lookup helper composition; no execution")

subprocess.run([sys.executable,str(r/"Tools/Automation/Generate-NativeFloorLook446Headers.py"),"--output-directory",str(out)],check=True)
