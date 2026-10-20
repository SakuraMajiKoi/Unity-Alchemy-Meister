"""Manage Ported Game/config.ini: which Append, Patch and Mods layers the port loads.

Layers load in the order Append -> Patch -> Mods (later kinds override earlier ones; inside a kind, earlier lines win):
  Append  built-in: Original:APPENDnn = APPENDnn.AAI inside "Original Game/Kamidori"; external: Ported Game/Append/<name>
  Patch   built-in: Original:Patch    = the loose patch files inside "Original Game/Kamidori"; external: Ported Game/Patch/<name>
  Mods    external only: Ported Game/Mods/<name>
Every external folder needs an info.ini naming the games it applies to:
  [Info]
  Name = My translation fix
  Games = Kamidori

Usage (run from anywhere; edits the config.ini next to this script):
  python config.py                     show every detected layer and what loads
  python config.py all on|off          master switch (off = base game only)
  python config.py enable NAME [...]   enable layers (KIND/NAME when a name exists in several kinds, e.g. mods/MyFix)
  python config.py disable NAME [...]  disable layers
  python config.py enable --every      enable every listed layer that can load (disable --every for the reverse)
  python config.py sync                list newly found layers (built-in on, external off); drop entries whose layer is gone
  python config.py up NAME | down NAME move a layer one place higher or lower in priority inside its kind

The port reads config.ini once at startup and only loads layers listed as enabled. It refuses to start on errors such as an
enabled folder without a valid info.ini, an append namespace mounted twice, or a layer that is a byte copy of another
enabled layer; this script refuses to create those states. config.ini is rewritten in a canonical layout (comments are not kept).
"""
import hashlib
import os
import struct
import sys

# KAMIDORI_PORT_HOME points the script at another Ported Game folder (used by tests); normally the folder of this script.
HERE = os.environ.get("KAMIDORI_PORT_HOME") or os.path.dirname(os.path.abspath(__file__))
CONFIG = os.path.join(HERE, "config.ini")
GAME_ID = "Kamidori"
GAME = os.path.join(HERE, "Original Game", GAME_ID)
KINDS = ("append", "patch", "mods")
TITLES = {"append": "Append", "patch": "Patch", "mods": "Mods"}
FOLDERS = {k: os.path.join(HERE, TITLES[k]) for k in KINDS}
BUILTIN = "Original:"
BUILTIN_PATCH = BUILTIN + "Patch"
TRUE = {"true", "1", "yes", "on"}
FALSE = {"false", "0", "no", "off"}


def fail(message):
    print("error: " + message, file=sys.stderr)
    sys.exit(2)


# ---------------------------------------------------------------- SYS4 index reading (names and namespaces only)

def lzss(data, size):
    out, window, wpos, i, flags = bytearray(), bytearray(4096), 4096 - 18, 0, 0
    while i < len(data) and len(out) < size:
        flags >>= 1
        if not flags & 0x100:
            flags = data[i] | 0xFF00
            i += 1
        if flags & 1:
            out.append(data[i]); window[wpos] = data[i]; wpos = (wpos + 1) % 4096; i += 1
            continue
        if i + 1 >= len(data):
            break
        pos, length = data[i] | ((data[i + 1] & 0xF0) << 4), (data[i + 1] & 0x0F) + 3
        i += 2
        for k in range(length):
            if len(out) >= size:
                break
            b = window[(pos + k) % 4096]
            out.append(b); window[wpos] = b; wpos = (wpos + 1) % 4096
    return bytes(out)


def read_index(path):
    """Return (archives, entry names) of an S4IC/S4AC index, like Sys4IndexReader.Read."""
    data = open(path, "rb").read()
    if data[:4] not in (b"S4IC", b"S4AC"):
        raise ValueError(f"{path}: not a SYS4 index")
    for off in range(8, min(len(data) - 12, 0x400), 4):
        a, b, c = struct.unpack_from("<III", data, off)
        rest = len(data) - off - 12
        if a == b and 0 < a < 0x10000000 and 0 < c <= rest and rest - c < 0x40:
            blob = lzss(data[off + 12:off + 12 + c], a)
            break
    else:
        raise ValueError(f"{path}: compression header not found")
    count = struct.unpack_from("<I", blob, 0)[0]
    archives = [blob[4 + i * 256:4 + (i + 1) * 256].split(b"\0")[0].decode("ascii") for i in range(count)]
    base = 4 + count * 256
    names = [blob[base + 4 + i * 80:base + 4 + i * 80 + 64].split(b"\0")[0].decode("ascii")
             for i in range(struct.unpack_from("<I", blob, base)[0])]
    return archives, names


def append_indexes(directory):
    """Top-level S4AC *.AAI files: {stem: (path, namespace)} (namespace word at header offset 0x108)."""
    found = {}
    if os.path.isdir(directory):
        for name in sorted(os.listdir(directory), key=str.lower):
            path = os.path.join(directory, name)
            if name.lower().endswith(".aai") and os.path.isfile(path):
                head = open(path, "rb").read(0x10C)
                if head[:4] == b"S4AC" and len(head) == 0x10C:
                    found[os.path.splitext(name)[0]] = (path, struct.unpack_from("<i", head, 0x108)[0])
    return found


def append_namespace(name):
    if len(name) < 4 or name[0] != "$":
        return 0
    close = name.find("$", 1)
    digits = name[1:close] if 2 <= close <= 4 else ""
    return int(digits) if digits.isdigit() and 1 <= int(digits) <= 255 else 0


def builtin_patch_files(game):
    """Loose patch files of the game folder, as PortLayerConfiguration.BuiltInPatchFiles."""
    index = os.path.join(game, "SYS4INI.BIN")
    base = {n.lower() for n in read_index(index)[1]} if os.path.exists(index) else set()
    result = []
    for top, _, files in os.walk(game):
        for name in files:
            rel = os.path.relpath(os.path.join(top, name), game).replace("\\", "/")
            if rel.lower().startswith("patch/") or ("/" not in rel and (
                    name.lower().endswith(".aroduc") or append_namespace(name) > 0 or name.lower() in base)):
                result.append(os.path.join(top, name))
    return result


# ---------------------------------------------------------------- layers

class Layer:
    def __init__(self, kind, name):
        self.kind, self.name = kind, name
        self.builtin = name.startswith(BUILTIN)
        self.root = GAME if self.builtin else os.path.join(FOLDERS[kind], name)
        self.problem, self.games, self.title, self.mounts = None, [], "", []
        if self.builtin:
            if kind == "patch":
                self.title = "loose patch files in Original Game/" + GAME_ID
                if not os.path.isdir(GAME):
                    self.problem = "game folder missing"
            else:
                found = append_indexes(GAME).get(name[len(BUILTIN):])
                if found is None:
                    self.problem = f"{name[len(BUILTIN):]}.AAI not found in Original Game/{GAME_ID}"
                else:
                    self.mounts = [found]
                    self.title = os.path.basename(found[0])
            return
        if not os.path.isdir(self.root):
            self.problem = "folder missing"
            return
        info = os.path.join(self.root, "info.ini")
        if not os.path.exists(info):
            self.problem = "no info.ini naming its games"
            return
        try:
            self.games, self.title = read_info(info)
        except ValueError as e:
            self.problem = str(e)
            return
        if GAME_ID.lower() not in (g.lower() for g in self.games):
            self.problem = "for other games: " + ", ".join(self.games)
            return
        if kind == "append":
            self.mounts = list(append_indexes(self.root).values())

    def key(self):
        return f"{self.kind}/{self.name}"

    def files(self):
        """{relative lower-case path: absolute path} of the content this layer contributes (for copy detection)."""
        out = {}
        if self.builtin and self.kind == "patch":
            paths = builtin_patch_files(GAME)
        elif self.builtin:
            paths = []
            for path, _ in self.mounts:
                paths.append(path)
                paths += [os.path.join(os.path.dirname(path), a) for a in read_index(path)[0]]
        else:
            paths = [os.path.join(t, f) for t, _, fs in os.walk(self.root) for f in fs]
        for path in paths:
            rel = os.path.relpath(path, self.root).replace("\\", "/").lower()
            if self.builtin or rel != "info.ini":
                out[rel] = path
        return out


def read_info(path):
    section, games, title = None, None, ""
    with open(path, encoding="utf-8-sig") as f:
        for number, raw in enumerate(f, 1):
            line = raw.strip()
            if not line or line[0] in ";#":
                continue
            if line.startswith("["):
                if not line.endswith("]"):
                    raise ValueError(f"info.ini line {number}: malformed section header")
                section = line[1:-1].strip().lower()
                continue
            if "=" not in line or line.index("=") == 0:
                raise ValueError(f"info.ini line {number}: expected key = value")
            key, value = (p.strip() for p in line.split("=", 1))
            if section != "info":
                continue
            if key.lower() == "games":
                if games is not None:
                    raise ValueError(f"info.ini line {number}: Games listed twice")
                games = [g.strip() for g in value.split(";")[0].split("#")[0].split(",") if g.strip()]
            elif key.lower() == "name":
                title = value
    if not games:
        raise ValueError("info.ini: [Info] Games = <game,...> is required")
    return games, title


def same_content(a, b):
    fa, fb = a.files(), b.files()
    if not fa or fa.keys() != fb.keys() or any(os.path.getsize(fa[k]) != os.path.getsize(fb[k]) for k in fa):
        return False
    digest = lambda p: hashlib.sha256(open(p, "rb").read()).digest()
    return all(digest(fa[k]) == digest(fb[k]) for k in fa)


def detected():
    """Every layer present on disk: built-ins in the game folder and external folders, per kind."""
    found = {k: [] for k in KINDS}
    found["append"] += [BUILTIN + stem for stem in append_indexes(GAME)]
    if os.path.isdir(GAME) and builtin_patch_files(GAME):
        found["patch"].append(BUILTIN_PATCH)
    for kind in KINDS:
        if os.path.isdir(FOLDERS[kind]):
            found[kind] += sorted((d for d in os.listdir(FOLDERS[kind]) if os.path.isdir(os.path.join(FOLDERS[kind], d))), key=str.lower)
    return found


# ---------------------------------------------------------------- config.ini

def parse_bool(value, where):
    v = value.split(";")[0].split("#")[0].strip().lower()
    if v in TRUE:
        return True
    if v in FALSE:
        return False
    fail(f"{where}: '{value.strip()}' is not true/false")


def check_name(kind, name, where):
    if name.startswith(BUILTIN):
        local = name[len(BUILTIN):]
        if kind == "mods" or (kind == "patch" and local.lower() != "patch") or not local or set('/\\:') & set(local):
            fail(f"{where}: '{name}' is not a built-in {TITLES[kind]} layer")
        return
    if not name or name in (".", "..") or set('/\\:<>"|?*') & set(name) or name.endswith((".", " ")):
        fail(f"{where}: '{name}' is not a plain folder name inside {TITLES[kind]}")


def defaults():
    found = detected()
    return {"enabled": True, "append": [[n, True] for n in found["append"] if n.startswith(BUILTIN)],
            "patch": [[n, True] for n in found["patch"] if n.startswith(BUILTIN)], "mods": [], "default": True}


def load():
    if not os.path.exists(CONFIG):
        return defaults()
    config = {"enabled": True, "append": [], "patch": [], "mods": [], "default": False}
    section, seen, legacy = None, set(), False
    with open(CONFIG, encoding="utf-8-sig") as f:
        lines = list(f)
    if any(line.strip().lower() == "[modfolders]" for line in lines):
        legacy = True  # first-stage mods.py format: [Mods] Enabled/EnglishPatch + [ModFolders]
    for number, raw in enumerate(lines, 1):
        line = raw.strip()
        where = f"config.ini line {number}"
        if not line or line[0] in ";#":
            continue
        if line.startswith("["):
            if not line.endswith("]"):
                fail(f"{where}: malformed section header")
            section = line[1:-1].strip().lower()
            if section not in (("mods", "modfolders") if legacy else ("general",) + KINDS):
                fail(f"{where}: unknown section {line}")
            continue
        if "=" not in line or line.index("=") == 0:
            fail(f"{where}: expected key = value")
        if section is None:
            fail(f"{where}: key outside a section")
        key, value = line.split("=", 1)
        key, flag = key.strip(), parse_bool(value, where)
        if legacy:
            if section == "mods" and key.lower() == "enabled":
                config["enabled"] = flag
            elif section == "mods" and key.lower() == "englishpatch":
                config["patch"] = [[BUILTIN_PATCH, flag]]
            elif section == "modfolders":
                config["mods"].append([key, flag])
            else:
                fail(f"{where}: unknown key '{key}'")
            continue
        if section == "general":
            if key.lower() != "enabled":
                fail(f"{where}: unknown key '{key}' in [General]")
            config["enabled"] = flag
            continue
        check_name(section, key, where)
        if (section, key.lower()) in seen:
            fail(f"{where}: '{key}' listed twice in [{TITLES[section]}]")
        seen.add((section, key.lower()))
        config[section].append([key, flag])
    if legacy:
        config["append"] = [[n, True] for n in detected()["append"] if n.startswith(BUILTIN)]
        print("note: converted the first-stage config.ini format (mods.py) to [General]/[Append]/[Patch]/[Mods]")
    return config


def save(config):
    lines = [
        "; Kamidori port layer configuration. Edit with config.py or by hand; restart the port after changes.",
        "; Load order: Append, then Patch, then Mods (later kinds override earlier ones). Inside a section earlier lines win.",
        "; Only layers listed as true load. Original:... entries are built into Original Game/Kamidori; other names are",
        "; folders in Ported Game/Append, Ported Game/Patch or Ported Game/Mods with an info.ini listing Games = Kamidori.",
        "",
        "[General]",
        "; Master switch: false loads the base game only.",
        f"Enabled = {str(config['enabled']).lower()}",
    ]
    for kind in KINDS:
        lines += ["", f"[{TITLES[kind]}]"] + [f"{name} = {str(flag).lower()}" for name, flag in config[kind]]
    temp = CONFIG + ".tmp"
    with open(temp, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines) + "\n")
    os.replace(temp, CONFIG)


# ---------------------------------------------------------------- checks shared by status and commands

def enabled_layers(config):
    return [Layer(k, n) for k in KINDS for n, on in config[k] if on] if config["enabled"] else []


def conflicts(layers):
    """Double loading among enabled layers: (layer, message) pairs."""
    out, namespaces = [], {}
    for layer in layers:
        for path, ns in layer.mounts:
            if ns in namespaces:
                out.append((layer, f"append namespace {ns} already mounted by {namespaces[ns].key()}"))
            namespaces.setdefault(ns, layer)
    usable = [l for l in layers if l.problem is None]
    for i, a in enumerate(usable):
        for b in usable[i + 1:]:
            if (not a.builtin or not b.builtin) and same_content(a, b):
                out.append((b, f"byte copy of {a.key()}"))
    return out


def find(config, spec):
    kind, _, name = spec.rpartition("/") if "/" in spec else ("", "", spec)
    kind = kind.lower()
    if kind and kind not in KINDS:
        fail(f"unknown kind '{kind}' (append, patch or mods)")
    hits = [(k, e) for k in ([kind] if kind else KINDS) for e in config[k] if e[0].lower() == name.lower()]
    return hits


def status(config):
    print(f"config: {CONFIG}{' (missing: defaults)' if config.get('default') else ''}")
    print(f"game folder: {GAME}{'' if os.path.isdir(GAME) else '  (MISSING)'}")
    print(f"master switch: {'on' if config['enabled'] else 'off (base game only)'}")
    active = enabled_layers(config)
    clash = {l.key(): m for l, m in conflicts(active)}
    found = detected()
    for kind in KINDS:
        print(f"[{TITLES[kind]}]")
        if not config[kind]:
            print("  none listed")
        for priority, (name, flag) in enumerate(config[kind], 1):
            layer = Layer(kind, name)
            notes = [layer.title] if layer.title else []
            if layer.mounts:
                notes.append("namespace " + ",".join(str(ns) for _, ns in layer.mounts))
            if layer.problem:
                notes.append("PROBLEM: " + layer.problem)
            if layer.key() in clash:
                notes.append("PROBLEM: " + clash[layer.key()])
            loads = flag and config["enabled"] and not layer.problem and layer.key() not in clash
            print(f"  {priority}. {name}: {'enabled' if flag else 'disabled'}{' -> loads' if loads else ''}"
                  + (f"  ({'; '.join(notes)})" if notes else ""))
        listed = {n.lower() for n, _ in config[kind]}
        unlisted = [n for n in found[kind] if n.lower() not in listed]
        if unlisted:
            print("  not listed (never loaded; run 'config.py sync' or 'config.py enable NAME'): " + ", ".join(unlisted))
    if clash or any(l.problem for l in active):
        print("The port will refuse to start until the PROBLEM entries above are disabled or fixed.")


def main(argv):
    config = load()
    if not argv:
        status(config)
        return
    command, rest = argv[0].lower(), argv[1:]
    if command == "all":
        if len(rest) != 1 or rest[0].lower() not in TRUE | FALSE:
            fail("usage: config.py all on|off")
        config["enabled"] = rest[0].lower() in TRUE
    elif command in ("enable", "disable"):
        flag = command == "enable"
        if rest == ["--every"]:
            for kind in KINDS:
                for entry in config[kind]:
                    entry[1] = flag and Layer(kind, entry[0]).problem is None
        elif not rest:
            fail(f"usage: config.py {command} NAME [...] | --every")
        else:
            for spec in rest:
                hits = find(config, spec)
                if not hits and flag:
                    candidates = [(k, n) for k, ns in detected().items() for n in ns
                                  if n.lower() == spec.rpartition("/")[2].lower() and (("/" not in spec) or k == spec.split("/")[0].lower())]
                    if len(candidates) == 1:
                        kind, name = candidates[0]
                        config[kind].append([name, False])
                        hits = find(config, f"{kind}/{name}")
                if not hits:
                    fail(f"'{spec}' is not listed in config.ini" + (" and was not found on disk" if flag else ""))
                if len(hits) > 1:
                    fail(f"'{spec}' exists in several kinds; use " + " or ".join(f"{k}/{e[0]}" for k, e in hits))
                kind, entry = hits[0]
                if flag:
                    layer = Layer(kind, entry[0])
                    if layer.problem:
                        fail(f"{layer.key()} cannot load: {layer.problem}")
                    others = [l for l in enabled_layers(config) if l.key().lower() != layer.key().lower()]
                    for other, message in conflicts(others + [layer]):
                        if other is layer:  # the newly enabled layer is last, so conflicts are reported against it
                            fail(f"{layer.key()} cannot be enabled: {message}")
                entry[1] = flag
    elif command == "sync":
        found = detected()
        for kind in KINDS:
            present = {n.lower() for n in found[kind]}
            dropped = [n for n, _ in config[kind] if n.lower() not in present]
            config[kind] = [e for e in config[kind] if e[0].lower() in present]
            listed = {n.lower() for n, _ in config[kind]}
            config[kind] += [[n, n.startswith(BUILTIN)] for n in found[kind] if n.lower() not in listed]
            if dropped:
                print(f"removed [{TITLES[kind]}] entries whose layer is gone: " + ", ".join(dropped))
    elif command in ("up", "down"):
        if len(rest) != 1:
            fail(f"usage: config.py {command} NAME")
        hits = find(config, rest[0])
        if len(hits) != 1:
            fail(f"'{rest[0]}' is " + ("not listed" if not hits else "ambiguous; use KIND/NAME"))
        kind, entry = hits[0]
        items = config[kind]
        i = items.index(entry)
        j = i - 1 if command == "up" else i + 1
        if 0 <= j < len(items):
            items[i], items[j] = items[j], items[i]
    else:
        fail(f"unknown command '{command}' (run without arguments for status; see the top of config.py)")
    config["default"] = False
    save(config)
    status(config)


if __name__ == "__main__":
    main(sys.argv[1:])
