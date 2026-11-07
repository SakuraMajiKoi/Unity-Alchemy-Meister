"""Retain Story899 Unity timing evidence and judge the five normal active journals."""
from pathlib import Path
import csv
import hashlib
import json
import math
import re
import runpy

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "Tools/Artifacts/Save899/UnityBudgetB"
BUILD = ROOT / "Tools/Artifacts/Frontend576/CodexLoad899A"
RUNS = ROOT / "Tools/Artifacts/Frontend576"
TARGET = 16.67
HARD = 33.0


def read(path):
    return json.loads((ROOT / path).read_text(encoding="utf-8-sig"))


def sha(path):
    h = hashlib.sha256()
    with (ROOT / path).open("rb") as stream:
        for block in iter(lambda: stream.read(131072), b""):
            h.update(block)
    return h.hexdigest()


def require(condition, message):
    if not condition:
        raise RuntimeError("Unity budget ledger refused: " + message)


def parse_journal(path):
    count = partial = 0
    maximum = 0.0
    slow = []
    with (ROOT / path).open(encoding="utf-8-sig", newline="") as stream:
        for line_number, row in enumerate(csv.DictReader(stream, delimiter="\t"), 1):
            try:
                values = [float(row[k]) for k in ("intervalMs", "updateMs", "vmMs", "presentMs")]
                if row.get("frameGate") in (None, "") or not all(math.isfinite(x) for x in values):
                    raise ValueError("incomplete measurement")
            except (KeyError, TypeError, ValueError):
                partial += 1
                continue
            count += 1
            ms = max(values[0], values[1])
            maximum = max(maximum, ms)
            if ms > TARGET:
                slow.append(dict(frame=line_number, ms=ms, source=row.get("name"),
                                 offset=row.get("offset"), label=row.get("stopLabel"),
                                 frameGate=row.get("frameGate"), values=values))
    return dict(count=count, partial=partial, maximumMs=maximum, slow=slow,
                above33=sum(sample["ms"] >= HARD for sample in slow),
                completeMaximumKnown=False,
                maximumNote="Observed journal-row maximum only; no export guarantee proves a complete run maximum.")


def read_probe_log(path):
    first = None
    costs = []
    minimap = []
    first_re = re.compile(r"CANONICAL_RESTORE835_FIRST complete=(\d+) milliseconds=([0-9.]+)")
    cost_re = re.compile(r"CANONICAL_RESTORE835_COST milliseconds=([0-9.]+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True")
    minimap_re = re.compile(r"CANONICAL_MINIMAP863 stage=(\S+).*? captureMs=([0-9.]+)")
    # Only matched numeric/status records are retained; no unmatched log text is emitted.
    with (ROOT / path).open(encoding="utf-8-sig", errors="replace") as stream:
        for line in stream:
            match = first_re.search(line)
            if match:
                first = dict(complete=int(match[1]), milliseconds=float(match[2]))
            match = cost_re.search(line)
            if match:
                costs.append(dict(ms=float(match[1]), source=match[2], opcode=match[3], offset=int(match[4])))
            match = minimap_re.search(line)
            if match:
                minimap.append(dict(phase=match[1], ms=float(match[2])))
    return first, costs, minimap


names = {
    "story": "CodexLoad899StoryPlayerA",
    "workshop": "CodexLoad899WorkshopPlayerA",
    "field": "CodexLoad899FieldPlayerA",
    "map": "CodexLoad899MapPlayerA",
    "town": "CodexLoad899TownPlayerA",
}
expected = {
    "story": "PASS_ACTUAL_GUARDED_STORY_REPLACEMENT_AND_UNITY_GAMEPLAY",
    "workshop": "PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY",
    "field": "PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY",
    "map": "PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY",
    "town": "PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY",
}

# Refuse an existing destination and validate every exact run before creating artifacts.
require(not OUT.exists(), "UnityBudgetA already exists; immutable artifact would be overwritten")
build_identity = read("Tools/Artifacts/Frontend576/CodexLoad899A/execution.json")
require(build_identity.get("status") == "PASS" and not build_identity.get("violations"),
        "CodexLoad899A is not a clean build pass")
run_data = {}
for profile, name in names.items():
    folder = RUNS / name
    execution = read(folder.relative_to(ROOT).as_posix() + "/execution.json")
    intent = read(folder.relative_to(ROOT).as_posix() + "/intent.json")
    require(execution.get("status") == expected[profile], profile + " exact-run status")
    require(execution.get("ownedProcessRetired") is True and execution.get("changedPins") == [],
            profile + " process retirement/pin state")
    require(all(intent.get("buildIdentity", {}).get(k) == build_identity.get(k)
                for k in ("assemblySha256", "executableSha256")), profile + " build identity")
    run_data[profile] = dict(folder=folder, execution=execution, intent=intent)

field_b_name = "CodexLoad899FieldPlayerB"
field_b = RUNS / field_b_name
field_b_execution = read(field_b.relative_to(ROOT).as_posix() + "/execution.json")
field_b_intent = read(field_b.relative_to(ROOT).as_posix() + "/intent.json")
require(field_b_execution.get("status") == "PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY" and
        field_b_execution.get("ownedProcessRetired") is True and field_b_execution.get("changedPins") == [],
        "plain field PlayerB is not a completed clean Unity pass")
require(all(field_b_intent.get("buildIdentity", {}).get(k) == build_identity.get(k)
            for k in ("assemblySha256", "executableSha256")), "FieldPlayerB binary differs")
require("--canonical-minimap863-pixel-test" not in field_b_intent.get("command", []),
        "FieldPlayerB contains diagnostic minimap readbacks")

ledger = read("Doc/FrameBudgetLedger.json")
for profile, name in names.items():
    require((run_data[profile]["folder"] / "Player.log").is_file(), profile + " Player.log is missing")
    require((run_data[profile]["folder"] / "frame-journal.tsv").is_file(), profile + " oldTitle journal is missing")
    require((run_data[profile]["folder"] / "Reference/restore834-frame-journal.tsv").is_file(),
            profile + " restored journal is missing")
require((field_b / "Reference/restore834-frame-journal.tsv").is_file(), "FieldPlayerB active journal missing")

OUT.mkdir(exist_ok=False)
helper = runpy.run_path(str(ROOT / "Tools/Automation/Workflow-Hygiene.py"))
registry = helper["load"](ROOT, "Doc/WorkflowFailures.json")
records = []
occurrence_counter = 0


def record(title, data, scope, evidence, active_gate=False):
    global occurrence_counter
    require(not any(entry["title"] == title for entry in ledger["entries"]),
            "ledger entry already exists: " + title)
    safe_title = re.sub(r"[^A-Za-z0-9_.-]+", "_", title).strip("_")
    proof_path = OUT / (safe_title + "-budget-A.json")
    payload = dict(count=data["count"], slow=data["slow"], above33=data["above33"],
                   maximumMs=data["maximumMs"], partial=data["partial"],
                   completeMaximumKnown=data["completeMaximumKnown"],
                   maximumNote=data["maximumNote"], scope=scope,
                   evidence=[dict(path=path.relative_to(ROOT).as_posix(), sha256=sha(path)) for path in evidence])
    with proof_path.open("x", encoding="utf-8") as stream:
        json.dump(payload, stream, indent=2)
        stream.write("\n")
    ident = "FB-" + str(max(int(entry["id"].split("-")[1]) for entry in ledger["entries"]) + 1).zfill(3)
    entry = dict(id=ident, status="open", title=title, match=dict(driver=title), where=scope,
                 likelyCause="Cold setup, synchronization, readback, or host scheduling; attribution is incomplete.",
                 likelySolution="Reduce attributable cost while preserving complete presentation and state order; native and 2s acceptance remain open.",
                 failureIds=[], observations=[dict(run=proof_path.relative_to(ROOT).as_posix(),
                     ms=data["maximumMs"], note=json.dumps(dict(complete=data["count"], slow=len(data["slow"]),
                     above33=data["above33"], partial=data["partial"],
                     completeMaximumKnown=data["completeMaximumKnown"])))])
    # Each failure kind receives its own immutable occurrence file and hash.
    failure_kinds = []
    if data["above33"]:
        failure_kinds.append(("hard_gate", "At least one scoped complete measurement reached/exceeded 33 ms"))
    if data["partial"]:
        failure_kinds.append(("partial_rows", "One or more journal rows lack complete finite measurements"))
    for kind, detail in failure_kinds:
        occurrence_counter += 1
        occurrence = OUT / f"occurrence-{occurrence_counter:03d}-{safe_title}-{kind}.json"
        with occurrence.open("x", encoding="utf-8") as stream:
            json.dump(dict(title=title, kind=kind, detail=detail, evidenceRecord=proof_path.relative_to(ROOT).as_posix(),
                           maximumMs=data["maximumMs"], above33=data["above33"], partial=data["partial"],
                           scope=scope), stream, indent=2)
            stream.write("\n")
        ref_path = occurrence.relative_to(ROOT).as_posix()
        ref = dict(path=ref_path, sha256=sha(occurrence))
        raw = f"{title}:{kind}:observed={data['count']},above33={data['above33']},partial={data['partial']}"
        event = dict(test=title, build="CodexLoad899A", subsystem="performance",
                     classification=detail + "; scope retained in evidence",
                     normalized_signature=raw, raw_signature=raw, evidence=ref,
                     measurements=dict(maximumMs=data["maximumMs"], above33=data["above33"], partial=data["partial"]))
        entry["failureIds"].append(helper["record_failure"](ROOT, event, registry))
    ledger["entries"].append(entry)
    result = dict(name=title, ledger=ident, count=data["count"], slow=len(data["slow"]),
                  above33=data["above33"], maximumMs=data["maximumMs"], partial=data["partial"],
                  activeGate=active_gate, completeMaximumKnown=data["completeMaximumKnown"])
    records.append(result)
    return result


def journal_record(profile, rel, label, scope, active_gate=False):
    folder = run_data[profile]["folder"]
    journal = folder / rel
    data = parse_journal(journal.relative_to(ROOT).as_posix())
    data["partial"] = data["partial"]
    return record(names[profile] + " " + label, data, scope,
                  [journal, folder / "execution.json"], active_gate)


active_results = []
for profile in ("story", "workshop", "field", "map", "town"):
    folder = run_data[profile]["folder"]
    log_rel = (folder / "Player.log").relative_to(ROOT).as_posix()
    first, costs, minimap = read_probe_log(log_rel)
    require(first is not None and costs, profile + " lacks private precommit complete-cost records")
    require(first["complete"] > 0, profile + " private precommit first pass has no complete samples")
    private = dict(count=len(costs), slow=[dict(phase="privatePrecommit", **sample)
                 for sample in costs if sample["ms"] > TARGET],
                 above33=sum(sample["ms"] >= HARD for sample in costs),
                 maximumMs=max(sample["ms"] for sample in costs), partial=0,
                 completeMaximumKnown=False,
                 maximumNote="Sampled private cost records; a complete maximum is not guaranteed.")
    record(names[profile] + " private precommit probe", private,
           "Complete private CANONICAL_RESTORE835 candidate costs before replacement; cold/readback/upload included; diagnostic only.",
           [folder / "Player.log", folder / "execution.json"])
    # Retain the first marker as separate metadata in the execution records.
    records[-1]["firstComplete"] = first["complete"]
    records[-1]["firstMilliseconds"] = first["milliseconds"]
    if profile == "field":
        require(minimap, "FieldPlayerA lacks explicit minimap captureMs diagnostics")
        diagnostic = dict(count=len(minimap), slow=[dict(kind="minimapCapture", **x)
                          for x in minimap if x["ms"] > TARGET],
                          above33=sum(x["ms"] >= HARD for x in minimap),
                          maximumMs=max(x["ms"] for x in minimap), partial=0,
                          completeMaximumKnown=False,
                          maximumNote="Explicit sampled diagnostic readbacks only; may overlap active frame cost.")
        record(names[profile] + " minimap readback diagnostics", diagnostic,
               "Explicit --canonical-minimap863-pixel-test captureMs costs; diagnostic GPU readback, excluded from normal active gate.",
               [folder / "Player.log", folder / "execution.json"])
    elif minimap:
        raise RuntimeError(profile + " unexpectedly contains minimap pixel diagnostic captures")

    journal_record(profile, "frame-journal.tsv", "oldTitle journal",
                   "Every complete oldTitle row; setup/construction/loading scope, not gameplay gate.")
    active = journal_record(profile, "Reference/restore834-frame-journal.tsv", "restored journal",
                            "Every complete restored-update row. " +
                            ("FieldPlayerA includes explicit diagnostic readbacks and is excluded from normal active gate; all slow rows retained."
                             if profile == "field" else
                             "Normal active guarded Unity publication/action scope; all slow rows retained."),active_gate=profile!="field")
    if profile != "field":
        active_results.append(active)

# Same-build plain FieldPlayerB is the only normal Field performance source.
first, costs, minimap = read_probe_log((field_b / "Player.log").relative_to(ROOT).as_posix())
require(first is not None and costs and not minimap, "FieldPlayerB private markers missing or diagnostic capture present")
private_b = dict(count=first["complete"], slow=[dict(phase="privatePrecommit", **sample) for sample in costs if sample["ms"] > TARGET],
                 above33=sum(sample["ms"] >= HARD for sample in costs), maximumMs=max(sample["ms"] for sample in costs), partial=0,
                 completeMaximumKnown=False, maximumNote="First64plusallslow exported;complete fast maximum not established from samples alone.")
record(field_b_name + " private precommit probe", private_b,
       "Plain FieldB complete private candidate probe before replacement;cold/upload/readback scope,not normalactive performance.",
       [field_b / "Player.log", field_b / "execution.json"])
field_b_old = field_b / "frame-journal.tsv"
record(field_b_name + " oldTitle journal", parse_journal(field_b_old.relative_to(ROOT).as_posix()),
       "All complete plainFieldB oldTitle/startup/loadlisting rows,separate from representative active gameplay.",
       [field_b_old, field_b / "execution.json"])
field_b_journal = field_b / "Reference/restore834-frame-journal.tsv"
data = parse_journal(field_b_journal.relative_to(ROOT).as_posix())
field_b_result = record(field_b_name + " restored journal", data,
                        "Normal plain field mode on exact CodexLoad899A; no diagnostic minimap readbacks; complete active publication/action scope.",
                        [field_b_journal, field_b / "execution.json"], active_gate=True)
active_results.append(field_b_result)

require(len(active_results) == 5, "expected five normal active journals")
active_passed = all(result["count"] > 0 and result["partial"] == 0 and
                    result["maximumMs"] < HARD for result in active_results)

(ROOT / "Doc/FrameBudgetLedger.json").write_text(json.dumps(ledger, indent=2) + "\n", encoding="utf-8")
helper["save"](ROOT, "Doc/WorkflowFailures.json", registry)
runpy.run_path(str(ROOT / "Tools/Automation/Frame-Budget-Ledger.py"))["render"]()

result = dict(status="PASS_RETAINED_COMPLETE_MEASUREMENTS" if active_passed else
              "FAIL_ACTIVE_BUDGET_OR_COVERAGE", activeHardBudgetPassed=active_passed,
              activeJournals=[item["name"] for item in active_results], records=records,
              limits=("All exported slow observations, setup, private probes, FieldPlayerA readback diagnostics, and hard/partial failures retained. "
                      "Only five complete normal active journals determine activeHardBudgetPassed; no normal story presentation was agent-run. "
                      "Native timing, user comparison, 2s loading, whole-game performance, and C3 remain open."))
with (OUT / "execution.json").open("x", encoding="utf-8") as stream:
    json.dump(result, stream, indent=2)
    stream.write("\n")
if not active_passed:
    raise SystemExit(1)
