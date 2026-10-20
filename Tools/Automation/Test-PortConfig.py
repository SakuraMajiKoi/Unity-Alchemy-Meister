"""End-to-end check of Ported Game/config.py on a synthetic Ported Game folder, cross-checked against the port.

Builds a throwaway home (Original Game/Kamidori with a synthetic SYS4INI.BIN, APPEND01.AAI and patch files, plus external
Append/Patch/Mods folders), runs config.py commands in it (KAMIDORI_PORT_HOME), and after every accepted change asks the
port's own PortLayerConfiguration (CombatBoundaryProbe --layer-config) whether it loads the result and which layers.
Never touches the real Ported Game folder; writes only below the artifact directory.

Usage: python Tools/Automation/Test-PortConfig.py <artifact-dir>
"""
import json
import os
import shutil
import struct
import subprocess
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
CONFIG_PY = os.path.join(ROOT, "Ported Game", "config.py")
PROBE = os.path.join(ROOT, "Tools", "Probes", "CombatBoundaryProbe", "bin", "Release", "net8.0", "CombatBoundaryProbe.dll")


def write_index(path, magic, ns, archive, files):
    """Synthetic S4IC/S4AC index (literal-only LZSS) plus its archive, as ModSystemTests.WriteIndex."""
    blob = bytearray(struct.pack("<I", 1) + archive.encode().ljust(256, b"\0") + struct.pack("<I", len(files)))
    content, offset = bytearray(), 0
    for name, text in files:
        data = text.encode()
        blob += name.encode().ljust(64, b"\0") + struct.pack("<IIII", 0, 0, offset, len(data))
        offset += len(data); content += data
    packed = bytearray()
    for i in range(0, len(blob), 8):
        packed += b"\xff" + blob[i:i + 8]
    header = bytearray(0x118)
    header[0:4] = magic.encode()
    struct.pack_into("<iIII", header, 0x108, ns, len(blob), len(blob), len(packed))
    os.makedirs(os.path.dirname(path), exist_ok=True)
    open(path, "wb").write(header + packed)
    open(os.path.join(os.path.dirname(path), archive), "wb").write(content)


def write(path, text):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    open(path, "w", newline="\n").write(text)


def main(out):
    home = os.path.join(out, "home")
    shutil.rmtree(home, ignore_errors=True)
    game = os.path.join(home, "Original Game", "Kamidori")
    write_index(os.path.join(game, "SYS4INI.BIN"), "S4IC", 0, "DATA1.ALF", [("BASE.BIN", "base")])
    write_index(os.path.join(game, "APPEND01.AAI"), "S4AC", 1, "APPEND01.ALF", [("$1$AUTORUN.BIN", "a1")])
    write(os.path.join(game, "patch", "X.BIN"), "patch"); write(os.path.join(game, "BASE.BIN"), "patched-base")
    write(os.path.join(game, "$1$AUTORUN.BIN"), "patched-a1"); write(os.path.join(game, "SYS4RK.BIN"), "base-loose")
    info = lambda d, games: write(os.path.join(home, d, "info.ini"), f"[Info]\nName = {d}\nGames = {games}\n")
    write_index(os.path.join(home, "Append", "E", "EXTRA.AAI"), "S4AC", 2, "EXTRA.ALF", [("$2$AUTORUN.BIN", "a2")]); info("Append/E", "Kamidori")
    write_index(os.path.join(home, "Append", "Dup", "DUP.AAI"), "S4AC", 1, "DUP.ALF", [("$1$OTHER.BIN", "o")]); info("Append/Dup", "Kamidori")
    write(os.path.join(home, "Patch", "P", "BASE.BIN"), "p"); info("Patch/P", "Kamidori")
    for rel in ("patch/X.BIN", "BASE.BIN", "$1$AUTORUN.BIN"):
        dst = os.path.join(home, "Patch", "Copy", rel); os.makedirs(os.path.dirname(dst), exist_ok=True); shutil.copy(os.path.join(game, rel), dst)
    info("Patch/Copy", "Kamidori")
    write(os.path.join(home, "Mods", "M", "BASE.BIN"), "m"); info("Mods/M", "Kamidori")
    write(os.path.join(home, "Mods", "P", "BASE.BIN"), "mp"); info("Mods/P", "Kamidori")  # same name as Patch/P
    write(os.path.join(home, "Mods", "NoInfo", "BASE.BIN"), "n")
    write(os.path.join(home, "Mods", "Foreign", "BASE.BIN"), "f"); info("Mods/Foreign", "OtherGame")

    env = dict(os.environ, KAMIDORI_PORT_HOME=home)
    results, failures = [], []

    def port():
        line = subprocess.run(["dotnet", PROBE, home, os.path.join(out, "probe"), "--layer-config"], capture_output=True, text=True, timeout=120).stdout.strip()
        return line

    def step(args, expect_ok, expect_port=None, expect_text=None):
        r = subprocess.run([sys.executable, "-I", CONFIG_PY] + args, capture_output=True, text=True, env=env, timeout=120)
        ok = r.returncode == 0
        verdict = port()
        good = ok == expect_ok and (expect_port is None or verdict == expect_port) and (expect_text is None or expect_text in r.stdout + r.stderr)
        results.append({"args": args, "exit": r.returncode, "port": verdict, "pass": good, "stdout": r.stdout, "stderr": r.stderr})
        if not good:
            failures.append(results[-1])

    step([], True, "LOADS append=[Original:APPEND01] patch=[Original:Patch] mods=[]", "(missing: defaults)")
    step(["sync"], True, "LOADS append=[Original:APPEND01] patch=[Original:Patch] mods=[]", "2. Dup: disabled")  # externals added disabled
    step(["enable", "M"], True, "LOADS append=[Original:APPEND01] patch=[Original:Patch] mods=[M]")
    step(["enable", "P"], False, None, "several kinds")
    step(["enable", "patch/P"], True, "LOADS append=[Original:APPEND01] patch=[Original:Patch,P] mods=[M]")
    step(["up", "patch/P"], True, "LOADS append=[Original:APPEND01] patch=[Original:Patch,P] mods=[M]")  # passes disabled Copy
    step(["up", "patch/P"], True, "LOADS append=[Original:APPEND01] patch=[P,Original:Patch] mods=[M]")
    step(["enable", "NoInfo"], False, None, "no info.ini")
    step(["enable", "Foreign"], False, None, "for other games")
    step(["enable", "Dup"], False, None, "namespace 1 already mounted")
    step(["enable", "Copy"], False, None, "byte copy of patch/Original:Patch")
    step(["disable", "Original:Patch"], True, "LOADS append=[Original:APPEND01] patch=[P] mods=[M]")
    step(["enable", "Copy"], True, "LOADS append=[Original:APPEND01] patch=[P,Copy] mods=[M]")
    step(["enable", "Original:Patch"], False, None, "byte copy of patch/Copy")
    step(["enable", "E"], True, "LOADS append=[Original:APPEND01,E] patch=[P,Copy] mods=[M]")
    step(["all", "off"], True, "LOADS append=[] patch=[] mods=[]")
    step(["all", "on"], True, "LOADS append=[Original:APPEND01,E] patch=[P,Copy] mods=[M]")
    step(["disable", "--every"], True, "LOADS append=[] patch=[] mods=[]")
    # Hand edits that config.py would refuse: the port must refuse them too.
    cfg = os.path.join(home, "config.ini")
    for text, expect in [("[Append]\nOriginal:APPEND01 = true\nDup = true\n", "REFUSES InvalidDataException: Append namespace 1 is mounted twice"),
                         ("[Mods]\nNoInfo = true\n", "REFUSES FileNotFoundException: Layer has no info.ini"),
                         ("[Mods]\nForeign = true\n", "REFUSES InvalidDataException:"),
                         ("[Patch]\nOriginal:Patch = true\nCopy = true\n", "REFUSES InvalidDataException: 'Copy' is a copy of 'Original:Patch'"),
                         ("[Mods]\nEnabled = true\nEnglishPatch = true\n[ModFolders]\n", "REFUSES InvalidDataException:")]:
        open(cfg, "w").write(text)
        verdict = port()
        good = verdict.startswith(expect)
        results.append({"handEdit": text, "port": verdict, "pass": good})
        if not good:
            failures.append(results[-1])
    # First-stage format migration by config.py.
    open(cfg, "w").write("[Mods]\nEnabled = true\nEnglishPatch = false\n[ModFolders]\nM = true\n")
    step(["sync"], True, "LOADS append=[Original:APPEND01] patch=[] mods=[M]", "converted the first-stage")

    summary = {"status": "PASS" if not failures else "FAIL", "steps": len(results), "failures": len(failures),
               "scope": "config.py commands and port PortLayerConfiguration verdicts on a synthetic Ported Game folder; no Unity/player run"}
    os.makedirs(out, exist_ok=True)
    json.dump({"summary": summary, "results": results}, open(os.path.join(out, "port-config-tests.json"), "w"), indent=1)
    print(json.dumps(summary))
    for f in failures:
        print(json.dumps(f, indent=1))
    return 0 if not failures else 1


if __name__ == "__main__":
    sys.exit(main(os.path.abspath(sys.argv[1])))
