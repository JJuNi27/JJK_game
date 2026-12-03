"""Read-only structural checks for the JJK_game knowledge system."""

import argparse
import re
import unicodedata
from pathlib import Path
from urllib.parse import unquote, urlsplit


ROOT = Path(__file__).resolve().parents[2]
SKILLS = (
    "jjk-session-resume",
    "jjk-session-handoff",
    "jjk-wiki-ingest",
    "jjk-wiki-lint",
    "jjk-vfx-craft",
)
REQUIRED = (
    "index.md",
    "schema.md",
    "log.md",
    "project-overview.md",
    "combat-overview.md",
    "vfx/black-flash.md",
    "vfx/black-flash-history.md",
    "vfx/visual-direction.md",
    "vfx/craft-workflow.md",
    "decisions/index.md",
    "workflows/collaboration.md",
    "workflows/session-continuity.md",
    "research/external-vfx-technology.md",
    "evaluation/questions.md",
    "evaluation/answer-key.md",
)
ENTRY_FILES = (
    "AGENTS.md",
    "CLAUDE.md",
    "docs/NEW_CHAT_BOOTSTRAP.md",
    "docs/CURRENT_HANDOFF.md",
    "docs/active/CURRENT_TASK.md",
    "docs/handoffs/JJK_KNOWLEDGE_SYSTEM_V2_CHECKPOINT.md",
    "docs/handoffs/JJK_SESSION_HANDOFF_TEMPLATE.md",
)
LINK = re.compile(r"\[[^\]\n]*\]\((<[^>\n]+>|[^()\s]+)(?:[ \t]+\"[^\"]*\")?\)")
FENCED_CODE = re.compile(r"(?ms)^ {0,3}([~]{3,}|[\x60]{3,})[^\n]*\n.*?^ {0,3}\1[ \t]*$")
HEADING = re.compile(r"(?m)^ {0,3}#{1,6}[ \t]+([^\n]+)$")
HARDCODED_REF = re.compile(
    r"(?<![\w/-])(?:feat|fix|release|hotfix|refs/heads)/[\w./-]+|(?<!\w)[0-9a-fA-F]{7,40}(?!\w)"
)


def decode(raw):
    return raw.decode("utf-8-sig")


def headings(markdown):
    anchors = set()
    for title in HEADING.findall(FENCED_CODE.sub("", markdown)):
        title = LINK.sub(lambda match: match[0].split("]", 1)[0][1:], title)
        title = re.sub(r"\s+#+\s*$", "", title)
        slug = "".join(
            char for char in title.strip().lower().replace(" ", "-")
            if char in "_-" or unicodedata.category(char)[0] in "LMN"
        )
        anchor = slug
        suffix = 1
        while anchor in anchors:
            anchor = f"{slug}-{suffix}"
            suffix += 1
        anchors.add(anchor)
    return anchors


def link_problem(root, document, markdown, destination):
    url = urlsplit(destination.strip("<>"))
    if url.scheme or url.netloc:
        return None
    path = unquote(url.path)
    target = (document.parent / path).resolve() if path else document
    if not target.is_relative_to(root):
        return "relative link leaves the repository"
    if not target.exists():
        return "relative link target is missing"
    if url.fragment and target.is_file() and target.suffix.lower() == ".md":
        linked_markdown = markdown if target == document else decode(target.read_bytes())
        if unquote(url.fragment) not in headings(linked_markdown):
            return "Markdown heading is missing"
    return None


def skill_problem(markdown, expected_name):
    first, opening, remainder = markdown.partition("\n")
    header, closing, body = remainder.partition("\n---\n")
    if first != "---" or not opening or not closing or not body.strip():
        return "expected YAML front matter followed by instructions"
    fields = {}
    for field in header.splitlines():
        match = re.fullmatch(r"(name|description): ([^:#\n][^\n]*)", field)
        if not match or match[1] in fields or re.search(r":\s|\s#", match[2]):
            return "expected one plain YAML name and description"
        fields[match[1]] = match[2].strip()
    if fields.get("name") != expected_name or not fields.get("description"):
        return "name must match the skill folder and description must be nonempty"
    return None


def inspect(root):
    wiki = root / "docs/wiki"
    skills = {
        root / host / "skills" / name / "SKILL.md": name
        for host in (".agents", ".claude")
        for name in SKILLS
    }
    paths = {wiki / rel for rel in REQUIRED}
    paths.update(wiki.rglob("*.md"))
    paths.update(root / rel for rel in ENTRY_FILES)
    paths.update(skills)
    problems = []
    craft_entries = []
    link_count = 0
    for path in sorted(paths):
        label = path.relative_to(root).as_posix()
        try:
            markdown = decode(path.read_bytes())
        except (OSError, UnicodeError) as error:
            problems.append(f"{label}: {error}")
            continue
        # Normalize CRLF without altering the source.
        markdown = markdown.replace("\r\n", "\n")
        if path in skills:
            problem = skill_problem(markdown, skills[path])
            if problem:
                problems.append(f"{label}: {problem}")
            if skills[path] == "jjk-vfx-craft":
                craft_entries.append(markdown)
        if label == "docs/NEW_CHAT_BOOTSTRAP.md" and HARDCODED_REF.search(markdown):
            problems.append(f"{label}: active bootstrap must resolve the current branch and SHA")
        for match in LINK.finditer(FENCED_CODE.sub("", markdown)):
            try:
                problem = link_problem(root, path, markdown, match[1])
            except (OSError, UnicodeError, ValueError) as error:
                problem = str(error)
            if problem:
                problems.append(f"{label}: {match[1]}: {problem}")
            link_count += 1
    if len(craft_entries) == 2 and craft_entries[0] != craft_entries[1]:
        problems.append("jjk-vfx-craft: Codex and Claude entry instructions differ")
    return problems, len(paths), link_count


def self_test():
    doc = ROOT / "docs/wiki/index.md"
    sample = "# 한글 읽기\n"
    good_skill = "---\nname: jjk-test\ndescription: 한글 점검\n---\n# Work\n"
    try:
        decode(b"\xff")
    except UnicodeDecodeError:
        invalid_utf8_rejected = True
    else:
        invalid_utf8_rejected = False
    cases = {
        "UTF-8 Korean round-trip": decode(sample.encode("utf-8")) == sample,
        "invalid UTF-8": invalid_utf8_rejected,
        "relative link": link_problem(ROOT, doc, sample, "../../AGENTS.md") is None,
        "broken path": link_problem(ROOT, doc, sample, "__missing_test__.md") is not None,
        "Korean heading": link_problem(ROOT, doc, sample, "#한글-읽기") is None,
        "broken heading": link_problem(ROOT, doc, sample, "#missing") is not None,
        "skill metadata": skill_problem(good_skill, "jjk-test") is None,
        "duplicate skill name": skill_problem(good_skill.replace("description:", "name:"), "jjk-test") is not None,
        "stale branch": HARDCODED_REF.search("현재 작업은 feat/gojo-blue-screen-distortion") is not None,
        "dynamic branch": HARDCODED_REF.search("브랜치와 SHA를 조회한다") is None,
    }
    for label, passed in cases.items():
        print(f"{'PASS' if passed else 'FAIL'} {label}")
    return all(cases.values())


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--self-test", action="store_true", help="run in-memory structural fixtures")
    args = parser.parse_args()
    if args.self_test:
        return 0 if self_test() else 1
    problems, file_count, link_count = inspect(ROOT)
    for problem in problems:
        print(f"FAIL {problem}")
    print(f"{'FAIL' if problems else 'PASS'} {file_count} Markdown files, {link_count} links, {len(problems)} errors")
    return 1 if problems else 0


if __name__ == "__main__":
    raise SystemExit(main())
