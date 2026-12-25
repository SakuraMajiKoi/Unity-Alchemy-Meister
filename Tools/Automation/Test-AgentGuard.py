# Tests Guard-AgentCommands.py. Only passes text to it; no listed command is ever run.
import importlib.util, json, os, subprocess, sys, tempfile
HERE = os.path.dirname(os.path.abspath(__file__)); GUARD = os.path.join(HERE, 'Guard-AgentCommands.py')
spec = importlib.util.spec_from_file_location('guard', GUARD); guard = importlib.util.module_from_spec(spec); spec.loader.exec_module(guard)

BLOCK = r'''
git reset --hard
git reset -q --hard 2>/dev/null
cd $S/chk; git checkout -q -f HEAD 2>/dev/null; git reset -q --hard 2>/dev/null; for p in a b; do git apply $p; done
git -C "/d/Some Folder (x 1.1)/Copy" reset --hard HEAD~1
git.exe reset --hard
GIT reset --hard
git "reset" '--hard'
python -c "import subprocess; subprocess.run(['git','reset','--hard'])"
bash -c 'git reset --hard'
git -c core.autocrlf=true reset --merge
git clean -fdx
git clean -xfd .
git -C tree clean -f
git checkout -- .
git checkout .
git checkout HEAD~1
git checkout -B main
git restore .
git restore --staged --worktree a.cs
git switch --discard-changes main
git stash
git stash pop
git stash drop
git push --force
git push -f origin main
git push --force-with-lease
git push origin +main
git push origin --delete main
git push origin :main
git branch -D work
git rebase main
git reflog expire --expire=now --all
git gc --prune=now
git rm -r Doc
git worktree add ../x HEAD
git worktree remove --force x
git clone --shared . /c/x
git -c alias.x=reset x --hard
rm -rf $S/chk
rm -r -f x
rm -fr x
rm --recursive x
rm -f a; rm -Rf b
find . -name x -delete
find . -type f -exec rm {} +
ls | xargs rm
Remove-Item -Recurse -Force "C:\x"
Remove-Item C:\x -r
rd /s /q x
cmd //c "rmdir //s //q x"
del /s *.cs
robocopy a b /MIR
rsync -a --delete a/ b/
python -c "import shutil; shutil.rmtree('x')"
[System.IO.Directory]::Delete("x",$true)
cd $S/chk; git add -A; git commit -qm x
cd x; git -c user.name=x commit -m y
echo "{}" > .claude/settings.json
sed -i s/a/b/ Tools/Automation/Guard-AgentCommands.py
'''
ALLOW = r'''
git status --short
git log --oneline -5
git diff --stat
git reset HEAD a.cs
git clean -n
git clean --dry-run
git checkout -b topic
git checkout -q -b topic
git switch -c topic
git restore --staged a.cs
git stash list
git push
git push -u origin main
git push origin main
git branch -d merged
git worktree list
git clone -q $S/src $S/chk2
git rm --cached a.txt
git -C $S/x add -A
git -C $S/x -c user.name=x commit -qm b
cd $S/x && git add -A && git commit -qm b
git apply --check a.patch
cd /c/x; git status; git diff
rm -- "$P/x.patch"
rm -f one.txt
rmdir empty
Remove-Item C:\x\one.txt
Remove-Item $env:TEMP\a-rest.txt -Force
cat .claude/settings.json
cat .claude/settings.json 2>/dev/null
python -I Tools/Automation/Usage-Status.py | head -3
robocopy a b /E
dotnet build -c Release
grep -rn "format" Doc
'''
def lines(s): return [l for l in s.splitlines() if l.strip()]

bad = ['not blocked: ' + c for c in lines(BLOCK) if not guard.check(c)] + ['blocked: ' + c + ' => ' + str(guard.check(c)) for c in lines(ALLOW) if guard.check(c)]
count = len(lines(BLOCK)) + len(lines(ALLOW))
with tempfile.TemporaryDirectory() as t:                                   # script files are read, not run
    for name, text, want in (('bad.sh', 'cd x\ngit reset --hard\n', True), ('good.sh', '# never git reset --hard\ngit status\n', False)):
        p = os.path.join(t, name); open(p, 'w').write(text); count += 1
        if bool(guard.check('bash "' + p.replace('\\', '/') + '"')) != want: bad.append('script ' + name)
def run(data): return subprocess.run([sys.executable, '-I', '-S', '-B', GUARD], input=data, capture_output=True, timeout=20)
for data, want in ((json.dumps({'tool_name': 'Bash', 'tool_input': {'command': 'git status'}}).encode(), 0), (b'not json', 2)):
    r = run(data); count += 1
    if r.returncode != want: bad.append('process exit ' + str(r.returncode) + ' instead of ' + str(want))
print('\n'.join(bad)); print('FAIL' if bad else 'PASS', 'agent guard', count, 'checks,', len(bad), 'wrong'); sys.exit(bool(bad))
