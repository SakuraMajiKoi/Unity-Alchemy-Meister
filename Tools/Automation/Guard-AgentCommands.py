# Blocks destructive shell commands of Claude and all its subagents before they run (user decision 2026-12-25).
# PreToolUse hook in .claude/settings.json; reads the tool call as JSON on stdin. Exit 0 = continue, exit 2 = blocked.
# It judges the command text, so a mere mention (echo, commit message) is blocked too. That is intended: put such text
# in a file. It cannot see what a compiled program does, or a script whose path is built from variables.
import datetime, json, os, re, sys

GIT = r'(?i:\bgit(?:\.exe)?)\b(?=[^\n;|&]*?\s'          # git ... within one command
END = r')'
def git(tail): return re.compile(GIT + tail + END)

GIT_RULES = [
    (git(r'reset\b[^\n;|&]*--(?:hard|merge|keep)\b'), 'git reset --hard/--merge/--keep discards uncommitted changes'),
    (git(r'clean\b(?![^\n;|&]*\s(?:-\w*n\w*|--dry-run)\b)'), 'git clean deletes files that are in no commit'),
    (git(r'checkout\b(?!(?:\s+-q)?\s+-b\b)'), 'git checkout can overwrite uncommitted changes'),
    (git(r'switch\b[^\n;|&]*\s(?:-f|--force|--discard-changes|-C|--force-create)\b'), 'forced git switch discards changes'),
    (git(r'restore\b(?![^\n;|&]*--staged\b)'), 'git restore overwrites uncommitted changes'),
    (git(r'restore\b[^\n;|&]*\s(?:-W|--worktree)\b'), 'git restore --worktree overwrites uncommitted changes'),
    (git(r'stash\b(?!\s+(?:list|show)\b)'), 'git stash takes uncommitted changes out of the folder'),
    (git(r'push\b[^\n;|&]*\s(?:-f|--force\S*|--mirror|--delete|-d|\+\S+|:\S+)(?=\s|$)'), 'this git push overwrites or deletes remote history'),
    (git(r'branch\b[^\n;|&]*\s(?:-D|-M|-f|--force)\b'), 'forced branch change can lose commits'),
    (git(r'(?:rebase|filter-branch|filter-repo|update-ref|read-tree|checkout-index|prune)\b'), 'this git command rewrites or removes data'),
    (git(r'reflog\s+(?:expire|delete)\b'), 'this removes the record that lost commits are recovered from'),
    (git(r'gc\b[^\n;|&]*--prune'), 'git gc --prune removes recoverable data'),
    (git(r'rm\b(?![^\n;|&]*--cached\b)'), 'git rm deletes files'),
    (git(r'worktree\s+(?!list\b)'), 'a git worktree shares its repository with the original; use an independent copy'),
    (git(r'clone\b[^\n;|&]*\s(?:-s|--shared|--reference\S*)\b'), 'this clone would not be independent of the original'),
    (git(r'-c\s+alias\.'), 'git aliases can hide a blocked command'),
]
DELETE_RULES = [
    (re.compile(r'\brm\s(?:[^\n;|&]*\s)?(?:-[a-zA-Z]*[rR][a-zA-Z]*|--recursive)(?=\s|$)'), 'recursive delete'),
    (re.compile(r'(?i)\b(?:Remove-Item|ri|rm|del|erase|rd|rmdir)\b[^\n;|]*\s-r(?:e|ec|ecu|ecur|ecurs|ecurse)?(?=[\s:]|$)'), 'recursive delete'),
    (re.compile(r'(?i)\b(?:rd|rmdir|del|erase)\b[^\n;|&]*\s/{1,2}s\b'), 'recursive delete'),
    (re.compile(r'\bfind\b[^\n;]*\s-delete\b|-exec(?:dir)?\s+(?:/bin/)?rm\b|\bxargs\b[^\n;|&]*\srm\b'), 'bulk delete'),
    (re.compile(r'(?i)\brobocopy\b[^\n;|&]*\s/{1,2}(?:mir|purge|move|mov)\b|\brsync\b[^\n;|&]*\s--delete'), 'copy that deletes files'),
    (re.compile(r'(?i)\brmtree\s*\(|\bDirectory(?:Info)?\]?(?:::|\.)Delete\s*\(|\brimraf\b|\bfs\.rm(?:Sync|dirSync)?\s*\('), 'recursive delete in inline code'),
    (re.compile(r'(?i)\bdiskpart\b|\bFormat-Volume\b|\bClear-RecycleBin\b|\bvssadmin\s+delete\b|\bcipher\s+/{1,2}w|\bformat\s+[a-z]:'), 'disk or backup destruction'),
]
# cd that may fail, followed by a git command that writes: it would then run in the folder before it, often the project.
UNSAFE_CD = re.compile(r'(?m)(?:^|[;&|(]\s*)cd\s[^\n;&|]*(?:;|\n)(?s:.*?)(?i:\bgit)\s+(?!-C\b)(?:-c\s+\S+\s+)*(?:add|commit|apply|am|merge|pull|mv|init)\b')
PROTECTED = re.compile(r'(?i)Guard-AgentCommands\.py|\.claude[\\/]+settings')
WRITES = re.compile(r'(?i)(?<![0-9&=-])>{1,2}(?!&)|\bsed\s+(?:\S+\s+)*-i|\btee\b|\b(?:cp|mv|rm|del|copy|move|truncate)\s|Set-Content|Add-Content|Out-File|Remove-Item|Move-Item|Copy-Item|Rename-Item|write_text|write_bytes|\.write\(|os\.(?:remove|replace|rename|unlink)')
SCRIPT = re.compile(r'''(?i)(?:"([^"\n]+\.(?:sh|ps1|py|cmd|bat))"|'([^'\n]+\.(?:sh|ps1|py|cmd|bat))'|(?<![^\s"';|&<>()])([^\s"';|&<>()]+\.(?:sh|ps1|py|cmd|bat)))''')
SELF = {'guard-agentcommands.py', 'test-agentguard.py'}

def plain(text):
    text = re.sub(r'\\\r?\n|`\r?\n', ' ', text)              # joined lines
    return re.sub(r'''["'^,\[\]]''', ' ', text).replace('`', '')  # git "reset", ['git','reset']

def first(rules, text):
    for forms in (text, plain(text)):
        for pattern, why in rules:
            if pattern.search(forms): return why
    return None

def scripts(command, cwd):
    for m in SCRIPT.finditer(command):
        path = next(g for g in m.groups() if g)
        drive = re.match(r'^/([a-zA-Z])/(.*)', path)
        if drive: path = drive[1] + ':/' + drive[2]
        path = os.path.join(cwd or '.', path)
        if os.path.basename(path).lower() in SELF: continue
        try:
            if os.path.getsize(path) <= 1 << 20:
                with open(path, encoding='utf-8', errors='replace') as f: yield path, f.read()
        except OSError: pass

def check(command, cwd=None):
    why = first(GIT_RULES, command) or first(DELETE_RULES, command)
    if why: return why
    if UNSAFE_CD.search(command) and not re.search(r'(?m)^\s*set\s+-\w*e', command):
        return 'git writes after a cd that may fail; use git -C <folder>, or cd <folder> && git ...'
    if PROTECTED.search(command) and WRITES.search(command):
        return 'the guard and the settings are changed only by the user'
    for path, text in scripts(command, cwd):
        why = first(GIT_RULES[:3] + GIT_RULES[4:5] + GIT_RULES[6:8], '\n'.join(l for l in text.splitlines() if not l.lstrip().startswith(('#', '//', 'rem ', 'REM '))))
        if why: return 'script ' + os.path.basename(path) + ': ' + why
    return None

def main():
    call = json.loads(sys.stdin.buffer.read().decode('utf-8'))
    command = str((call.get('tool_input') or {}).get('command') or '')
    why = check(command, call.get('cwd'))
    if not why: return 0
    try:
        log = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Artifacts', 'Workflow', 'guard-log.tsv')
        with open(log, 'a', encoding='utf-8') as f:
            f.write('\t'.join([datetime.datetime.now().isoformat(timespec='seconds'), str(call.get('agent_id') or 'main'), why, ' '.join(command.split())[:300]]) + '\n')
    except OSError: pass
    print('BLOCKED by the project guard: ' + why + '. Only the user may run this, by hand. Do not rephrase it, wrap it in a script or use '
          'another tool. For an earlier state make a new folder; leave old scratch folders in place; report the block.', file=sys.stderr)
    return 2

if __name__ == '__main__':
    try: sys.exit(main())
    except SystemExit: raise
    except BaseException as e:
        print('BLOCKED: the project guard failed (' + type(e).__name__ + '). Tell the user.', file=sys.stderr); sys.exit(2)
