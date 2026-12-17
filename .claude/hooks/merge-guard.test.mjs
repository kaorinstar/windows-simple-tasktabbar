import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { fileURLToPath } from "node:url";
import test from "node:test";
import { DENY_REASON, ERROR_REASON, LOOKUP_REASON, baseReason, confirmBases, decide, parse } from "./merge-guard.mjs";

const HOOK = fileURLToPath(new URL("./merge-guard.mjs", import.meta.url));
const GUARD_SH = fileURLToPath(new URL("./merge-guard.sh", import.meta.url));
const BASES = ["main", "staging"];

/**
 * Decides a command with a fake base lookup, and records what it was asked.
 *
 * @param {string} command The raw Bash command.
 * @param {string | Error} [base] The base branch the lookup answers, or the error it throws.
 * @returns {{result: object, lookups: object[]}} The decision and the lookups made.
 */
function run(command, base = "develop") {
  const lookups = [];
  const result = decide(command, {
    bases: BASES,
    lookupBase: (target) => {
      lookups.push(target);
      if (base instanceof Error) {
        throw base;
      }
      return base;
    },
  });
  return { result, lookups };
}

// Commands that do not merge. They pass even with the word merge in them when it is data: a commit message, a search term, an issue body.
// Carried over from the earlier tests: the commands that did not merge, and those without the word merge.
const PASSES = [
  "php artisan migrate",
  "command -v gh",
  "command -V git",
  "builtin echo hi",
  "gh alias set co 'pr checkout'",
  "gh alias list",
  "cat ~/.config/gh/config.yml",
  "for c in a.py b.py; do python3 tools/$c; done",
  "node --test tools/*.test.mjs",
  "node tools/*.mjs -s",
  'for p in "880 897d198" "896 1fbfbf8"; do set -- $p; echo "#$1"; gh api "repos/kaorinstar/zenko-sai/commits/$2/check-runs" --jq \'.check_runs[] | .name\'; gh api "repos/kaorinstar/zenko-sai/pulls/$1" --jq .mergeable_state; done',
  'R=/home/user/zenko-sai; cd_unused=1; for c in "python3 $R/tools/check_data.py" "node $R/tools/check_css.mjs" "node $R/tools/check_ui.mjs"; do $c >/tmp/claude-0/x/out.txt 2>&1 || echo "NG $c"; done',
  'for c in "python3 tools/a.py" "node tools/b.mjs"; do ${c}; done',
  'R=kaorinstar/zenko-sai && P=$(gh api "repos/$R/issues" -f title="Parent" -F body=@parent.md -f "labels[]=enhancement" --jq .number) && C=$(gh api "repos/$R/issues" -f title="Child" -F body=@c.md --jq .number) && I=$(gh api "repos/$R/issues/$C" --jq .id) && gh api "repos/$R/issues/$P/sub_issues" -F sub_issue_id="$I"',
  'R=k/z\nP=$(gh api "repos/$R/issues" -f title=t --jq .number)\ngh api "repos/$R/issues/$P/sub_issues" -F sub_issue_id=5',
  'P="$(gh api repos/o/r/issues -f title=t --jq .number)"; gh api "repos/o/r/issues/$P/comments" -f body=x',
  'P=$(gh api repos/o/r/issues -f title=t --jq .number); gh api "repos/o/r/issues/${P}/comments" -f body=x',
  "python3 tools/x.py -ls",
  "python3 -s tools/x.py",
  "python3 -Ss tools/x.py",
  "perl -s tools/x.pl",
  "python3 -s tools/*.py",
  "busybox ls",
  "busybox sh tools/x.sh",
  "pwsh tools/x.ps1",
  "pwsh -NoProfile -File tools/x.ps1",
  "pwsh -v",
  "pwsh --version",
  "pwsh -Help",
  "S=/tmp/claude-0/x/scratchpad; cat > $S/shot.mjs <<EOF\nimport pw from '/opt/node-tools/node_modules/playwright/index.js';\nEOF\nnode $S/shot.mjs",
  "S=/tmp/x T=/tmp/y; node $S/a.mjs $T",
  "S=/tmp/x; node ${S}/a.mjs",
  "(curl -s -o /dev/null http://localhost:8000/ || (python3 -m http.server 8000 --directory public >/dev/null 2>&1 &)); sleep 1; S=/tmp/x/scratchpad; cat > $S/clear.mjs <<EOF\nimport pw from '/opt/node-tools/node_modules/playwright/index.js';\nEOF\nnode $S/clear.mjs",
  "(true); S=/tmp/x; node $S/a.mjs",
  "S=/tmp/x; (node $S/a.mjs)",
  "pwsh -Command Get-Date",
  "pwsh -NoProfile -Command Write-Host hello",
  "pwsh -File tools/x.ps1",
  "powershell -File tools/x.ps1",
  "powershell Get-Date",
  "export NODE_PATH=/opt/node-tools/node_modules; node tools/check_style.mjs | tail -1; node --test tools/*.test.mjs 2>&1 | grep -E '^# (pass|fail)'; git -C /home/user/zenko-sai add -A && git -C /home/user/zenko-sai commit -F /tmp/m.txt",
  "for n in 845 846 847 848; do gh api repos/kaorinstar/zenko-sai/issues/$n --jq '\"\\(.number) \\(.state)\"'; done",
  "for n in 1; do if true; then gh api repos/o/r/issues/${n}; fi; done",
  "node tools/$c.mjs",
  "cd /home/user/zenko-sai && mkdir -p node_modules && P=$(dirname $(node -e \"console.log(require.resolve('playwright/package.json'))\")) && ln -sfn $P node_modules/playwright && for c in check_data.py; do python3 tools/$c 2>&1 | tail -2; done; for c in check_css check_words; do node tools/$c.mjs 2>&1 | tail -3; done",
  "grep url .git/config",
  "cp .git/config /tmp/backup",
  "mkdir -p ~/.config/gh",
  "ls ~/.config",
  "echo hi > out.txt; gh pr list",
  "gh extension list",
  "gh ext list",
  "gh extension remove merge",
  "gh extension search merge",
  "gh alias delete m",
  "trap 'rm -f /tmp/x' EXIT; ls",
  "trap 'rm -rf \"$D\"' EXIT; gh pr list",
  "trap -p",
  "gh repo set-default --view",
  "git remote -v",
  "git remote set-url origin https://github.com/o/x",
  "git config user.name x; gh pr list",
  "bash -c 'cd sub && npm test'",
  "cd $D && python3 - <<EOF\nprint(1)\nEOF",
  "cd $D && bash <<EOF\nnpm test\nEOF",
  "S=/tmp/s; mkdir -p $S/x && cd $S/x && python3 - <<'EOF'\nfrom openpyxl import load_workbook\nwb = load_workbook('a.xlsx')\nwb.save('case.xlsx')\nEOF\ntimeout 120 soffice --headless --convert-to pdf case.xlsx >/dev/null 2>&1; pdfinfo case.pdf | grep Pages",
  "python3 - <<\"EOF\"\nprint('$HOME')\nEOF",
  "node - <<\\EOF\nconsole.log(1)\nEOF",
  "bash <<'EOF'\nnpm test\nEOF",
  "bash <<'A' <<'B'\nx\nA\nnpm test\nB",
  "php <<-'EOF'\n\t<?php echo 1;\n\tEOF",
  "eval 'echo hi'; ls",
  "bash -c 'cd sub && gh pr list'",
  "git -c core.pager=less log",
  "git config core.editor vim",
  "git rebase -i main",
  "git submodule foreach git pull",
  "sed '/one/d' f",
  "deno run -A main.ts",
  "watch -n 5 'gh pr checks 12'",
  'npm -w "$W" test',
  'npm exec -- eslint -c .eslintrc.cjs "$F"',
  "node -e 'console.log(`${process.env.HOME}`)'",
  "node -e 'console.log(/a/.exec(process.argv[1]))'",
  "php artisan tinker --execute 'echo 1;'",
  "sed -i.bak 's/e/E/' f",
  'php artisan test --filter "$T"',
  "php -v",
  "awk '{print $1}' file",
  "awk '/a|b/' file",
  'awk -F, \'$1 == "x" || $2 == "y" {print}\' file',
  "awk -v n=\"$N\" '{print n}' file",
  "bash -c 'echo $HOME'",
  "bash -c 'for f in *.md; do wc -l \"$f\"; done'",
  "npm exec vitest",
  "npm exec -- prettier --check .",
  "pnpm exec eslint .",
  "deno task build",
  "deno fmt",
  "bun install",
  "bun run build",
  "sed -n '1,5p' f",
  'sed "s/a/$B/g" f',
  "sed -i 's/old/new/' f",
  'git config user.name "$N"',
  "git config alias.st status",
  'node -e "console.log(process.env.HOME)"',
  "bash -e scripts/x.sh",
  'bash -o pipefail scripts/x.sh "$A"',
  'php artisan test --filter "$F"',
  "find . -name '*.md' -exec grep -l x {} +",
  'gh api "repos/kaorinstar/zenko-sai/commits/$H/check-runs" --jq \'.check_runs[] | "\\(.name) \\(.status)"\'',
  'for f in a b; do gh api "repos/o/r/contents/docs/$f.md" -H \'Accept: application/vnd.github.raw\' > "$S/$f.md"; done',
  'gh api -X GET "repos/o/r/pulls/$N"',
  'echo $(date) "$X"',
  'ls $(pwd) "$X"',
  'diff <(a) "$X"',
  'git ls-files | xargs grep "$PAT"',
  'env NODE_ENV=test node x.mjs "$X"',
  'timeout 60 node x.mjs "$X"',
  'sudo cp "$a" "$b"',
  'bash .claude/scripts/x.sh "$ARG"',
  "node --version",
  "git status 2>&1 >(tee log)",
  "npm test | bash -c 'cat'",
  'bash -c "npm test"',
  'node tools/check.mjs "$X"',
  "diff <(a) <(b)",
  "cat <(echo hi)",
  'env FOO="$BAR" npm test',
  "git show $(git rev-parse HEAD) $(git rev-parse HEAD~1)",
  "export X=$(pwd)",
  "echo hi > $(mktemp)",
  'for f in $(ls); do echo "$f"; done',
  "x=$(git rev-parse HEAD); echo $x",
  "git -C /x show $(git -C /x rev-parse HEAD)",
  'echo "$((1 + 2))"',
  "cat > $(mktemp) <<< x",
  "git commit -m \"$(cat <<'EOF'\nfeat: explain gh pr merge\n\nCo-Authored-By: x\nEOF\n)\"",
  'git commit -m "$(cat <<\\EOF\nx\nEOF\n)"',
  'echo "$(date +%Y-%m-%d) $(git rev-parse --short HEAD)"',
  'echo "$((1 + $n))"',
  "gh api repos/o/r/issues -f body=\"$(cat <<'EOF'\nBody text\nEOF\n)\"",
  'gh api repos/o/r/issues -f "body=$(cat a.md)"',
  'for q in "a" "b"; do gh api -X GET search/issues -f q="repo:o/r is:issue $q" --jq \'.items[]|"\\(.number)"\'; done 2>&1 | sort -u | head -20',
  'gh api repos/o/r/issues -f title="$TITLE" -f body="${BODY}"',
  'gh api repos/o/r/issues -f title="x" -f body="$(cat yomiyasu-work/issue.final.md)" -f \'labels[]=enhancement\' --jq .html_url',
  'gh api repos/o/r/issues/1/comments --field body="$(cat c.md)"',
  'gh api -f body="$(cat ./a.md)" repos/o/r/issues',
  'grep -rn "gh pr merge" .claude',
  "git merge --ff-only origin/develop",
  "git -C /x merge --no-edit origin/main",
  'git commit -m "Merge branch develop"',
  "git log --merges --oneline",
  "gh pr view 12 --json baseRefName",
  "gh pr list --state merged",
  "gh pr checks 12 && gh pr view 12",
  "gh issue list; gh api repos/o/r/pulls/12",
  "echo gh pr merge",
  "ls # gh pr merge 12",
  "gh --version",
  "gh",
  "",
  "if git -C . merge --no-edit -q origin/develop >/dev/null 2>&1; then echo ok; else git -C . merge --abort; fi",
  "for b in 1 2; do git -C . checkout -q x; if git -C . merge -q origin/develop; then echo ok; fi; done",
  "! git merge-base --is-ancestor a b",
  "{ git merge --ff-only origin/develop; }",
  "for s in a:1 b:2; do git -C /x branch -D fix/${s#*:}-merge-guard-read-only; done",
  "git commit -F - <<'EOF'\nfix: x\n\ngit merge inside an if, a search with gh api -X GET\nEOF",
  "cat > a.md <<-EOF\n\tsteps for merge\n\tEOF\ngit status",
  "gh api -X GET search/issues -f q='repo:o/r is:open' --jq '.items[].number'",
  "gh api --method=GET search/issues -F per_page=5",
  "gh api -X=GET search/issues -f q=x",
  "gh api -X GET search/issues -f q='merge conflict'",
  "gh api repos/o/r/pulls?state=closed\\&per_page=1 --jq '.[0].body' | head -40",
  "gh api repos/o/r/issues?labels=bug --paginate",
  "gh api -X GET repos/o/r/pulls/1/merg[e]",
  "gh api repos/o/r/pulls/626 --jq '.state, .merged, .head.ref'",
  "gh api repos/o/r/pulls/626 --jq=.merged",
  'gh api repos/o/r/pulls/626 -H "Accept: application/vnd.github.diff" | head -150',
  "gh api repos/o/r/pulls/626 --template '{{.merged}}'",
  "gh api repos/o/r/pulls/12/merge",
  "gh api graphql -f query='query { viewer { login } }'",
  "gh api repos/o/r/pulls -f title=t -f head=feature/650-x -f base=develop -F body=@a.md --jq .html_url",
  "gh api repos/o/r/issues/1/comments -f body='steps for gh pr merge'",
  "gh api -X PATCH repos/o/r/issues/1 -f state=closed",
  'git commit -m "merge-guard: fix how gh pr merge is judged"',
  "git commit -F - <<'EOF'\nfix: x\n\nfix how gh pr merge 12 is judged\nEOF",
  "cat > notes.md <<'EOF'\nsteps for a PR merge\nEOF",
  'git log --oneline --grep "pr merge"',
  'vim -c "gh pr merge"',
  "cd /work/other && git status",
  "gh api repos/{owner}/{repo}/issues -f title=t -f labels={a}b,c",
  "node -* x",
  "bash *",
  "node *.mjs",
  "echo $X | node tools/*.mjs",
  "bash -ls tools/* < /tmp/evil.sh",
  "node -r tools/* < /tmp/evil.js",
  "node --import tools/* < /tmp/evil.mjs",
  "python3 -W tools/* < /tmp/evil.py",
  "perl -I tools/* < x",
  "bash --rcfile tools/* < x",
  "bash tools/../*",
  "bash -is tools/x.sh < f",
  "python3 - tools/x.py < f",
  "echo x | busybox sh",
  "toybox sh -s tools/x.sh < f",
  'busybox sh -c "$C"',
  "pwsh -Command - < f",
  "pwsh -c - < f",
  "pwsh -File - < f",
  "powershell -Command - < f",
  "echo x | pwsh",
  "pwsh -NoProfile < f",
  "cmd < f",
  'for c in "python3 tools/a.py" "bash -c x"; do $c; done',
  'for c in "python3 $X/a.py" "node b.mjs"; do $c; done',
  'for c in "python3 a.py" "node b.mjs"; do c=gh; $c; done',
  'for c in "python3 a.py" "node b.mjs"; do :; done; $c',
  'for c in "python3 a.py" "-rf x"; do $c; done',
  "S=/tmp/x; S=$X; node $S/a.mjs",
  "node $S/a.mjs; S=/tmp/x",
  "(S=/tmp/x); node $S/a.mjs",
  "(S=/tmp/y); S=/tmp/x; node $S/a.mjs",
  "S=/tmp/x & node $S/a.mjs",
  "false && S=/tmp/x; node $S/a.mjs",
  "if true; then S=/tmp/x; fi; node $S/a.mjs",
  "S='a b'; node $S",
  "S=/tmp/x; read S; node $S/a.mjs",
  "S=/tmp/x; node ${S:=y}/a.mjs",
  "S=/tmp/x; IFS=/; node $S/a.mjs",
  "f() { S=/tmp/y; }; S=/tmp/x; f; node $S/a.mjs",
  "S=/tmp/x; f() { S=/tmp/y; }; f; node $S/a.mjs",
  "pwsh -EncodedCommand Z2ggcHIgbWVyZ2UgMTI=",
  "pwsh -ec Z2ggcHIgbWVyZ2UgMTI=",
  "pwsh -e Z2ggcHIgbWVyZ2UgMTI=",
  "pwsh -enc Z2ggcHIgbWVyZ2UgMTI=",
  "powershell /EncodedCommand Z2ggcHIgbWVyZ2UgMTI=",
  "pwsh -NoProfile -EncodedCommand Z2ggcHIgbWVyZ2UgMTI=",
  "pwsh -c 'iex $env:X'",
  "pwsh -c '& $env:X'",
  "pwsh -cwa 'iex $args[0]' x",
  "powershell 'iex $env:X'",
  "pwsh --encodedcommand QQ==",
  "pwsh --ec QQ==",
  'pwsh -NoProfile --command "iex (gc a.txt)"',
  "pwsh –EncodedCommand QQ==",
  "pwsh —ec QQ==",
  'pwsh -NoProfile –c "iex (gc a.txt)"',
  'busybox ash -c "$C"',
  "busybox hush -s tools/x.sh < f",
  "ash -s tools/x.sh < f",
  "node --test -r tools/* < x",
  'npm exec -c "$C"',
  'python3 "$F"',
  "node $DIR/x.mjs",
  "python3 ../$X",
  "gh alias import aliases.yml",
  "tee -a ~/.config/gh/config.yml < a.yml",
  "cp a.yml ~/.config/gh/config.yml",
  "sed -i 's/x/y/' ~/.config/gh/config.yml",
  'printf x > "$GH_CONFIG_DIR/config.yml"',
  "echo x >| ~/.config/gh/config.yml",
  "(echo x) > ~/.config/gh/config.yml",
  "echo x > ~/.config//gh/config.yml",
  "cp -t ~/.config/gh x.yml",
  "cp --target-directory=$HOME/.config/gh x.yml",
  "cp x.yml ~/.config/gh/config.yml -f",
  "cp -r /tmp/gh ~/.config",
  "curl -o ~/.config/gh/config.yml https://example.com/x",
  "tar -xf x.tar -C ~/.config",
  "find . -name x -exec cp {} ~/.config/gh/config.yml +",
  "gh extension upgrade --all",
  "gh extension browse",
  "gh alias set m 'pr --repo o/x'",
  "gh alias set m 'pr  m\"e\"rge'",
  "gh alias set m 'pr mer\\ge'",
  'gh alias set --shell m \'gh pr mer""ge "$1"\'',
  "gh alias set m '!gh pr view'",
  "gh alias set m 'api repos/o/r/pulls/5/m%65rge'",
  'trap "$C" EXIT',
  "bash <<'EOF'\neval \"$A\"\nEOF",
  "python3 - <<EOF\nprint('$C')\nEOF",
  "python3 - <<EOF\nprint(`x`)\nEOF",
  "bash <<EOF\necho \\$C\nEOF",
  "bash <<EOF\n$C\nEOF",
  "node /dev/stdin <<'EOF'\nrequire('child_process').execSync(process.env.C)\nEOF",
  "node 'data:text/javascript,x'",
  "bash /dev/fd/3 3<<<\"$C\" <<'EOF'\nx\nEOF",
  "bash <<'EOF' < /tmp/m.sh\nx\nEOF",
  "bash < /tmp/m.sh <<'EOF'\nx\nEOF",
  "bash <<'EOF' 0<&3 3< /tmp/m.sh\nx\nEOF",
  "python3 <<'EOF' <<< \"$C\"\nx\nEOF",
  "source /dev/stdin < /tmp/m.sh <<'EOF'\nx\nEOF",
  "bash <<'A' 3<<'B'\n$C\nA\nx\nB",
  "bash 0<<'A' 3<<'B'\n$C\nA\nx\nB",
  "ruby <<'EOF'\nProcess.spawn('gh pr mer'+'ge 1')\nEOF",
  "python3 <<'EOF'\nimport pty; pty.spawn(['gh','pr','mer'+'ge','1'])\nEOF",
  "node <<'EOF'\nrequire('child_'+'process').execSync('gh pr mer'+'ge 1')\nEOF",
  "python3 <<'EOF'\ngetattr(__import__('o'+'s'),'sys'+'tem')('x')\nEOF",
  "deno <<'EOF'\nnew Deno['Comm'+'and']('x')\nEOF",
  'A="$C" bash -c +x \'eval "$A"\'',
  'A="$C" sh -c +u \'eval "$A"\'',
  'bun exec "$C"',
  'bunx "$C"',
  'deno x "$C"',
  'composer global exec "$C"',
  'npm explore x -- "$C"',
  "A=\"$C\" perl -e 'exec $ENV{A}'",
  'A="$C" ruby -e \'system ENV["A"]\'',
  'A="$C" python3 -c \'import os; os.execlp("sh","sh","-c",os.environ["A"])\'',
  "php -r 'system(base64_decode(\"Z2ggcHIgbWVyZ2UgMTI=\"));'",
  'php -r \'$f="sys"."tem"; $f("x");\'',
  "echo 'BEGIN{system(\"x\")}' | awk -f -",
  "awk -f /dev/stdin <<< 'BEGIN{}'",
  "echo '1e x' | sed -f - f",
  "deno run -A /dev/stdin <<< 'x'",
  "bun run /dev/stdin <<< 'x'",
  "deno run -A 'data:application/javascript,x'",
  "node /dev/stdin <<< 'x'",
  "git --config-env=alias.m=C m",
  'git -c core.sshCommand="$C" fetch',
  'git config core.editor "$C"',
  'git rebase -x "$C" main',
  'git submodule foreach "$C"',
  'A="$C" watch -n1 \'eval "$A"\'',
  'pnpm -r exec sh -c "$C"',
  'php artisan tinker --execute "$C"',
  'echo "$C" | php artisan tinker',
  'A="$C" php artisan tinker --execute \'shell_exec(getenv("A"));\'',
  "sed -es/^/x/e f",
  'npm x --call "$C"',
  'pnpm exec sh -c "$C"',
  'pnpm dlx "$C"',
  'yarn exec "$C"',
  'bun x "$C"',
  'composer exec "$C"',
  "awk '{system($0)}' cmds.txt",
  "awk '{print | \"sh\"}' cmds.txt",
  'awk "$P" file',
  'awk -f "$F" file',
  'gawk -e "$P" file',
  'php -r "$C"',
  'echo "$C" | php',
  'php -B "$C"',
  'deno eval "$C"',
  'echo "$C" | deno',
  'deno run "$F"',
  'bun -e "$C"',
  'bun --print "$C"',
  'bun run "$F"',
  'A="$C" bash -c \'eval "$A"\'',
  "A=\"$C\" bash -c '$A'",
  'A="$C" sh -c \'x=1; eval "$A"\'',
  'A="$C" node -e \'require("child_process").execSync(process.env.A)\'',
  'A="$C" python3 -c \'import os; os.system(os.environ["A"])\'',
  'A="$C" php -r \'system(getenv("A"));\'',
  'git config alias.m "!$C" && git m',
  'git config --global alias.m "$C"',
  "git config alias.m '!sh -c \"$A\"'",
  "git -c 'alias.m=!eval \"$A\"' m",
  'sed "s/^/$X/e" f',
  'echo "$C" | bash --rcfile ./rc -s',
  'echo "$C" | node --require ./x.js',
  'echo "$C" | python3 -X pycache_prefix=/tmp',
  'echo "$C" | perl -I ./lib',
  'sudo --user git "$C"',
  'chroot /srv/git "$C"',
  'env --chdir /home/git "$C"',
  'bash -o pipefail -c "$C"',
  'bash -O extglob -c "$C"',
  'python3 -W ignore -c "$C"',
  'perl -I lib -e "$C"',
  'node --require ./x.js -e "$C"',
  "timeout --signal KILL 5 $C",
  "sudo --user root $C",
  "env --chdir /tmp $C",
  "flock /tmp/l $C",
  "chroot / $C",
  'su root --command "$C"',
  'parallel ::: "$C"',
  'find . -exec sh -c "$C" ;',
  'git -c "alias.m=!$C" m',
  'node x.mjs -c "$X"',
  'bash -c "A=1;$C"',
  'bash -c "LC_ALL=C $C"',
  'sh -c X="$C"',
  'eval A="$C"',
  'eval "A=1; $C"',
  'su -c "A=1;$C" root',
  'watch "A=1;$C"',
  'perl -E "$C"',
  'perl -lE "$C"',
  'pwsh -EncodedCommand "$C"',
  'powershell "$C"',
  'cmd /k "$C"',
  'npx --call="$C"',
  'node -r "$M"',
  'python3 -m "$M"',
  "node $X",
  'echo "$C" | bash -s',
  'echo "$C" | bash -',
  'echo "$C" | sh -x',
  'bash <<< "$C"',
  'bash < <(echo "$C")',
  'source /dev/stdin <<< "$C"',
  'echo "$C" | xargs sh -c',
  'echo "$C" | tee >(bash)',
  "printf '%s' \"$C\" | node",
  'sudo -u root bash -c "$C"',
  'x=ge; bash -c "gh pr mer$x 1"',
  'eval "gh pr mer$x 1"',
  'eval "$CMD"',
  'sh -c "$CMD"',
  "env $CMD",
  "timeout 5 $CMD",
  "env FOO=$BAR npm test",
  'source "$F"',
  'node -e "$CODE"',
  'python3 -c "$CODE"',
  "$CMD",
  'node --eval="$C"',
  'python3 -c"$C"',
  'node -ce "$C"',
  "echo $X | bash",
  "cat file | sh",
  "gh m 12",
  "GH_CONFIG_DIR=/tmp/gh gh m 5",
  "gh api -X PUT repos/o/r/pulls/1/merg?",
  "gh api -X PUT -- $EP",
  "gh api $(cat f)",
  "for n in 1 2; do n=-XPUT; gh api x/$n; done",
  "gh api x/$n; for n in 1; do :; done",
  "for n in 1; do :; done; gh api x/$n",
  "for n in $(cat f); do gh api x/$n; done",
  "for n in -XPUT; do gh api x/$n; done",
  "for n in 1; do gh api x/${n:=-XPUT}; done",
  "for n in 1; do read n; gh api x/$n; done",
  "for n in 1; do gh api x/$n/$m; done",
  "for n in 1; do gh api -X PUT x/$n; done",
  "for n in 1; do . ./x.sh; gh api repos/o/r/pulls/$n; done",
  "for n in 1; do source x.sh; gh api repos/o/r/pulls/$n; done",
  "for n in 1; do mapfile < f; gh api repos/o/r/pulls/$n; done",
  "gh api repos/o/r/issues -f y=$(cat a)",
  "gh api -X PUT repos/o/r/pulls/1/{branch}",
  'gh api "repos/o/r/$P" -f base=main -f head=x',
  'gh api "repos/o/r/$P" --input body.json',
  'P=$(gh api repos/o/r/issues/1 --jq .title); gh api "repos/o/r/issues/$P/comments" -f body=x',
  'true && P=$(gh api repos/o/r/issues --jq .number) || gh api "repos/o/r/issues/$P/x" -f a=b',
  'false || P=$(gh api repos/o/r/issues --jq .number); gh api "repos/o/r/issues/$P/x" -f a=b',
  'false && P=$(gh api repos/o/r/issues --jq .number); gh api "repos/o/r/issues/$P/x" -f a=b',
  'P=$(gh api repos/o/r/issues --jq .number)x; gh api "repos/o/r/issues/$P/x" -f a=b',
  'P=$(gh api repos/o/r/issues --jq .number) | cat; gh api "repos/o/r/issues/$P/x" -f a=b',
  'P=$(gh api -i repos/o/r/issues --jq .number); gh api "repos/o/r/issues/$P/x" -f a=b',
  'P=$(gh api --hostname e.com repos/o/r/issues --jq .number); gh api "repos/o/r/issues/$P/x" -f a=b',
  'GH_HOST=e.com; P=$(gh api repos/o/r/issues --jq .number); gh api "repos/o/r/issues/$P/x" -f a=b',
  'P=$(gh api repos/o/r/issues --jq .number); P=x; gh api "repos/o/r/issues/$P/x" -f a=b',
  'P=$(gh api https://e.com/x --jq .number); gh api "repos/o/r/issues/$P/x" -f a=b',
  'P=$(gh api --paginate repos/o/r/issues --jq .number); gh api "repos/o/r/issues/$P/x" -f a=b',
  'P=$(gh api repos/o/r/issues --jq .number); gh api "repos/o/r/issues/1$P/x" -f a=b',
  'if true; then P=$(gh api repos/o/r/issues --jq .number); fi; gh api "repos/o/r/issues/$P/x" -f a=b',
  "gh api repos/o/r/commits/$H/check-runs",
  'gh api "$P"',
  'gh api repos/o/r/issues -f body="$(cat a\\.md)"',
  "gh api repos/o/r/issues -f body=$x",
  'gh api repos/o/r/issues -f body="$x"*',
  'gh api repos/o/r/issues -f body="$(cat -n a.md)"',
  'gh api repos/o/r/issues -f body="$(cat $F)"',
  'gh api repos/o/r/issues -f body="$(cat a*.md)"',
  'gh api repos/o/r/issues -fbody="$(cat a.md)"',
  'gh api repos/o/r/issues -X "$M" -f body="$(cat a.md)"',
  "gh api -X GET $P",
  "gh api {-XPUT,} {-p,repos/o/r/pulls/1/merg}e",
  "gh api -X GET {-XPATCH,} repos/o/r/git/refs/heads/main -f sha=abc",
  "gh api -X GET -p x [-]XPUT repos/o/r/pulls/1",
  "gh api -X GET -p x -XPU? repos/o/r/pulls/1",
];

for (const command of PASSES) {
  test(`A command that does not merge passes: ${JSON.stringify(command)}`, () => {
    const { result, lookups } = run(command);
    assert.deepEqual(result, { decision: "none" });
    assert.equal(lookups.length, 0);
  });
}

// Commands that could merge a pull request without the tool. Whatever the base, they are denied so that the assistant rewrites them as a tool call (kaorinstar/repository_template_laravel#416).
// Carried over from the earlier tests: the commands that had their base looked up or were asked about, where they contain the word merge.
const DENIES = [
  "gh pr merge 12",
  'gh api -X PUT "repos/o/r/pulls/895/merge" -f merge_method=squash -f sha=a2a10ad -f commit_title="$T (#895)"',
  'gh api -X PUT repos/o/r/pulls/895/merge -f commit_message="$M"',
  "gh pr merge 12 --squash --delete-branch",
  "gh pr merge --squash",
  "gh pr merge -sd 12",
  "gh pr merge 12 --admin --squash",
  "gh pr merge https://github.com/o/r/pull/12 --merge",
  "gh pr merge 12 -R o/r --squash",
  "gh pr merge 12 --repo=o/r",
  'gh pr merge 12 --squash --subject "fix: a; b && c" --body "x | y"',
  "gh pr merge 12 --squash 2>&1",
  "GH_REPO=o/r gh pr merge 12",
  "/usr/bin/gh pr merge 12",
  "gh pr merge 12 \\\n  --squash \\\n  --delete-branch",
  "gh pr merge 12 --squash && git pull",
  "git fetch; gh pr merge 12",
  "gh pr merge 12 | tail -1",
  "if gh pr merge 12; then echo ok; fi",
  "gh api -X PUT repos/o/r/pulls/12/merge",
  "gh api -X PUT 'repos/o/r/pulls/12/merge?x=1'",
  "gh api --method PUT /repos/o/r/pulls/12/merge -f merge_method=squash",
  "gh api repos/{owner}/{repo}/pulls/12/merge -XPUT",
  "command gh pr merge 12",
  'T=$(mktemp); trap "rm -f $T" EXIT; gh pr merge 12',
  "git config --get remote.origin.url; gh pr merge 12",
  'bash -c "gh pr merge 12"',
  "eval 'gh pr merge 12'",
  "GH_REPO=o/r bash -c 'gh pr merge 12'",
  "bash -c \"bash -c 'gh pr merge 12'\"",
  "gh api -p -q -XPUT -p -H repos/o/r/pulls/1/merge",
  "gh api -X GET -X PUT repos/o/r/pulls/12/merge",
  "gh api --method=put repos/o/r/pulls/12/merge",
  "gh api -X GET -iXPUT repos/o/r/pulls/12/merge",
  "gh api -X GET -iX PUT repos/o/r/pulls/12/merge",
  "(cd ../other; gh pr merge 12)",
  "cd ~/other && gh pr merge 12",
  "pushd ../other && gh pr merge 12",
  "export GH_REPO=o/other; gh pr merge 12",
  "export PATH=/tmp/x:$PATH; gh pr merge 12",
  "export X; gh pr merge 12",
  "export -f f; gh pr merge 12",
  "export A=1 GIT_DIR=/x; gh pr merge 12",
  "export NODE_OPTIONS=--require=/tmp/x.js; gh pr merge 12",
  "export HOME=/tmp; gh pr merge 12",
  "S=~/.config/gh; cat > $S/config.yml < f; gh pr merge 12",
  "S=/home/u/.config/gh; cp f $S/config.yml; gh pr merge 12",
  "export APPDATA=/tmp/x; gh pr merge 12",
  "export HTTPS_PROXY=http://x; gh pr merge 12",
  "export https_proxy=http://x; gh pr merge 12",
  "export SSL_CERT_FILE=/tmp/ca.pem; gh pr merge 12",
  "GH_REPO=o/other; gh pr merge 12",
  "export GH_REPO=o/other && gh api -X PUT repos/{owner}/{repo}/pulls/12/merge",
  "env -C ../other gh pr merge 12",
  "cd $DIR && gh pr merge 12",
  "declare -x GH_REPO=o/other; gh pr merge 12",
  "typeset -x GH_REPO=o/other; gh pr merge 12",
  "cd ../a | true; gh pr merge 12",
  "echo x | cd ../a; gh pr merge 12",
  "echo x |\ncd ../a; gh pr merge 12",
  "cd sub & gh pr merge 12",
  "cd sub &\ngh pr merge 12",
  "echo `cd sub`; gh pr merge 12",
  "cd sub && npm run build & gh pr merge 12",
  "cd sub || true & gh pr merge 12",
  "{ cd sub; } & gh pr merge 12",
  "bash -is tools/* <<< 'gh pr merge'",
  "bash -ls tools/x.sh <<< 'gh pr merge 12'",
  "bash -s tools/x.sh <<< 'gh pr merge 12'",
  "busybox sh -s tools/x.sh <<< 'gh pr merge 12'",
  "busybox sh <<< 'gh pr merge 12'",
  'for c in "python3 a.py" "node b.mjs"; do $c pr merge 5; done',
  'for c in "python3 a.py" "node b.mjs; gh pr merge 5"; do $c; done',
  'P=$(gh api repos/o/r/pulls/1 --jq .number); gh pr merge "https://github.com/o/r/pull/1$P"',
  'P=$(gh api repos/o/r/pulls/1 --jq .number); gh pr merge "https://github.com/o/r/pull/$P"',
  'for c in "cd /tmp" "gh pr"; do $c merge 5; done',
  'for c in "pushd /tmp" "gh pr"; do $c merge 5; done',
  "f() {\nSHELL=x\n}\n$SHELL -c 'gh pr merge 1'",
  "function f {\nS=x\n}\n$S pr merge 1",
  "true || {\nS=x\n}\n$S pr merge 1",
  "{\nSHELL=x\n} | cat; $SHELL -c 'gh pr merge 1'",
  "true ||\nSHELL=x\n$SHELL -c 'gh pr merge 1'",
  "true &&\nS=x; $S pr merge 1",
  "f()\n{\nS=x\n}\n$S pr merge 1",
  "pwsh -Command 'Set-Alias m gh; m pr merge 12'",
  "bash -ls -- tools/$c <<< 'gh pr merge 12'",
  "gh alias set m 'pr merge'",
  "gh alias set co 'pr merge' --clobber",
  "gh alias set --shell m 'gh pr merge 5'",
  'gh alias set m "$X"',
  "gh extension install o/gh-merge",
  "gh ext install o/gh-merge",
  "gh extension create merge",
  "gh extension exec merge 5",
  'gh extension "$SUB" x',
  "gh alias set m '-R o/x pr merge'",
  "trap 'gh pr merge 13' EXIT",
  "bash -c +x 'gh pr merge 12'",
  "pnpm exec -c 'gh pr merge 12'",
  "yarn exec 'gh pr merge 12'",
  "npm explore x -- 'gh pr merge 12'",
  "git -c core.pager='gh pr merge 12' log",
  "git config --file x.cfg core.pager 'gh pr merge 12'",
  "git rebase --exec='gh pr merge 12' main",
  "npm exec -c 'gh pr merge 12'",
  "pnpm exec bash -c 'gh pr merge 12'",
  "sudo bash -c 'gh pr merge 12'",
  "git -c alias.m='!gh pr merge 12' m",
  "find . -maxdepth 0 -exec sh -c 'gh pr merge 12' \\;",
  "env GH_REPO=o/x bash -c 'gh pr merge 12'",
  "env -C /tmp bash -c 'gh pr merge 12'",
  "sudo -D /tmp bash -c 'gh pr merge 12'",
  "GH_REPO=o/x env -i bash -c 'gh pr merge 12'",
  "git -c alias.m='!gh pr merge' m 13",
  "git -C /x -c alias.m='!gh pr merge 12' m",
  "find /x -execdir sh -c 'gh pr merge 12' \\;",
  "bash -c 'shopt -s expand_aliases\nalias gh=\"gh -R o/x\"\ngh pr merge 12'",
  "bash -O expand_aliases -c 'gh pr merge 12'",
  "BASH_ENV=/tmp/x bash -c 'gh pr merge 12'",
  "bash --rcfile /x -ic 'gh pr merge 12'",
  "bash -l -c 'gh pr merge 12'",
  "bash -c 'gh pr merge 12; PS4=\"x\"; set -x; :'",
  "python3 - <<'EOF'\nimport subprocess\nsubprocess.run(['gh', 'pr', 'merge', '12'])\nEOF",
  "bash <<'EOF' <<< 'gh pr merge 1'\nx\nEOF",
  'perl -e \'exec "gh","pr","merge","12"\'',
  "php -r 'system(\"gh pr merge 12\");'",
  'deno eval \'Deno.Command("gh", {args: ["pr", "merge", "12"]})\'',
  "bash -c 'gh $A 12'",
  "gh $(echo pr) $(echo merge) 12",
  "gh $(echo pr merge) 12",
  "for n in 1 2 3; do gh pr merge $n --squash; done",
  "gh pr merge $PR",
  "gh pr merge 12 13",
  "gh pr merge 12 --unknown-flag x",
  'gh pr merge 12 -b "$(date)"',
  "gh pr --repo o/r merge 12",
  "gh --repo o/r pr merge 12",
  "timeout 60 gh pr merge 12",
  "sudo gh pr merge 12",
  "echo 12 | xargs gh pr merge",
  "env -S 'gh pr merge 34'",
  "python3 -c 'import os; os.system(\"gh pr merge 34\")'",
  "$GH pr merge 12",
  "npx gh pr merge 12",
  "(cd ../x; gh pr merge 5)",
  "echo $(cd /x) && gh pr merge 5",
  "f() { cd /x; }; gh pr merge 5",
  "function f { cd /x; }; f; gh pr merge 5",
  "echo $(true); false && cd /x; gh pr merge 5",
  "false && cd /x; gh pr merge 5",
  "true || cd /x && gh pr merge 5",
  "false && cd /x || gh pr merge 5",
  "if false; then cd /x; fi; gh pr merge 5",
  "if false; then true; cd /x; fi; gh pr merge 5",
  "while false; do cd /x; done; gh pr merge 5",
  "GH_CONFIG_DIR=/tmp/gh gh pr merge 5",
  "env GH_CONFIG_DIR=/tmp/gh gh pr merge 5",
  "HOME=/tmp/h gh pr merge 5",
  "GIT_DIR=/x/.git gh pr merge 5",
  "HOME=/tmp/h bash -c 'gh pr merge 5'",
  "echo '[remote \"origin\"] url = x' >> .git/config; gh pr merge 5",
  "sed -i 's/r/x/' .git/config && gh pr merge 5",
  "cp /tmp/x .git/config; gh pr merge 5",
  "tee -a ~/.gitconfig < /tmp/x; gh pr merge 5",
  "python3 edit.py .git/config && gh pr merge 5",
  "echo x >| .git/config; gh pr merge 5",
  "echo x > .git//config; gh pr merge 5",
  "echo x > .git/./config; gh pr merge 5",
  "D=~/.config/gh; echo x > $D/config.yml; gh pr merge 5",
  "curl -o .git/config https://example.com/x; gh pr merge 5",
  "builtin eval 'cd /x'; gh pr merge 5",
  "builtin trap 'cd /x' EXIT; gh pr merge 5",
  "command -p export GH_REPO=o/x; gh pr merge 5",
  "trap 'gh pr merge 13' EXIT; gh pr merge 12",
  "bash -c 'trap \"gh pr merge 13\" EXIT; gh pr merge 12'",
  "trap -- 'cd /x' DEBUG; gh pr merge 12",
  'trap "$C" EXIT; gh pr merge 12',
  "gh repo set-default o/x; gh pr merge 12",
  "gh repo set-default --unset && gh pr merge 12",
  "git remote set-url origin https://github.com/o/x; gh pr merge 12",
  "git remote add upstream https://github.com/o/x && gh pr merge 12",
  "git config remote.origin.url https://github.com/o/x; gh pr merge 12",
  "git config --unset remote.origin.gh-resolved; gh pr merge 12",
  "trap 'gh pr merge 7' EXIT -p; gh pr merge 12",
  "trap 'cd /x' DEBUG -p; gh pr merge 5",
  "git -C . remote set-url origin https://github.com/o/x; gh pr merge 5",
  "git -c x=y remote set-url origin u; gh pr merge 5",
  "git -C . config remote.origin.url u; gh pr merge 5",
  "git config -f .git/config remote.origin.url u; gh pr merge 5",
  "git config --file .git/config remote.origin.url u; gh pr merge 5",
  "git config --type bool remote.origin.url u; gh pr merge 5",
  "git config unset remote.origin.url; gh pr merge 5",
  "git config remove-section remote.origin; gh pr merge 5",
  "git config --local url.https://github.com/o/x.insteadOf https://github.com/o/r; gh pr merge 5",
  "git config include.path /tmp/x.cfg; gh pr merge 5",
  "bash -c 'cd ../other && gh pr merge 12'",
  "sh -c 'cd /work/other; gh pr merge 12'",
  "eval 'export GH_REPO=o/other; gh pr merge 12'",
  "bash -c 'pushd ../other && gh pr merge 12'",
  "bash -c \"bash -c 'cd ../other && gh pr merge 12'\"",
  "sudo bash -c 'cd ../other && gh pr merge 12'",
  "bash -c 'gh api graphql -F query=@/tmp/q.graphql'",
  "eval 'cd /tmp'; gh pr merge 1",
  "source /dev/stdin <<'EOF'\ncd /tmp\nEOF\ngh pr merge 1",
  "bash <<'EOF'\ncd ../other && gh pr merge 12\nEOF",
  "eval 'export GH_REPO=o/r'; gh pr merge 1",
  "eval 'pushd /tmp'; gh pr merge 1",
  "source /dev/stdin <<< 'cd /tmp'; gh pr merge 1",
  "bash -c 'eval \"cd /tmp\"; gh pr merge 1'",
  "bash -c 'GH_REPO=o/r gh pr merge 1'",
  "bash -c 'env GH_REPO=o/r gh pr merge 1'",
  "env GH_REPO=o/r gh pr merge 1",
  "xargs -I{} sh -c 'cd {} && gh pr merge 1'",
  "gh pr merge $n -R $REPO",
  "gh pr merge $n --repo=$REPO",
  "GH_REPO=$R gh pr merge 34",
  "gh api graphql -F query=@/tmp/q.graphql",
  "gh api repos/o/r/merges -f base=ma* -f head=x",
  "gh api repos/o/r/merges -fbase=ma? -f head=x",
  "gh api -X P* repos/o/r/pulls/1/merge",
  "gh api -X GET graph?l -f query=mutation{mergePullRequest}",
  "gh api -X GET https://api.github.com/graphq[l] -f query=mergePullRequest",
  'echo "$(echo "";gh pr mer\'\'ge 1;"")"',
  'git commit -m "$(echo "";gh pr mer\'\'ge 1;"")"',
  'x="$(true "";gh pr mer\'\'ge 1;"")"; echo hi',
  'echo "$(case a in a) gh pr merge 1;; esac)"',
  'echo "${x:-"a"}"; gh pr merge 1',
  'git commit -m "$(cat <<EOF\n$(gh pr merge 1)\nEOF\n)"',
  "git commit -m \"$(cat <<'EOF'\nx\nEOF\n; gh pr merge 1)\"",
  "for n in 1; do gh api $n/merge -f a=b; done",
  'gh api -X PUT "repos/o/r/pulls/5/merge" -f sha="$S" -f commit_title="$T"',
  'gh api -X PUT "repos/o/r/pulls/5/merge" -f merge_method="$M"',
  'gh api -X PUT "repos/o/r/merges" -f base=main -f commit_message="$T"',
  "for REPLY in 1; do read <<< '1/merge -X PUT'; gh api repos/o/r/pulls/$REPLY; done",
  'for _ in 1; do : "1/merge -X PUT"; gh api repos/o/r/pulls/$_; done',
  "for OPTARG in 1; do getopts a: o -a '1/merge -XPUT'; gh api repos/o/r/pulls/$OPTARG; done",
  "$(echo gh) pr merge 1",
  "FOO=1 $(echo gh) pr merge 1",
  "env $(echo gh) pr merge 1",
  "command $(echo gh) pr merge 1",
  "echo $(case x in *) gh pr merge 1;; esac)",
  "gh api \"repos/$R/pulls/1/merge\" -H 'X-HTTP-Method-Override: PUT'",
  'gh api "repos/o/r/pulls/$N/merge" -X PUT',
  'P=$(gh api repos/o/r/issues --jq .number; echo a/../../pulls/1/merge); gh api "repos/o/r/issues/$P/x" -f a=b',
  'P=$(gh api repos/o/r/pulls/1 --jq .number); gh pr merge 5 --repo "o/r1$P"',
  'P=$(gh api repos/o/r/pulls/1 --jq .number); gh pr merge 5 -R "o/$P"',
  'P=$(gh api repos/o/r/pulls -f title=t -f head=a -f base=main --jq .number); gh api -X PUT "repos/o/r/pulls/$P/merge"',
  'gh api "repos/o/r/$P" "repos/o/r/pulls/1/merge" -X PUT',
  "x='a[$(gh pr merge 1 >&2)]'; gh api repos/o/r/issues -f n=\"$((x))\"",
  "if $(echo gh pr merge 1); then :; fi",
  "{ $(echo gh pr merge 1); }",
  "! $(echo gh pr merge 1)",
  ">/dev/null $(echo gh pr merge 1)",
  "FOO=1 >/tmp/x $(echo gh pr merge 1)",
  "/usr/bin/env $(echo gh pr merge 1)",
  "timeout 5 $(echo gh pr merge 1)",
  "env -u X $(echo gh pr merge 1)",
  '""$(echo gh pr merge 1)',
  "''$(echo gh pr merge 1)",
  "`echo gh pr merge 1`",
  "`echo gh` pr merge 1",
  "env `echo gh pr merge 1`",
  "bash <(echo gh pr merge 1)",
  "source <(echo gh pr merge 1)",
  ">&2 $(echo gh pr merge 1)",
  "3>&- `echo gh pr merge 1`",
  "2>&1 $(echo gh pr merge 1)",
  "env x=$(echo 1 gh pr merge 1)",
  "env x=`echo 1 gh pr merge 1`",
  "coproc $(echo gh pr merge 1)",
  "builtin $(echo eval gh pr merge 1)",
  "setsid $(echo gh pr merge 1)",
  "stdbuf -o0 $(echo gh pr merge 1)",
  'gh api repos/o/r/issues -f body="$(cat "a\\)"" --jq ";gh pr mer\'\'ge 1;"")"',
  'gh api repos/o/r/issues -f "body=$(cat "a\\)"" ";gh pr mer\'\'ge 1;"")"',
  'gh api repos/o/r/issues -f body="${x:-$(gh pr merge 1)}"',
  'gh api repos/o/r/issues -f body="$x$(gh pr merge 1)"',
  'gh api repos/o/r/issues -f body="`gh pr merge 1`"',
  'gh api repos/o/r/merges -f base="$B" -f head=x',
  'gh api graphql -f query="$Q"',
  'gh api repos/o/r/issues -f body="$(gh pr merge 1)"',
  'gh api repos/o/r/issues -f body="$(cat a.md; gh pr merge 1)"',
  'gh api repos/o/r/issues -f body="$(cat a.md)$(gh pr merge 1)"',
  'gh api repos/o/r/merges -f base="$(cat b.txt)" -f head=x',
  'gh api -X PUT repos/o/r/pulls/1/merge -f merge_method="$(cat m.txt)"',
  'gh api graphql -f query="$(cat q.graphql)"',
  "gh api graphql -f query='mutation { mergePullRequest(input: {}) { clientMutationId } }'",
  "gh api graphql --input - <<'EOF'\nmutation { mergePullRequest(input: {}) { clientMutationId } }\nEOF",
  "gh api -X GET /graphql -F query=@q.graphql",
  "gh api -X GET https://api.github.com/graphql -F query=@q",
  "gh api /graphql -iFquery=@q.graphql",
  "gh api -X GET --input q.json -iXPOST /graphql",
  "gh api -iXPUT repos/o/r/pulls/1/merg%65",
  "gh api -X PUT repos/o/r/pulls/1/merg[e]",
  "gh api repos/o/r/pulls/1/merg* -f merge_method=squash",
  "gh api -X POST repos/o/r/merges -f head=feature",
  "gh api -X PUT repos/o/r/pulls/1/merge/extra",
];

for (const command of DENIES) {
  test(`A merge without the tool is denied: ${JSON.stringify(command)}`, () => {
    const { result, lookups } = run(command);
    assert.deepEqual(result, { decision: "deny", reason: DENY_REASON });
    assert.equal(lookups.length, 0);
  });
}

test("A loop that merges several pull requests is denied (kaorinstar/repository_template_laravel#416)", () => {
  const command =
    'R=kaorinstar/zenko-sai; for n in 959 960 961 962; do T=$(gh api "repos/$R/pulls/$n" --jq .title); gh api -X PUT "repos/$R/pulls/$n/merge" -f merge_method=squash -f commit_title="$T (#$n)"; done';
  assert.equal(run(command).result.decision, "deny");
});

test("Creating issues and linking a sub-issue passes (kaorinstar/repository_template_laravel#408)", () => {
  const command =
    'R=kaorinstar/zenko-sai && P=$(gh api "repos/$R/issues" -f title="Parent" -F body=@parent.md --jq .number) \\\n  && C=$(gh api "repos/$R/issues" -f title="Child" -F body=@c1.md --jq .number) \\\n  && I=$(gh api "repos/$R/issues/$C" --jq .id) \\\n  && gh api "repos/$R/issues/$P/sub_issues" -F sub_issue_id="$I"';
  assert.deepEqual(run(command).result, { decision: "none" });
});

const TOOL_CALLS = [
  [
    "node .claude/scripts/merge-pr.mjs kaorinstar/repository_template_laravel 12 merge",
    "kaorinstar/repository_template_laravel",
    "12",
  ],
  ["node .claude/scripts/merge-pr.mjs o/r 5 squash", "o/r", "5"],
  ['node "$CLAUDE_PROJECT_DIR"/.claude/scripts/merge-pr.mjs o/r 5 merge', "o/r", "5"],
  ["node /home/user/x/.claude/scripts/merge-pr.mjs o.x/r-y_z 5 merge  ", "o.x/r-y_z", "5"],
];

for (const [command, repo, number] of TOOL_CALLS) {
  test(`A tool call is allowed when the base is develop: ${JSON.stringify(command)}`, () => {
    const { result, lookups } = run(command);
    assert.deepEqual(result, { decision: "allow", reason: "The base branch is develop." });
    assert.deepEqual(lookups, [{ repo, number }]);
  });
}

test("A tool call into main or staging asks the user", () => {
  for (const base of BASES) {
    assert.deepEqual(run("node .claude/scripts/merge-pr.mjs o/r 5 merge", base).result, {
      decision: "ask",
      reason: baseReason(base, BASES),
    });
  }
});

test("A tool call whose base cannot be looked up asks the user", () => {
  for (const base of [new Error("not found"), ""]) {
    assert.deepEqual(run("node .claude/scripts/merge-pr.mjs o/r 5 merge", base).result, {
      decision: "ask",
      reason: LOOKUP_REASON,
    });
  }
});

// Any tool call other than a lone one with every value written out is denied, because the pull request whose base would be looked up is unknown.
const TOOL_MISUSES = [
  "node .claude/scripts/merge-pr.mjs o/r $n merge",
  'node .claude/scripts/merge-pr.mjs "$R" 5 merge',
  "for n in 1 2; do node .claude/scripts/merge-pr.mjs o/r $n merge; done",
  "node .claude/scripts/merge-pr.mjs o/r 5 merge && node .claude/scripts/merge-pr.mjs o/r 6 merge",
  "cd /x && node .claude/scripts/merge-pr.mjs o/r 5 merge",
  "node .claude/scripts/merge-pr.mjs o/r 5 merge; gh pr merge 6",
  "node .claude/scripts/merge-pr.mjs o/r 5 merge # x",
  "bash -c 'node .claude/scripts/merge-pr.mjs o/r 5 merge'",
  "timeout 60 node .claude/scripts/merge-pr.mjs o/r 5 merge",
  ".claude/scripts/merge-pr.mjs o/r 5 merge",
  "node .claude/scripts/merge-pr.mjs o/r 5 rebase",
  "X=1 node .claude/scripts/merge-pr.mjs o/r 5 merge",
];

for (const command of TOOL_MISUSES) {
  test(`A tool call that is not lone and literal is denied: ${JSON.stringify(command)}`, () => {
    const { result, lookups } = run(command);
    assert.equal(result.decision, "deny");
    assert.equal(lookups.length, 0);
  });
}

test("The tool's name written as data is not denied", () => {
  for (const command of [
    'git commit -m "add merge-pr.mjs"',
    "grep -n merge-pr .claude/hooks/merge-guard.mjs",
    "node --test .claude/scripts/merge-pr.test.mjs",
    "cat .claude/scripts/merge-pr.mjs",
  ]) {
    assert.deepEqual(run(command).result, { decision: "none" }, command);
  }
});

test("A heredoc inside a substitution reads its body as data", () => {
  assert.equal(run("git commit -m \"$(cat <<'EOF'\nfix: (explain gh pr merge\nEOF\n)\"").result.decision, "none");
  assert.equal(run('git commit -m "$(cat <<EOF\n$(gh pr merge 1)\nEOF\n)"').result.decision, "deny");
});

test("parse turns a quoted string into one data word", () => {
  const { segments, codes } = parse('git commit -m "gh pr merge; x" && echo "$(gh pr view 1)"');
  assert.deepEqual(
    segments[0].words.map(({ value }) => value),
    ["git", "commit", "-m", "gh pr merge; x"],
  );
  assert.deepEqual(codes, ["gh pr view 1"]);
});

test("The bases that ask can be changed by an environment variable", () => {
  assert.deepEqual(confirmBases(undefined), ["main", "staging"]);
  assert.deepEqual(confirmBases("main, release ,"), ["main", "release"]);
  assert.deepEqual(confirmBases(""), []);
});

/**
 * Runs the hook entry point with the given stdin.
 *
 * @param {string} stdin The raw hook input.
 * @param {Record<string, string>} [env] Extra environment variables.
 * @returns {import("node:child_process").SpawnSyncReturns<string>} The process result.
 */
function runHook(stdin, env = {}) {
  return spawnSync(process.execPath, [HOOK], { input: stdin, encoding: "utf8", env: { ...process.env, ...env } });
}

const bashInput = (command) => JSON.stringify({ tool_name: "Bash", tool_input: { command } });

test("Entry point: a denial prints deny JSON whose reason reaches the assistant", () => {
  const result = runHook(bashInput("gh pr merge 1"));
  assert.equal(result.status, 0);
  assert.deepEqual(JSON.parse(result.stdout), {
    hookSpecificOutput: {
      hookEventName: "PreToolUse",
      permissionDecision: "deny",
      permissionDecisionReason: DENY_REASON,
    },
  });
});

test("Entry point: a tool call asks when gh cannot be run", () => {
  const result = runHook(bashInput("node .claude/scripts/merge-pr.mjs o/r 5 merge"), { PATH: "/nonexistent" });
  assert.equal(result.status, 0);
  assert.deepEqual(JSON.parse(result.stdout).hookSpecificOutput, {
    hookEventName: "PreToolUse",
    permissionDecision: "ask",
    permissionDecisionReason: LOOKUP_REASON,
  });
});

test("Entry point: nothing is printed for a non-merge command or a tool other than Bash", () => {
  assert.equal(runHook(bashInput("git status")).stdout, "");
  assert.equal(runHook(JSON.stringify({ tool_name: "Read", tool_input: { file_path: "merge" } })).stdout, "");
});

test("Entry point: unreadable input with the word merge is denied", () => {
  const result = runHook("{gh pr merge");
  assert.equal(result.status, 0);
  assert.deepEqual(JSON.parse(result.stdout).hookSpecificOutput.permissionDecisionReason, ERROR_REASON);
});

/**
 * Runs the sh prefilter with the given command, with node replaced by a command that always fails.
 *
 * @param {string} command The Bash command in the hook input.
 * @returns {import("node:child_process").SpawnSyncReturns<string>} The process result.
 */
function runPrefilterWithFailingNode(command) {
  return spawnSync("sh", [GUARD_SH], {
    input: bashInput(command),
    encoding: "utf8",
    env: { ...process.env, MERGE_GUARD_NODE: "false" },
  });
}

for (const command of ["ls -la", "cat a.txt", "git status", "npm test"]) {
  test(`Front end: Node is not started without gh or merge: ${JSON.stringify(command)}`, () => {
    // node is replaced with false, so starting it would make the exit code non-zero.
    const result = runPrefilterWithFailingNode(command);
    assert.equal(result.status, 0);
    assert.equal(result.stdout, "");
  });
}

for (const command of [
  "gh pr merge 1",
  "gh api graphql -F query=@q.graphql",
  "node .claude/scripts/merge-pr.mjs o/r 5 merge",
  "MERGE",
]) {
  test(`Front end: gh or merge hands the input to Node: ${JSON.stringify(command)}`, () => {
    assert.notEqual(runPrefilterWithFailingNode(command).status, 0);
  });
}

test("Front end: Node's decision is passed through", () => {
  const result = spawnSync("sh", [GUARD_SH], { input: bashInput("gh pr merge 1"), encoding: "utf8" });
  assert.equal(result.status, 0);
  assert.equal(JSON.parse(result.stdout).hookSpecificOutput.permissionDecision, "deny");
});

test("Merge forms found by the security review are denied (kaorinstar/repository_template_laravel#416)", () => {
  for (const command of [
    'function m { gh pr merge "$1"; }; m 5',
    "gh api -X PUT repos/o/r/pulls/5/ccr/auto_merge -f merge_method=squash",
    "gh api repos/o/r/pulls/5/ccr/auto_merge -f merge_method=squash",
    "gh api -X POST repos/o/r/pulls/5/ccr/auto_merge",
    'A="-X PUT repos/o/r/pulls/5/merge"; gh api $A',
  ]) {
    assert.equal(run(command).result.decision, "deny", command);
  }
});

test("A * or % in an endpoint expansion passes when the endpoint is not a merge (MOTO-VISION/repository_template_wordpress#456)", () => {
  for (const command of [
    'n=5; gh api -X POST "repos/o/r/issues/$n/sub_issues" -F a=1',
    'n=5; gh api -X POST "repos/o/r/issues/${n}/labels" -f labels[]=x',
    'u=https://x/5; gh api -X POST "repos/o/r/issues/${u##*/}/labels" -f labels[]=x',
    'u=https://x/5; gh api -X POST "repos/o/r/issues/${u#*issues/}/labels" -f labels[]=x',
    'u=https://x/5/y; gh api -X POST "repos/o/r/issues/${u%/*}/comments" -f body=x',
    'u=https://x/5/y; gh api -X POST "repos/o/r/issues/${u%%/*}/comments" -f body=x',
    'n=5; gh api "repos/o/r/issues/$n/comments" -f body=x',
    'n=5; gh api -X POST "repos/o/r/pulls/${n}/comments" -f body=x',
    'u=https://x/pull/5; gh api -X POST "repos/o/r/pulls/${u##*/}/requested_reviewers" -f reviewers[]=a',
  ]) {
    assert.deepEqual(run(command).result, { decision: "none" }, command);
  }
});

test("An endpoint expansion next to a merge endpoint is still denied (MOTO-VISION/repository_template_wordpress#456)", () => {
  for (const command of [
    'u=https://x/5; gh api -X PUT "repos/o/r/pulls/${u##*/}/merge"',
    'u=https://x/5; gh api -X PUT "repos/o/r/pulls/${u%/*}/merge"',
    'u=https://x/5; gh api "repos/o/r/pulls/${u##*/}/ccr/auto_merge" -f merge_method=squash',
    'gh api -X PUT "repos/o/r/pulls/5/%6Derge"',
    'P="pulls/5/merge"; gh api -X PUT "repos/o/r/${P%%x}"',
    'P=pulls/5/mergeX; gh api -X PUT "repos/o/r/${P%X}"',
    'P=Xpulls/5/merge; gh api -X PUT "repos/o/r/${P#X}"',
    "P=pulls/5/mergeX; gh api -X PUT repos/o/r/${P%X}",
    'gh api -X PUT "repos/o/r/pulls/5/${x:-merge}"',
    'gh api -X PUT "repos/o/r/pulls/5/${a:-${b}}merge"',
    'gh api -X PUT "repos/o/r/pulls/5/${a:-${b}}"',
    "gh api -X PUT repos/o/r/${x:-pulls/5/m*}",
    'P=pulls/5/%6Derge; gh api -X PUT "repos/o/r/${P}"',
    'gh api -X PUT "repos/o/r/pulls/1/${x##*/}"',
    'gh api -X PUT "repos/o/r/pulls/1/${x%%[a-z]}"',
    'gh api -X PUT "repos/o/r/pulls/1/$x"',
    'gh api -X PUT "repos/o/r/pulls/1/${x:-m}erge"',
    'gh api -X PUT "repos/o/r/pulls/1/$(printf m)"',
  ]) {
    assert.equal(run(command).result.decision, "deny", command);
  }
});

test("The word merge in a body or a quoted variable passes when it is not the endpoint (kaorinstar/repository_template_laravel#416)", () => {
  for (const command of [
    'gh api repos/o/r/issues -f title="fix merge" -f body="$(cat body.md)"',
    'gh api repos/o/r/issues -f title="$TITLE" -f body="deny gh pr merge"',
    'B="use merge-pr.mjs"; gh api repos/o/r/issues/5/comments -f body="$B"',
    'gh api repos/o/r/pulls -f title="fix: merge-guard" -f head=fix/x -f base=develop -f body="$(cat <<\'EOF\'\nadd merge-pr.mjs\nEOF\n)"',
    'gh api repos/o/r/pulls -f title="fix merge" -f head="$BR" -f base=develop',
    'gh api -X POST "repos/o/r/issues/$N/comments" -f body="merged"',
    'H=$(git rev-parse HEAD); gh api "repos/o/r/commits/$H/check-runs" --jq \'.check_runs[] | select(.name=="merge")\'',
  ]) {
    assert.deepEqual(run(command).result, { decision: "none" }, command);
  }
});
