"""Adopt five persistent original-save launchers after guarded Unity acceptance."""
from pathlib import Path
import hashlib
import json

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "Tools/Artifacts/Save899"
BUILD = ROOT / "Tools/Artifacts/Frontend576/CodexLoad899A"
HELPER = "Tools/Automation/Launch-OriginalSaveProfiles899.py"


def read(path):
    return json.loads((ROOT / path).read_text(encoding="utf-8-sig"))


def sha(path):
    return hashlib.sha256((ROOT / path).read_bytes()).hexdigest()


def require(condition, message):
    if not condition:
        raise RuntimeError("Adoption refused: " + message)


def create(path, value):
    with (ROOT / path).open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(value, stream, indent=2)
        stream.write("\n")


# All evidence checks happen before launcher backups or root launcher mutation.
verified = read("Tools/Artifacts/Save899/VerifiedA/execution.json")
require(verified.get("status") == "PASS_GUARDED_STORY_GAMESESSION_AND_SHARED_REGRESSIONS",
        "guarded full17stage verification is not accepted")
require(len(verified.get("stages", [])) == 17 and
        all(stage.get("exit") == 0 for stage in verified["stages"]) and verified.get("sourcePinsStable") is True,
        "VerifiedA must contain all 17 successful stages")

identity = read("Tools/Artifacts/Frontend576/CodexLoad899A/execution.json")
require(identity.get("status") == "PASS" and not identity.get("violations"),
        "CodexLoad899A build identity is not a clean PASS")
require(sha("Tools/Artifacts/Frontend576/CodexLoad899A/Build/KamidoriPort.exe") == identity["executableSha256"] and
        sha("Tools/Artifacts/Frontend576/CodexLoad899A/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll") == identity["assemblySha256"],
        "current executable/assembly differs from the exact verified binary")
require(not (OUT / "adopted-user-profiles-A.json").exists() and not (OUT / "PreviousLaunchers").exists(),
        "fresh adoption and backup paths required")
build_intent = read("Tools/Artifacts/Frontend576/CodexLoad899A/intent.json")
for item in build_intent.get("sources", []) + build_intent.get("protected", []):
    require(sha(item["path"]) == item["sha256"], "build pin changed: " + item["path"])

budget = read("Tools/Artifacts/Save899/UnityBudgetB/execution.json")
require(budget.get("activeHardBudgetPassed") is True,
        "UnityBudgetB activeHardBudgetPassed is not true")
regressions = read("Tools/Artifacts/Save899/UnityRegressionsA/execution.json")
require(regressions.get("status") == "PASS_SAME_BINARY_FOUR_EXISTING_PROFILE_REGRESSIONS",
        "same-binary four-profile Unity regressions are not accepted")

runs = {
    "story": "Tools/Artifacts/Frontend576/CodexLoad899StoryPlayerA",
    "workshop": "Tools/Artifacts/Frontend576/CodexLoad899WorkshopPlayerA",
    "field": "Tools/Artifacts/Frontend576/CodexLoad899FieldPlayerA",
    "map": "Tools/Artifacts/Frontend576/CodexLoad899MapPlayerA",
    "town": "Tools/Artifacts/Frontend576/CodexLoad899TownPlayerA",
}
expected_status = {
    "story": "PASS_ACTUAL_GUARDED_STORY_REPLACEMENT_AND_UNITY_GAMEPLAY",
    "workshop": "PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY",
    "field": "PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY",
    "map": "PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY",
    "town": "PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY",
}
executions = {}
for profile, folder in runs.items():
    execution = read(folder + "/execution.json")
    intent = read(folder + "/intent.json")
    require(execution.get("status") == expected_status[profile], profile + " Unity run status")
    require(execution.get("ownedProcessRetired") is True and
            execution.get("changedPins") == [], profile + " process/pin cleanup")
    require(all(intent.get("buildIdentity", {}).get(key) == identity.get(key)
                for key in ("assemblySha256", "executableSha256")),
            profile + " was not run on CodexLoad899A")
    executions[profile] = execution

# Reuse prior safe frame observations by comparing only recorded hashes in JSON.
# No PNG is opened, decoded, hashed, or displayed here.
prior = read("Tools/Artifacts/Save875/selected-integration-A.json")
prior_outcomes = prior["outcomes"]
current_outcomes = {name: executions[name]["outcome"] for name in
                    ("workshop", "field", "map", "town")}
for profile, key in (("workshop", "firstWorkshopSha256"), ("field", "firstFieldSha256"),
                     ("map", "firstMapSha256"), ("map", "sha256"), ("town", "sha256")):
    require(isinstance(current_outcomes[profile].get(key), str) and len(current_outcomes[profile][key]) == 64 and
            isinstance(prior_outcomes[profile].get(key), str) and len(prior_outcomes[profile][key]) == 64,
            "missing safe frame hash: " + profile + "/" + key)
unchanged = {
    "workshopFirst": current_outcomes["workshop"].get("firstWorkshopSha256") ==
                     prior_outcomes["workshop"].get("firstWorkshopSha256"),
    "fieldFirst": current_outcomes["field"].get("firstFieldSha256") ==
                  prior_outcomes["field"].get("firstFieldSha256"),
    "mapFirst": current_outcomes["map"].get("firstMapSha256") ==
                prior_outcomes["map"].get("firstMapSha256"),
    "mapTown": current_outcomes["map"].get("sha256") == prior_outcomes["map"].get("sha256"),
    "town": current_outcomes["town"].get("sha256") == prior_outcomes["town"].get("sha256"),
}
require(all(unchanged.values()), "a prior safe workshop/field/map/town frame hash changed")
story_outcome = executions["story"].get("outcome", {})
require(story_outcome.get("sha256") and
        "GUARDED" in executions["story"].get("status", ""),
        "story acceptance lacks guarded generated-black frame metadata")

# Current old launchers must still match the hashes pinned by the immutable 875 manifest.
old_manifest = read("Tools/Artifacts/Save875/adopted-user-profiles-A.json")
old_pin_by_path = {pin["path"]: pin["sha256"] for pin in old_manifest["pins"]}
wrappers = {
    "workshop": "Play Original Saves Workshop Mode Development.cmd",
    "field": "Play Original Saves Field Mode Development.cmd",
    "map": "Play Original Saves Map Mode Development.cmd",
    "town": "Play Original Saves Development.cmd",
    "story": "Play Original Saves Visual Novel Mode Development.cmd",
}
for profile in ("workshop", "field", "map", "town"):
    path = wrappers[profile]
    require(path in old_pin_by_path and sha(path) == old_pin_by_path[path],
            "existing launcher no longer matches pinned875 manifest: " + path)

input_root = "Ported Game/Saves/NativeImport710/InputsA/"
immutable_inputs = [input_root + path for path in (
    "SYS4REG.INI", "SAVE/SAVE.DAT", "SAVE/SAVE.BAK", "SAVE/SAVE01.DAT",
    "SAVE/SAVE02.DAT", "SAVE/SAVE05.DAT", "SAVE/SAVE32.DAT", "SAVE/SAVE66.DAT")]
for path in [HELPER, "Tools/Artifacts/Save899/UnityRegressionsA/execution.json",
             "Tools/Artifacts/Save899/UnityBudgetB/execution.json"] + immutable_inputs:
    require((ROOT / path).is_file(), "required pin input is missing: " + path)
for path in immutable_inputs:
    if path in old_pin_by_path:
        require(sha(path) == old_pin_by_path[path], "immutable875 input changed: " + path)
require(sha(input_root + "SAVE/SAVE66.DAT") == "81faf2ed71457d23e5fcfceaf7350e73d7e93bc31c6103a1f3fd8b999a0ae07f",
        "selected story fixture changed")

previous_rel = "Tools/Artifacts/Save899/PreviousLaunchers"
previous = ROOT / previous_rel
previous.mkdir(exist_ok=False)
for path in wrappers.values():
    launcher = ROOT / path
    if launcher.exists():
        with (previous / Path(path).name).open("xb") as stream:
            stream.write(launcher.read_bytes())

# Preserve the old town command's manual presentation/settings arguments and change
# only the executable, log placeholder, and profile-specific legacy mode flag.
base = list(read("Tools/Artifacts/Save875/adopted-user-profiles-A.json")["commands"]["town"])
base[0] = str(BUILD / "Build/KamidoriPort.exe")
base[base.index("-logFile") + 1] = str(OUT / "User-only-placeholder.log")
flags = {
    "workshop": "--canonical-original-workshop873",
    "field": "--canonical-original-field855",
    "map": "--canonical-original-map837",
    "town": None,
    "story": "--canonical-original-story897",
}
commands = {}
for profile, extra in flags.items():
    command = list(base)
    if extra:
        command.append(extra)
    if profile == "story":
        command.append("--user-original-story-presentation899")
    commands[profile] = command

for profile, path in wrappers.items():
    text = (
        "@echo off\r\n"
        "pushd \"%~dp0\"\r\n"
        "\"C:\\Python314\\python.exe\" -I -S -B -X utf8 \"" + HELPER.replace("/", "\\") +
        "\" --manifest Tools/Artifacts/Save899/adopted-user-profiles-A.json --profile " +
        profile + " %*\r\n"
        "set \"launch_status=%errorlevel%\"\r\n"
        "popd\r\n"
        "exit /b %launch_status%\r\n"
    )
    (ROOT / path).write_text(text, encoding="utf-8", newline="")

pins = [HELPER, "Tools/Artifacts/Save899/VerifiedA/execution.json",
        "Tools/Artifacts/Save899/UnityRegressionsA/execution.json",
        "Tools/Artifacts/Save899/UnityBudgetB/execution.json",
        "Tools/Artifacts/Save875/selected-integration-A.json"]
pins += [path + "/execution.json" for path in runs.values()]
pins += list(wrappers.values())
pins += immutable_inputs
manifest = {
    "status": "VERIFIED_SELECTED_PROFILES",
    "build": BUILD.relative_to(ROOT).as_posix(),
    "commands": commands,
    "verificationRuns": list(runs.values()),
    "pins": [dict(path=path, sha256=sha(path)) for path in pins],
    "unchangedPriorSafeFrames": unchanged,
    "scope": ("Five persistent development-only selected original-save profiles on exact899 binary; "
              "story is guarded for agent automation, with normal story presentation explicitly "
              "user-only. No test/driver/timed-exit args. Prior five launcher bytes preserved. "
              "Shipping saving remains disabled; unsupported slots/actions refused."),
}
create("Tools/Artifacts/Save899/adopted-user-profiles-A.json", manifest)
print("ADOPTED Save899 five user launchers; no player launched")
