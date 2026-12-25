# Read-only check that a scratch copy is independent of the project, before an agent changes anything in it
# (user decision 2026-12-25). Usage: python -I -B Tools/Automation/Check-ScratchCopy.py FOLDER [FOLDER ...]
import os, subprocess, sys
WORK = os.path.normcase(os.path.realpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')))
def inside(path, root):
    path, root = os.path.normcase(os.path.realpath(path)), os.path.normcase(os.path.realpath(root))
    return path == root or path.startswith(root + os.sep)
def git(folder, *args):
    r = subprocess.run(['git', '-C', folder, *args], capture_output=True, text=True, encoding='utf-8', errors='replace', timeout=20)
    return r.stdout.strip() if r.returncode == 0 else ''
def check(folder):
    if not os.path.isdir(folder): return ['folder does not exist']
    if inside(folder, WORK) or inside(WORK, folder): return ['lies in the project or contains it']
    bad = []
    top = git(folder, 'rev-parse', '--show-toplevel')
    if top:
        if os.path.normcase(os.path.realpath(top)) != os.path.normcase(os.path.realpath(folder)): bad.append('git belongs to another folder: ' + top)
        own = git(folder, 'rev-parse', '--absolute-git-dir')
        common = git(folder, 'rev-parse', '--path-format=absolute', '--git-common-dir')
        for name, path in (('git folder', own), ('shared git folder', common)):
            if not path or not inside(path, folder): bad.append(name + ' lies outside: ' + (path or 'unknown'))
        alt = os.path.join(common, 'objects', 'info', 'alternates')
        if common and os.path.exists(alt): bad.append('borrows objects from: ' + open(alt, encoding='utf-8').read().strip())
        for key in ('core.worktree', 'core.hooksPath'):
            if git(folder, 'config', '--get', key): bad.append(key + ' is set')
        for line in git(folder, 'remote', '-v').splitlines():
            url = line.split('\t', 1)[-1].rsplit(' ', 1)[0]
            if '://' in url or '@' in url or inside(url, WORK): bad.append('remote leads out: ' + line)
    for base, dirs, files in os.walk(folder):
        if '.git' in dirs: dirs.remove('.git')
        for d in list(dirs):
            p = os.path.join(base, d)
            if os.path.islink(p) or os.path.isjunction(p):
                dirs.remove(d)
                if not inside(p, folder): bad.append('link leads out: ' + p)
        for f in files:
            p = os.path.join(base, f)
            if os.path.islink(p) and not inside(p, folder): bad.append('link leads out: ' + p)
    return bad
wrong = 0
for folder in sys.argv[1:] or sys.exit('name at least one folder'):
    bad = check(folder); wrong += bool(bad)
    print(('NOT ISOLATED ' if bad else 'ISOLATED ') + folder + ''.join('\n    ' + b for b in dict.fromkeys(bad)))
sys.exit(bool(wrong))
