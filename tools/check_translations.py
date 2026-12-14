"""Compare every README.<lang>.md with the Korean README.md: the translation may change words, never structure.

Counted (language line and <!-- translator-note --> block excluded):
  inline code spans, link / image targets, heading levels, table rows and their cell counts,
  list items with their indent, and numbers in the remaining text.
  python tools/check_translations.py      exit 1 when any file differs
"""
import collections
import glob
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))


def body(text):
    lines = []
    skip = False
    for line in text.splitlines():
        if line.startswith("<!-- translator-note -->"):
            skip = True
            continue
        if line.startswith("<!-- /translator-note -->"):
            skip = False
            continue
        if skip or line.startswith("**🌐"):
            continue
        lines.append(line)
    return lines


def profile(text):
    lines = body(text)
    joined = "\n".join(lines)
    code = re.findall(r"`[^`]+`", joined)
    # The setup picture is shown in each README's own language: docs/setup-<lang>.png counts as one target.
    # The setup picture and the free edition of the author's book are linked in each README's own language.
    targets = [re.sub(r"^https://github\.com/eremes81/game-design-ai-practice(-[a-z-]+)?$", "game-design-ai-practice<lang>",
                      re.sub(r"^docs/setup-[A-Za-z-]+\.png$", "docs/setup-<lang>.png", x)) for x in re.findall(r"\]\(([^)]+)\)", joined)]
    plain = re.sub(r"`[^`]+`", " ", joined)
    plain = re.sub(r"\]\([^)]+\)", "]", plain)
    numbers = re.findall(r"\d+(?:\.\d+)*", plain)
    return {
        "inline code": collections.Counter(code),
        "link targets": collections.Counter(targets),
        "headings": [len(l) - len(l.lstrip("#")) for l in lines if l.startswith("#")],
        "table rows": [l.count("|") for l in lines if l.startswith("|")],
        "list items": [len(l) - len(l.lstrip(" ")) for l in lines if l.lstrip(" ").startswith("- ")],
        "numbers": collections.Counter(numbers),
    }


def main():
    base = profile(open(os.path.join(ROOT, "README.md"), encoding="utf-8").read())
    bad = 0
    files = sorted(glob.glob(os.path.join(ROOT, "README.*.md")))
    for path in files:
        text = open(path, encoding="utf-8").read()
        p = profile(text)
        problems = []
        for key, value in base.items():
            if p[key] != value:
                if isinstance(value, collections.Counter):
                    missing = dict(value - p[key]); extra = dict(p[key] - value)
                    problems.append("%s missing=%s extra=%s" % (key, missing, extra))
                else:
                    problems.append("%s %s != %s" % (key, p[key], value))
        if "<!-- translator-note -->" not in text or "<!-- /translator-note -->" not in text:
            problems.append("translator-note block missing")
        name = os.path.basename(path)
        if problems:
            bad += 1
            print("FAIL", name)
            for x in problems:
                print("   ", x)
        else:
            print("OK  ", name)
    print("%d files, %d with differences" % (len(files), bad))
    return 1 if bad else 0


if __name__ == "__main__":
    sys.exit(main())
