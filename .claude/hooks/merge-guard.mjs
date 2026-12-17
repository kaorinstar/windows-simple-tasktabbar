/**
 * PreToolUse hook: keeps every pull request merge on one path, and asks the user before a merge into a protected base.
 *
 * The only accepted way to merge is `node .claude/scripts/merge-pr.mjs <owner/name> <number> <merge|squash>`, written
 * as the whole command with literal values. For that command the hook looks the base up; a base in
 * CLAUDE_CONFIRM_MERGE_BASES (default "main,staging") gets "ask", any other base gets "allow".
 *
 * Every other command that may merge a pull request gets "deny". A deny reason is shown to Claude and an ask reason
 * only to the user (https://code.claude.com/docs/en/hooks, PreToolUse decision control), so a deny makes the AI
 * rewrite the command with the tool, while an ask made the user approve forms the AI kept writing (#416).
 * Commands that cannot merge pass without output, even when their text contains the word "merge".
 *
 * The aim is to stop accidental merges, not someone who hides a merge on purpose. Code the hook cannot read (a
 * variable as the command, `bash -c "$X"`, `node -e`) is denied only when the command text mentions a merge.
 *
 * Output: nothing, or a JSON decision on stdout. The exit code is always 0.
 */

import { execFileSync } from "node:child_process";
import { pathToFileURL } from "node:url";

const EXIT_OK = 0;
const LOOKUP_TIMEOUT_MS = 10000;
const DEFAULT_CONFIRM_MERGE_BASES = "main,staging";

// A call to the tool with every value written out. A call chained to another command does not match.
const TOOL_CALL =
  /^\s*node\s+(?:(?:"\$CLAUDE_PROJECT_DIR"|\$CLAUDE_PROJECT_DIR|[\w./-]+)\/)?\.claude\/scripts\/merge-pr\.mjs\s+([\w.-]+\/[\w.-]+)\s+([1-9][0-9]*)\s+(merge|squash)\s*$/;
// Text that points at a merge. The names merge-guard and merge-pr.mjs, and merge_method, do not match.
const MERGE_TEXT = /\bmerges?\b(?![-.])|mergePullRequest|merge-pr\.mjs/i;
// Code that cannot be read and could lead to a merge.
const RISKY_CODE = /\bmerges?\b(?![-.])|mergePullRequest|merge-pr\.mjs|graphql/i;
// auto_merge is the setting under which GitHub merges once the checks have finished.
const MERGE_ENDPOINT = /(?:^|\/)(?:merges?|auto_merge)(?:[/?#]|$)/i;
// The shape of a merge endpoint inside a command. Used to recognise an endpoint built from a variable.
const MERGE_PATH_TEXT = /\/(?:merges?|auto_merge)\b|%/i;
// Parameter expansions inside an endpoint (${n}, ${u##*/}, ${u%/*}). Their * and % belong to the expansion, not to the endpoint (MOTO-VISION/repository_template_wordpress#456).
const PARAM_EXPANSION = /\$\{[^{}$`]*\}/g;
// An expansion builds the endpoint from text written in the command. Without the word merge or a %xx in the command, it cannot become a merge endpoint.
const EXPANSION_MERGE_TEXT = /merge|%[0-9a-f]{2}/i;
const SHELL_KEYWORDS = new Set([
  "if",
  "then",
  "else",
  "elif",
  "fi",
  "do",
  "done",
  "while",
  "until",
  "{",
  "}",
  "!",
  "time",
  "case",
  "esac",
  "in",
  "[[",
  "]]",
]);
const LOOP_KEYWORDS = new Set(["for", "select", "case"]);
const SHELLS = new Set(["sh", "bash", "zsh", "dash", "ksh", "mksh", "ash", "hush", "fish"]);
const INTERPRETERS = new Set([
  "node",
  "nodejs",
  "bun",
  "deno",
  "python",
  "python3",
  "perl",
  "ruby",
  "php",
  "pwsh",
  "powershell",
  "osascript",
  "Rscript",
  "lua",
  "tclsh",
]);
// Programs that run the words after them as a command. Flags that take a value are not told apart: the first word that is not a flag is taken as the command.
const WRAPPERS = new Set([
  "busybox",
  "toybox",
  "coproc",
  "env",
  "sudo",
  "doas",
  "command",
  "builtin",
  "exec",
  "nohup",
  "nice",
  "ionice",
  "timeout",
  "time",
  "stdbuf",
  "xargs",
  "setsid",
  "chrt",
  "taskset",
  "flock",
  "unbuffer",
  "caffeinate",
  "watch",
  "parallel",
  "strace",
  "ltrace",
  "runuser",
  "chroot",
]);
// Programs that run a string or a file as a command without this hook reading it. Stopped when merge text appears.
const STRING_RUNNERS = new Set([
  "eval",
  "trap",
  "ssh",
  "su",
  "script",
  "find",
  "make",
  "just",
  "npx",
  "npm",
  "pnpm",
  "yarn",
  "bunx",
  "composer",
]);
// The shape of a pull request merge inside a string. Used to check git setting values (git -c alias.m='!gh pr merge').
const PR_MERGE_TEXT = /\bpr\s+merge\b|pulls\/[^\s'"]*\/merges?\b|mergePullRequest|merge-pr\.mjs/i;
// Built-in gh commands that never merge. A word not listed here may be an alias (gh alias).
const GH_NON_MERGE_COMMANDS = new Set([
  "agent-task",
  "alias",
  "attestation",
  "auth",
  "browse",
  "cache",
  "codespace",
  "completion",
  "config",
  "copilot",
  "extension",
  "gist",
  "gpg-key",
  "help",
  "issue",
  "label",
  "org",
  "preview",
  "project",
  "release",
  "repo",
  "ruleset",
  "run",
  "search",
  "secret",
  "ssh-key",
  "status",
  "variable",
  "version",
  "workflow",
]);
const GH_VALUE_FLAGS = new Set(["-R", "--repo", "--hostname"]);
const API_VALUE_FLAGS = new Set([
  "-H",
  "--header",
  "-q",
  "--jq",
  "-t",
  "--template",
  "--hostname",
  "--cache",
  "-p",
  "--preview",
]);
const API_FIELD_FLAGS = new Set(["-f", "-F", "--field", "--raw-field"]);

export const DENY_REASON =
  "Stopped because this command could merge a pull request. Merge a pull request with `node .claude/scripts/merge-pr.mjs <owner/name> <number> <merge|squash>`, one pull request per command, with every value written out and nothing chained to it. If the command is not a merge, rewrite it without the word merge, a variable, a loop or bash -c in the endpoint.";
export const LOOKUP_REASON = "The base branch of the pull request could not be looked up, so the user is asked.";
export const ERROR_REASON =
  "Stopped because the hook failed. To merge a pull request, run merge-pr.mjs on its own with every value written out.";

/**
 * Builds the reason for a merge into a protected base.
 *
 * @param {string} base The base branch of the pull request.
 * @param {string[]} bases The protected bases.
 * @returns {string} The reason shown to the user.
 */
export function baseReason(base, bases) {
  return `The base branch is ${base}. A merge into ${bases.join(", ")} is confirmed by the user.`;
}

/**
 * Reads the protected bases from the environment value.
 *
 * @param {string | undefined} value The comma-separated base names.
 * @returns {string[]} The base names.
 */
export function confirmBases(value) {
  return (value ?? DEFAULT_CONFIRM_MERGE_BASES)
    .split(",")
    .map((base) => base.trim())
    .filter((base) => "" !== base);
}

/**
 * Reads the text of a command substitution or a backquote up to its closing mark.
 *
 * @param {string} command The whole command.
 * @param {number} start The index just after "$(" or the opening backquote.
 * @param {string} close ")" or the backquote.
 * @returns {{inner: string, end: number} | null} The inner text and the index after the closing mark, or null when unreadable.
 */
function readSubstitution(command, start, close) {
  let depth = 1;
  const heredocs = [];
  for (let index = start; index < command.length; index += 1) {
    const char = command[index];
    const heredoc =
      "`" === close ? null : /^<<(-?)[ \t]*(?:\\|(['"]?))([A-Za-z0-9_.-]+)\2/.exec(command.slice(index, index + 80));
    if (null !== heredoc && "<" !== command[index + 2]) {
      heredocs.push({ delimiter: heredoc[3], tabs: "-" === heredoc[1] });
      index += heredoc[0].length - 1;
    } else if ("\n" === char && 0 < heredocs.length) {
      // Parentheses and quotes inside a heredoc body do not count toward the end of the substitution.
      for (const { delimiter, tabs } of heredocs.splice(0)) {
        for (;;) {
          const lineEnd = command.indexOf("\n", index + 1);
          if (-1 === lineEnd) {
            return null;
          }
          const line = command.slice(index + 1, lineEnd);
          index = lineEnd;
          if ((tabs ? line.replace(/^\t+/, "") : line) === delimiter) {
            break;
          }
        }
      }
    } else if ("\\" === char) {
      index += 1;
    } else if ("`" === close) {
      if ("`" === char) {
        return { inner: command.slice(start, index), end: index + 1 };
      }
    } else if ("'" === char) {
      index = command.indexOf("'", index + 1);
      if (-1 === index) {
        return null;
      }
    } else if ('"' === char) {
      index += 1;
      while (index < command.length && '"' !== command[index]) {
        index += "\\" === command[index] ? 2 : 1;
      }
    } else if ("(" === char) {
      depth += 1;
    } else if (")" === char) {
      depth -= 1;
      if (0 === depth) {
        const inner = command.slice(start, index);
        // The ) of a case pattern cannot be told apart from the end of the substitution.
        return /\bcase\b/.test(inner) ? null : { inner, end: index + 1 };
      }
    }
  }
  return null;
}

/**
 * Splits a shell command into simple commands.
 *
 * Quoted text stays in its word, so `git commit -m "gh pr merge"` is data. The text inside `$( )`, backquotes and
 * `<( )` runs as its own command, so it is returned in codes.
 *
 * @param {string} command The raw Bash command.
 * @returns {{segments: {words: {value: string, dynamic: boolean}[], heredocs: {lines: string[]}[], piped: boolean}[], codes: string[], unreadable: boolean}} The parts.
 */
export function parse(command) {
  const segments = [];
  const codes = [];
  let unreadable = false;
  let words = [];
  let heredocs = [];
  let piped = false;
  let pending = [];
  let word = "";
  let inWord = false;
  let dynamic = false;
  // Expansion marks outside quotes. bash splits them into words, so they can add flags or endpoints.
  let splits = false;
  let skipWord = false;
  let herestring = false;

  const endWord = () => {
    if (inWord && herestring) {
      heredocs.push({ lines: [word], quoted: !dynamic });
      herestring = false;
    } else if (inWord && !skipWord) {
      words.push({ value: word, dynamic, splits });
    }
    if (inWord) {
      skipWord = false;
    }
    word = "";
    inWord = false;
    dynamic = false;
    splits = false;
  };
  const endSegment = (nextPiped = false) => {
    endWord();
    if (0 < words.length || 0 < heredocs.length) {
      segments.push({ words, heredocs, piped });
    }
    words = [];
    heredocs = [];
    piped = nextPiped;
  };
  const substitute = (start, close, quoted = false) => {
    splits ||= !quoted;
    const read = readSubstitution(command, start, close);
    if (null === read) {
      unreadable = true;
      return command.length;
    }
    codes.push(read.inner);
    word += "$(…)";
    inWord = true;
    dynamic = true;
    return read.end;
  };

  const bodySubstitutions = (text) => {
    for (let at = 0; at < text.length; at += 1) {
      if ("\\" === text[at]) {
        at += 1;
      } else if (("$" === text[at] && "(" === text[at + 1]) || "`" === text[at]) {
        const read = readSubstitution(text, at + ("`" === text[at] ? 1 : 2), "`" === text[at] ? "`" : ")");
        if (null === read) {
          unreadable = true;
          return;
        }
        codes.push(read.inner);
        at = read.end - 1;
      }
    }
  };

  let index = 0;
  while (index < command.length) {
    const char = command[index];
    const next = command[index + 1];
    if (" " === char || "\t" === char) {
      endWord();
      index += 1;
    } else if ("#" === char && !inWord) {
      while (index < command.length && "\n" !== command[index]) {
        index += 1;
      }
    } else if ("\\" === char) {
      if ("\n" !== next) {
        word += next ?? "";
        inWord = true;
      }
      index += 2;
    } else if ("'" === char) {
      const end = command.indexOf("'", index + 1);
      if (-1 === end) {
        unreadable = true;
      }
      const stop = -1 === end ? command.length : end;
      word += command.slice(index + 1, stop);
      inWord = true;
      index = stop + 1;
    } else if ('"' === char) {
      inWord = true;
      index += 1;
      while (index < command.length && '"' !== command[index]) {
        const inner = command[index];
        if ("\\" === inner) {
          word += command[index + 1] ?? "";
          index += 2;
        } else if ("$" === inner && "(" === command[index + 1]) {
          index = substitute(index + 2, ")", true);
        } else if ("`" === inner) {
          index = substitute(index + 1, "`", true);
        } else {
          dynamic ||= "$" === inner;
          word += inner;
          index += 1;
        }
      }
      if (index >= command.length) {
        unreadable ||= '"' !== command[command.length - 1];
      }
      index += 1;
    } else if ("$" === char && "(" === next) {
      index = substitute(index + 2, ")");
    } else if ("`" === char) {
      index = substitute(index + 1, "`");
    } else if (("<" === char || ">" === char) && "(" === next && !inWord) {
      // Process substitution also runs another command inside it.
      index = substitute(index + 2, ")");
    } else if ("<" === char && "<" === next && "<" === command[index + 2]) {
      // The word after <<< becomes the command's standard input. It is treated as a body, like a heredoc.
      endWord();
      herestring = true;
      index += 3;
    } else if ("<" === char && "<" === next) {
      const match = /^<<(-?)[ \t]*(?:\\|(['"]?))([A-Za-z0-9_.-]+)\2/.exec(command.slice(index));
      if (null === match) {
        unreadable = true;
        index = command.length;
      } else {
        endWord();
        const body = { lines: [], quoted: /['"\\]/.test(match[0]) };
        heredocs.push(body);
        pending.push({ delimiter: match[3], tabs: "-" === match[1], body });
        index += match[0].length;
      }
    } else if ("\n" === char) {
      endSegment();
      index += 1;
      for (const { delimiter, tabs, body } of pending) {
        while (index < command.length) {
          const lineEnd = command.indexOf("\n", index);
          const end = -1 === lineEnd ? command.length : lineEnd;
          const line = tabs ? command.slice(index, end).replace(/^\t+/, "") : command.slice(index, end);
          index = end + 1;
          if (line === delimiter) {
            break;
          }
          body.lines.push(line);
        }
        if (!body.quoted) {
          // In a body whose delimiter is unquoted, $( ) and ` ` inside it run.
          bodySubstitutions(body.lines.join("\n"));
        }
      }
      pending = [];
    } else if (">" === char || "<" === char || ("&" === char && ">" === next)) {
      // A redirect target is not an argument of the command. When the target is inside the operator, as in 2>&1, the next word is not skipped.
      const match = /^(?:&>>?|>\||[<>]+&?-?[0-9]*)/.exec(command.slice(index));
      if (inWord && /^[0-9]+$/.test(word)) {
        word = "";
        inWord = false;
      }
      endWord();
      skipWord = !/&(?:[0-9]+|-)$/.test(match[0]) || match[0].startsWith("&>");
      index += match[0].length;
    } else if ("|" === char && "|" !== next) {
      endSegment(true);
      index += 1;
    } else if (";" === char || "&" === char || "|" === char || "(" === char || ")" === char) {
      endSegment();
      index += "|" === char || ("&" === char && "&" === next) ? 2 : 1;
    } else {
      // Outside quotes, bash expands $ and {a,b} into other words.
      dynamic ||= "$" === char || ("{" === char && /^\{[^}\s]*(?:,|\.\.)[^}\s]*\}/.test(command.slice(index)));
      splits ||= dynamic;
      word += char;
      inWord = true;
      index += 1;
    }
  }
  endSegment();
  // An unterminated heredoc has no known end to its body.
  return { segments, codes, unreadable: unreadable || 0 < pending.length };
}

/**
 * Returns the program name without its directory.
 *
 * @param {string} value The first word of a command.
 * @returns {string} The base name.
 */
function programName(value) {
  return value.replace(/^.*\//, "");
}

/**
 * Tells whether a gh api call may merge a pull request.
 *
 * @param {{value: string, dynamic: boolean}[]} args The words after "gh api".
 * @param {string} command The whole command.
 * @returns {boolean} True when the call may merge.
 */
function ghApiMayMerge(args, command) {
  let method;
  let methodDynamic = false;
  let fields = false;
  const fieldValues = [];
  const endpoints = [];
  for (let index = 0; index < args.length; index += 1) {
    const { value, dynamic } = args[index];
    const attached = /^(-[a-zA-Z]*[XfF]|--method=|--field=|--raw-field=|--input=)(.+)$/s.exec(value);
    if (/^-[a-zA-Z]*X$/.test(value) || "--method" === value) {
      method = args[index + 1]?.value;
      methodDynamic ||= args[index + 1]?.dynamic ?? true;
      index += 1;
    } else if (null !== attached && /X$|^--method=$/.test(attached[1])) {
      method = attached[2];
      methodDynamic ||= dynamic;
    } else if (API_FIELD_FLAGS.has(value) || "--input" === value) {
      fields = true;
      fieldValues.push(args[index + 1] ?? { value: "", dynamic: true });
      index += 1;
    } else if (null !== attached) {
      fields = true;
      fieldValues.push({ value: attached[2], dynamic });
    } else if (API_VALUE_FLAGS.has(value)) {
      // X-HTTP-Method-Override sends with another method while looking like a GET.
      methodDynamic ||= /^(?:-H|--header)$/.test(value) && /method-override/i.test(args[index + 1]?.value ?? "");
      index += 1;
    } else if (!value.startsWith("-") || dynamic) {
      endpoints.push(args[index]);
    }
  }
  const write = methodDynamic || (undefined === method ? fields : !/^(?:GET|HEAD)$/i.test(method));
  // An unquoted variable can split into words and become a flag or an endpoint. Stopped when the command contains merge endpoint text.
  if (args.some(({ splits }) => splits) && MERGE_PATH_TEXT.test(command)) {
    return true;
  }
  if (1 !== endpoints.length) {
    // A write whose endpoint is unknown is stopped only when the command contains merge text.
    return write && (0 === endpoints.length || RISKY_CODE.test(command) || endpoints.some(({ dynamic }) => dynamic));
  }
  const [{ dynamic, splits }] = endpoints;
  const endpoint = endpoints[0].value.replace(/^(?:https?:\/\/[^/]+)?\/+/i, "");
  if (/^graph/i.test(endpoint)) {
    // A read-only query passes. A mutation, a file, a variable or --input cannot be checked.
    return (
      fieldValues.some(
        ({ value: field, dynamic: fieldDynamic }) => fieldDynamic || /mutation|merge|=@|^@/i.test(field),
      ) || args.some(({ value: arg }) => arg.startsWith("--input"))
    );
  }
  if (!write) {
    return false;
  }
  // A variable after the pull request number may hold merge. Its value may come from outside the command.
  if (/(?:^|\/)pulls\/[^/?]+\/[^?]*[`$]/.test(endpoint)) {
    return true;
  }
  if (/\$\{/.test(endpoint)) {
    const fixedPath = endpoint.replace(PARAM_EXPANSION, "").replace(/\?.*$/, "");
    // Nested expansions are not read. An unquoted * ? [ becomes file names after the expansion.
    if (/\$\{|`/.test(fixedPath) || (splits && /[*?[]/.test(endpoint))) {
      return true;
    }
    return MERGE_ENDPOINT.test(fixedPath) || /[%*?[]/.test(fixedPath) || EXPANSION_MERGE_TEXT.test(command);
  }
  if (MERGE_ENDPOINT.test(endpoint.replace(/\?.*$/, "")) || /[%*?[]/.test(endpoint.replace(/\?.*$/, ""))) {
    return true;
  }
  // An endpoint containing a variable is stopped only when the command contains merge endpoint text. The word "merge" in a body does not stop it.
  return (dynamic || /[`$]/.test(endpoint)) && MERGE_PATH_TEXT.test(command);
}

/**
 * Tells whether a gh command may merge a pull request.
 *
 * @param {{value: string, dynamic: boolean}[]} args The words after "gh".
 * @param {string} command The whole command.
 * @returns {boolean} True when the command may merge.
 */
function ghMayMerge(args, command) {
  const positionals = [];
  for (let index = 0; index < args.length; index += 1) {
    const { value, dynamic } = args[index];
    if (dynamic && 0 === positionals.length) {
      return true;
    }
    if (GH_VALUE_FLAGS.has(value)) {
      index += 1;
    } else if (!value.startsWith("-")) {
      positionals.push(args[index]);
      if ("api" === positionals[0].value) {
        return ghApiMayMerge(args.slice(index + 1), command);
      }
      if (2 === positionals.length) {
        break;
      }
    }
  }
  const [group, sub] = positionals;
  if (undefined === group) {
    return false;
  }
  if ("pr" === group.value) {
    return undefined !== sub && (sub.dynamic || "merge" === sub.value);
  }
  const registers =
    "alias" === group.value ||
    ("extension" === group.value && ["install", "create", "exec", "upgrade"].includes(sub?.value));
  if (registers || sub?.dynamic) {
    // Registering a merge as an alias or an extension makes a later command under another name merge.
    return args.some(({ dynamic }) => dynamic) || MERGE_TEXT.test(args.map(({ value }) => value).join(" "));
  }
  // A word that is not built in may be a gh alias.
  return !GH_NON_MERGE_COMMANDS.has(group.value) && MERGE_TEXT.test(command);
}

/**
 * Tells whether one simple command may merge a pull request.
 *
 * @param {{words: {value: string, dynamic: boolean}[], heredocs: {lines: string[]}[], piped: boolean}} segment The simple command.
 * @param {string} command The whole command.
 * @param {number} depth The nesting depth of bash -c and heredocs.
 * @returns {boolean} True when the command may merge.
 */
function segmentMayMerge(segment, command, depth) {
  const { words } = segment;
  // Leading assignments (X=1, Y=$(…)) and reserved words are not the command. Substitutions in assigned values are checked separately as codes.
  const isCommand = ({ value }) => !SHELL_KEYWORDS.has(value) && !/^[A-Za-z_][A-Za-z0-9_]*=/.test(value);
  let start = words.findIndex(isCommand);
  if ("function" === words[start]?.value) {
    // The body of function name { … } starts after the name and the {.
    start = words.findIndex((word, index) => index > start + 1 && isCommand(word));
  }
  if (-1 === start || LOOP_KEYWORDS.has(words[start].value)) {
    return false;
  }
  return commandMayMerge(words.slice(start), segment, command, depth);
}

/**
 * Tells whether a command, given as its words from the program on, may merge a pull request.
 *
 * @param {{value: string, dynamic: boolean}[]} words The program and its arguments.
 * @param {{heredocs: {lines: string[]}[]}} segment The simple command, for its heredocs.
 * @param {string} command The whole command.
 * @param {number} depth The nesting depth of bash -c and heredocs.
 * @returns {boolean} True when the command may merge.
 */
function commandMayMerge(words, segment, command, depth) {
  const heredocText = segment.heredocs.map(({ lines }) => lines.join("\n")).join("\n");
  const [program] = words;
  if (undefined === program) {
    return false;
  }
  if (program.dynamic) {
    // When a variable is the command, what runs is unknown.
    return RISKY_CODE.test(command);
  }
  const name = programName(program.value);
  const args = words.slice(1);
  if (WRAPPERS.has(name)) {
    const split = args.findIndex(({ value }) => /^(?:-[a-zA-Z]*S|--split-string)$/.test(value));
    if (-1 !== split && undefined !== args[split + 1]) {
      // env -S splits its value into words and runs them as a command.
      return args[split + 1].dynamic ? RISKY_CODE.test(command) : textMayMerge(args[split + 1].value, depth + 1);
    }
    // Flag values (env -C dir, timeout 5) are not told apart: every later word is checked as a possible command.
    return args.some((_, index) => commandMayMerge(args.slice(index), segment, command, depth));
  }
  if ("gh" === name) {
    return ghMayMerge(args, command);
  }
  if (/merge-pr\.mjs$/.test(name) || args.some(({ value }) => /merge-pr\.mjs/.test(value) && INTERPRETERS.has(name))) {
    // The tool is accepted only as a lone call with every value written out (TOOL_CALL).
    return true;
  }
  if (SHELLS.has(name) || "source" === name || "." === name) {
    const codeIndex = args.findIndex(({ value }) => /^-[a-zA-Z]*c[a-zA-Z]*$/.test(value));
    if (-1 !== codeIndex) {
      // The +x in bash -c +x 'code' is an option that may come before the code.
      const code = args.slice(codeIndex + 1).find(({ value }) => !/^[-+]/.test(value));
      return undefined === code || code.dynamic ? RISKY_CODE.test(command) : textMayMerge(code.value, depth + 1);
    }
    if ("" !== heredocText && textMayMerge(heredocText, depth + 1)) {
      return true;
    }
    const positionals = args.filter(({ value }) => !/^[-+]/.test(value));
    // A shell given no file reads its standard input as commands, and a shell given <( ) reads that output.
    return (0 === positionals.length || positionals.some(({ dynamic }) => dynamic)) && RISKY_CODE.test(command);
  }
  if ("git" === name) {
    // git can run a setting value (-c, config, rebase --exec) as a command.
    const settings = args.filter(
      (_, index) =>
        "-c" === args[index - 1]?.value ||
        /^--exec|^-x$/.test(args[index - 1]?.value ?? "") ||
        /^--exec=/.test(args[index].value),
    );
    const subcommand = args.find(
      ({ value }, index) => !value.startsWith("-") && !["-c", "-C"].includes(args[index - 1]?.value),
    );
    const configures = ["config", "rebase"].includes(subcommand?.value);
    return PR_MERGE_TEXT.test((configures ? args : settings).map(({ value }) => value).join(" "));
  }
  if (INTERPRETERS.has(name) || STRING_RUNNERS.has(name)) {
    return RISKY_CODE.test([program.value, ...args.map(({ value }) => value), heredocText].join(" "));
  }
  if (["curl", "wget", "http", "https", "xh"].includes(name)) {
    const text = args.map(({ value }) => value).join(" ");
    return /github/i.test(text) && MERGE_TEXT.test(text);
  }
  return false;
}

/**
 * Tells whether a shell text may merge a pull request.
 *
 * @param {string} command The shell text.
 * @param {number} [depth] The nesting depth.
 * @returns {boolean} True when the text may merge.
 */
function textMayMerge(command, depth = 0) {
  if (5 < depth) {
    return RISKY_CODE.test(command);
  }
  const { segments, codes, unreadable } = parse(command);
  // Arithmetic expansion ($((x))) runs an array subscript held in a variable (a[$(…)]) as a command.
  if ((unreadable || /\$\(\(/.test(command)) && RISKY_CODE.test(command)) {
    return true;
  }
  return (
    codes.some((code) => textMayMerge(code, depth + 1)) ||
    segments.some((segment) => segmentMayMerge(segment, command, depth))
  );
}

/**
 * Looks up the base branch of a pull request with the GitHub REST API.
 *
 * @param {{repo: string, number: string}} target The pull request.
 * @returns {string} The base branch name.
 */
export function lookupBaseWithGh({ repo, number }) {
  return execFileSync("gh", ["api", `repos/${repo}/pulls/${number}`, "--jq", ".base.ref"], {
    encoding: "utf8",
    timeout: LOOKUP_TIMEOUT_MS,
    stdio: ["ignore", "pipe", "ignore"],
  }).trim();
}

/**
 * Decides what to do with a Bash command.
 *
 * @param {string} command The raw Bash command.
 * @param {{bases?: string[], lookupBase?: typeof lookupBaseWithGh}} [options] The protected bases and the lookup.
 * @returns {{decision: "none"} | {decision: "allow" | "ask" | "deny", reason: string}} "none" leaves the decision to the permission rules.
 */
export function decide(command, options = {}) {
  const { bases = confirmBases(undefined), lookupBase = lookupBaseWithGh } = options;
  const tool = TOOL_CALL.exec(command);
  if (null !== tool) {
    const [, repo, number] = tool;
    let base;
    try {
      base = lookupBase({ repo, number });
    } catch {
      return { decision: "ask", reason: LOOKUP_REASON };
    }
    if ("" === base) {
      return { decision: "ask", reason: LOOKUP_REASON };
    }
    return bases.includes(base)
      ? { decision: "ask", reason: baseReason(base, bases) }
      : { decision: "allow", reason: `The base branch is ${base}.` };
  }
  return textMayMerge(command) ? { decision: "deny", reason: DENY_REASON } : { decision: "none" };
}

/**
 * Formats a decision for Claude Code.
 *
 * @param {"allow" | "ask" | "deny"} decision The decision.
 * @param {string} reason The reason. An ask reason is shown to the user, a deny reason to Claude.
 * @returns {string} The JSON output of the hook.
 */
export function decisionOutput(decision, reason) {
  return JSON.stringify({
    hookSpecificOutput: {
      hookEventName: "PreToolUse",
      permissionDecision: decision,
      permissionDecisionReason: reason,
    },
  });
}

/**
 * Reads the hook input from stdin, writes the decision and returns the exit code.
 *
 * @returns {Promise<number>} The exit code for Claude Code.
 */
async function main() {
  let raw = "";
  for await (const chunk of process.stdin) {
    raw += chunk;
  }
  let input;
  try {
    input = JSON.parse(raw);
  } catch {
    if (MERGE_TEXT.test(raw)) {
      process.stdout.write(decisionOutput("deny", ERROR_REASON));
    }
    return EXIT_OK;
  }
  const command = input?.tool_input?.command;
  if ("Bash" !== input?.tool_name || "string" !== typeof command) {
    return EXIT_OK;
  }
  try {
    const result = decide(command, { bases: confirmBases(process.env.CLAUDE_CONFIRM_MERGE_BASES) });
    if ("none" !== result.decision) {
      process.stdout.write(decisionOutput(result.decision, result.reason));
    }
  } catch {
    if (MERGE_TEXT.test(command)) {
      process.stdout.write(decisionOutput("deny", ERROR_REASON));
    }
  }
  return EXIT_OK;
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  process.exitCode = await main();
}
