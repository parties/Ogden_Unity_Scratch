#!/usr/bin/env python3
"""Count what each Coin Door version makes a student type, and the graph sizes.

Run from anywhere:  python3 Docs/CoinDoor/count_demo.py

Prints six lines:
  <guide file>: <n> characters typed   (one per guide, 1 to 4)
  <graph asset name>: <n> nodes        (CoinCollectorGraph, CoinRules)

Characters typed are the non-whitespace characters inside every
Type: `...` marker in a guide. For 1_CSharp.md it adds CoinCollector.cs,
minus the lines Unity's new-script template already holds or a student would
skip: blank lines, lines that are only { or }, using lines, the public class
line, [Tooltip(...)] lines, comments, and trailing // comments. Autocomplete is
ignored, so every number is an upper bound.

Nodes are the entries of the graph's serialized "elements" array whose $type
does not contain "Connection".
"""

import json
import pathlib
import re

DOCS = pathlib.Path(__file__).resolve().parent
ROOT = DOCS.parent.parent
GUIDES = ["1_CSharp.md", "2_ScriptGraph.md", "3_Hybrid.md", "4_UnityEvents.md"]
SCRIPT = ROOT / "Assets/Scripts/CoinDoor/CoinCollector.cs"
GRAPHS = ROOT / "Assets/Scenes/Demos/CoinDoor/Graphs"
GRAPH_NAMES = ["CoinCollectorGraph", "CoinRules"]

TYPED = re.compile(r"Type: `([^`]*)`")


def non_space(text):
    return sum(1 for c in text if not c.isspace())


def strip_trailing_comment(line):
    """Drop a // comment that is not inside a string."""
    in_string = False
    i = 0
    while i < len(line):
        c = line[i]
        if c == "\\" and in_string:
            i += 2
            continue
        if c == '"':
            in_string = not in_string
        elif not in_string and line.startswith("//", i):
            return line[:i]
        i += 1
    return line


def script_chars(path):
    text = re.sub(r"/\*.*?\*/", "", path.read_text(), flags=re.S)
    total = 0
    for line in text.splitlines():
        s = line.strip()
        if s in ("", "{", "}"):
            continue
        if s.startswith(("using ", "public class ", "[Tooltip(", "//")):
            continue
        total += non_space(strip_trailing_comment(s))
    return total


def guide_chars(name):
    text = (DOCS / name).read_text()
    total = sum(non_space(m) for m in TYPED.findall(text))
    if name == "1_CSharp.md":
        total += script_chars(SCRIPT)
    return total


def graph_nodes(name):
    text = (GRAPHS / (name + ".asset")).read_text()
    # The graph is JSON inside a single-quoted YAML string that Unity folds
    # over several lines: unfold it and undo the doubled quotes.
    m = re.search(r"_json: '(.*?)'\n\s+_objectReferences", text, flags=re.S)
    if not m:
        raise SystemExit("no graph JSON in " + name)
    raw = re.sub(r"\n\s*", " ", m.group(1)).replace("''", "'")
    elements = json.loads(raw)["graph"]["elements"]
    return sum(1 for e in elements if "Connection" not in e["$type"])


def main():
    for name in GUIDES:
        print(f"{name}: {guide_chars(name)} characters typed")
    for name in GRAPH_NAMES:
        print(f"{name}: {graph_nodes(name)} nodes")


if __name__ == "__main__":
    main()
