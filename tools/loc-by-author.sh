#!/usr/bin/env bash
# Lines of code per member (#82), by git author, for Form B (individual LOC bonus), the slides and the report.
# Counts our own C# under Assets/_Project/ at a commit (default HEAD) with `git blame -w`:
#   code lines = not blank and not comment-only (//, ///, /* ... */ lines, and lines starting with *).
#   total      = every line (blank and comments too).
# Git author names map to members below; add a line when someone commits under a new name.
# Usage: tools/loc-by-author.sh [commit]      (run from the repo root; Git Bash on Windows works)
set -euo pipefail
rev="${1:-HEAD}"

member() {
  case "$1" in
    "Henry Wu"|"Pu-Hsuan Wu") echo Henry ;;
    "Em Pongpat"|"empongpat") echo Pongpat ;;
    "bahadir-koksal"|"Bahadir Emre Koksal") echo Bahadir ;;
    *) echo "Other($1)" ;;
  esac
}

area() {
  case "$1" in
    Assets/_Project/Scripts/Core/*) echo Core ;;
    Assets/_Project/Scripts/Game/*) echo Game ;;
    Assets/_Project/Editor/*) echo Editor ;;
    Assets/_Project/MiniExercises/*) echo MiniEx ;;
    Assets/_Project/Tests/*) echo Tests ;;
    *) echo Other ;;
  esac
}

tmp="$(mktemp)"
trap 'rm -f "$tmp"' EXIT
git ls-tree -r --name-only "$rev" -- Assets/_Project | grep '\.cs$' | while IFS= read -r file; do
  a="$(area "$file")"
  # porcelain: an "author <name>" header per commit, then each line as "\t<content>".
  git blame -w --line-porcelain "$rev" -- "$file" | awk -v area="$a" '
    /^author / { author = substr($0, 8); next }
    /^\t/ {
      line = substr($0, 2); gsub(/^[ \t]+|[ \t\r]+$/, "", line)
      code = !(line == "" || line ~ /^\/\// || line ~ /^\/\*/ || line ~ /^\*/)
      print author "\t" area "\t" code
    }'
done > "$tmp"

echo "LOC per member at $(git rev-parse --short "$rev") ($(git log -1 --format=%cs "$rev")): code lines (total lines)"
printf '| %-8s | %-14s | %-14s | %-14s | %-14s | %-14s | %-16s |\n' Member Game Core Editor MiniEx Tests "All"
printf '|%s|\n' "----------|----------------|----------------|----------------|----------------|----------------|------------------"
while IFS=$'\t' read -r author a code; do printf '%s\t%s\t%s\n' "$(member "$author")" "$a" "$code"; done < "$tmp" |
  awk -F'\t' '
    { c[$1, $2] += $3; t[$1, $2]++; ca[$1] += $3; ta[$1]++; m[$1] = 1 }
    END {
      split("Game Core Editor MiniEx Tests", areas, " ")
      for (who in m) {
        printf "| %-8s |", who
        for (i = 1; i <= 5; i++) printf " %6d (%5d) |", c[who, areas[i]], t[who, areas[i]]
        printf " %7d (%6d) |\n", ca[who], ta[who]
      }
    }' | sort
