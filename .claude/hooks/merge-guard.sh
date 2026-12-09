#!/bin/sh
# The front end of the PreToolUse(Bash) hook. It decides nothing except whether to start Node.
#
# Why sh sits in front: PreToolUse runs on every Bash call. Attaching merge-guard.mjs directly makes
# every Bash call, ls and cat included, wait for Node to start (0.7-1.9 s per call was measured on Windows).
# merge-guard.mjs only acts when the input contains gh or merge, so Node is not started otherwise.
#
# Do not decide here whether a command really merges. merge-guard.mjs handles quotes and heredocs.
# Narrowing this filter too far misses what should be stopped. When in doubt, hand it to Node.
#
# Output and exit code: Node's, passed through. When Node is not started, nothing and 0.
set -u

INPUT=$(cat)

# No grep: starting one more process adds time to every Bash call.
case "$INPUT" in
    *gh*|*[Mm][Ee][Rr][Gg][Ee]*) ;;
    *) exit 0 ;;
esac

# MERGE_GUARD_NODE is used by the tests only, to replace node and see whether it was started.
printf '%s' "$INPUT" | "${MERGE_GUARD_NODE:-node}" "$(dirname "$0")/merge-guard.mjs"
