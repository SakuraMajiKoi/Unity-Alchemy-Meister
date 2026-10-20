"""Development runner for one canonical CombatBoundaryProbe route run (exploration, not acceptance).

Builds the probe once (Debug), refuses to run a stale binary after a failed build, runs the requested route mode into a fresh
artifact directory with a timeout, and records identity, timing and the stop in <out>/run.json plus one line in the shared ledger
Tools/Artifacts/Workflow/route-runs.jsonl (build time, wall time, exit, stop). Failed runs are kept; nothing is deleted.

Usage:
  python Tools/Automation/Run-ProbeRoute.py --mode native-field-turns527 --out Tools/Artifacts/CombatC3Animated/NativeBattle528Explore3
  python Tools/Automation/Run-ProbeRoute.py --mode native-concat193 --out Tools/Artifacts/... --synthetic   (3-argument synthetic modes)
Options: --no-build (reuse the current binary; its hash is still recorded), --timeout SECONDS (default 3600), --note TEXT.

Acceptance runs keep using the Test-*.ps1 scripts (two repeats, protected-file and binary checks). See Doc/DevelopmentTestWorkflow.md.
"""
import argparse
import datetime
import hashlib
import json
import os
import subprocess
import sys
import time

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PROBE_DIR = os.path.join(ROOT, "Tools", "Probes", "CombatBoundaryProbe")
DLL = os.path.join(PROBE_DIR, "bin", "Debug", "net8.0", "CombatBoundaryProbe.dll")
ART = os.path.join(ROOT, "Tools", "Artifacts", "CombatC3Animated")
WORKER = os.path.join(ART, "OggCodecWorker489Final", "Build", "kamidori_ogg_codec_worker489.exe")
WORKER_SHA = "E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B"
CODEC = os.path.join(ART, "ManagedOgg384Final", "x86", "ogg_codec_candidate382.dll")
LEDGER = os.path.join(ROOT, "Tools", "Artifacts", "Workflow", "route-runs.jsonl")


def sha256(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for block in iter(lambda: f.read(1 << 20), b""):
            h.update(block)
    return h.hexdigest().upper()


def summary(out):
    """The route's own stop record, from whichever route output exists (newest milestone first)."""
    for name in ("field-turns527.json", "field-keys526.json", "field-keys526-early.json", "native-gamestart523-select.json"):
        path = os.path.join(out, name)
        if os.path.exists(path):
            try:
                d = json.load(open(path, encoding="utf-8-sig"))
            except ValueError:
                continue
            return {"file": name, "status": d.get("status"), "gsError": d.get("gsError"), "gsErrorAt": d.get("gsErrorAt")}
    return None


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--mode", required=True)
    ap.add_argument("--out", required=True)
    ap.add_argument("--no-build", action="store_true")
    ap.add_argument("--synthetic", action="store_true", help="3-argument mode (root, out, --mode)")
    ap.add_argument("--timeout", type=int, default=3600)
    ap.add_argument("--note", default="")
    a = ap.parse_args()
    out = os.path.abspath(os.path.join(ROOT, a.out))
    if os.path.exists(out):
        sys.exit(f"refusing to reuse existing artifact directory {out} (evidence is never overwritten)")
    record = {"started": datetime.datetime.now().isoformat(timespec="seconds"), "mode": a.mode, "out": os.path.relpath(out, ROOT).replace("\\", "/"), "note": a.note}
    build_s = 0.0
    if not a.no_build:
        t = time.time()
        b = subprocess.run(["dotnet", "build", "-c", "Debug", "-nologo", "-v", "q"], cwd=PROBE_DIR, capture_output=True, text=True)
        build_s = time.time() - t
        errors = [l for l in b.stdout.splitlines() if " error " in l]
        record["build"] = {"seconds": round(build_s, 1), "exit": b.returncode, "errors": errors[:20]}
        if b.returncode != 0:
            os.makedirs(out)
            record["result"] = "BUILD_FAILED_NOT_RUN"
            json.dump(record, open(os.path.join(out, "run.json"), "w"), indent=1)
            append(record)
            print("BUILD FAILED; probe not run (no stale binary):", *errors[:5], sep="\n  ")
            return 2
    record["probe"] = {"sha256": sha256(DLL), "mtime": datetime.datetime.fromtimestamp(os.path.getmtime(DLL)).isoformat(timespec="seconds")}
    os.makedirs(out)
    args = ["dotnet", DLL, ROOT, out, "--" + a.mode] + ([] if a.synthetic else [WORKER, WORKER_SHA, CODEC])
    t = time.time()
    with open(os.path.join(out, "stdout.log"), "w") as so, open(os.path.join(out, "stderr.log"), "w") as se:
        try:
            p = subprocess.run(args, cwd=ROOT, stdout=so, stderr=se, timeout=a.timeout)
            code = p.returncode
        except subprocess.TimeoutExpired:
            code = "timeout"
    record["wallSeconds"] = round(time.time() - t, 1)
    record["exit"] = code
    if sha256(DLL) != record["probe"]["sha256"]:
        record["probeChangedDuringRun"] = True  # evidence invalid: the binary was replaced while running
    timing = os.path.join(out, "native-scenario506-preparation-timing.json")
    if os.path.exists(timing):
        record["preparationMs"] = {k: v for k, v in json.load(open(timing, encoding="utf-8-sig")).items() if k.endswith("Ms")}
    record["stop"] = summary(out)
    err = open(os.path.join(out, "stderr.log"), encoding="utf-8", errors="replace").read().strip().splitlines()
    record["stderrFirst"] = err[0][:400] if err else None
    record["result"] = "PASS" if code == 0 else "FAIL"
    json.dump(record, open(os.path.join(out, "run.json"), "w"), indent=1)
    append(record)
    print(f"{record['result']} exit={code} wall={record['wallSeconds']}s build={round(build_s, 1)}s stop={record['stop']}")
    return 0 if code == 0 else 1


def append(record):
    os.makedirs(os.path.dirname(LEDGER), exist_ok=True)
    with open(LEDGER, "a", encoding="utf-8") as f:
        f.write(json.dumps(record, separators=(",", ":")) + "\n")


if __name__ == "__main__":
    sys.exit(main())
