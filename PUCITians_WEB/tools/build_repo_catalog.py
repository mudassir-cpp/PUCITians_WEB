"""Build a clickable catalog of the senior repo, excluding books and build files."""
from __future__ import annotations

import json
import re
import urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "Data" / "RepoCatalog.json"
TREE = "https://api.github.com/repos/FassihShah/Study-Material-Collection/git/trees/main?recursive=1"
REPO = "https://github.com/FassihShah/Study-Material-Collection"

SKIP_EXT = {
    "dll", "pdb", "exe", "cache", "ds_store", "editorconfig",
    "buildwithskipanalyzers", "props", "targets", "up2date",
}
DOC_EXT = {"pdf", "pptx", "ppt", "docx", "doc"}
BOOK_NAME = re.compile(
    r"(z-lib|textbook|\bbooks?\b|edition|pmbok|calculus-10th|ebook|kupdf|"
    r"introduction_to_algorithms|starting out with c\+\+|design-of-everyday-things|"
    r"world of psychology|college writing skills)",
    re.I,
)
BOOK_DIR = re.compile(r"(^|/)(books?|book slides)(/|$)", re.I)

TITLES = {
    "Analysis of Algorithms": "Design and Analysis of Algorithm",
    "Application of ICT": "Introduction to ICT",
    "Applications of ICT": "Introduction to ICT",
    "Applications of ICT Lab": "Introduction to ICT",
    "Applications of Information and Communication Technologies": "Introduction to ICT",
    "Applications of Information and Communication Technologies Lab": "Introduction to ICT",
    "Applications of Machine Learning": "Machine Learning",
    "Applied Physics": "Applied Physics",
    "Applied Physics Lab": "Applied Physics",
    "Business Process Engineering": "Business Process Engineering",
    "Calculus and Analytical Geometry": "Calculus",
    "Computer Vision": "Computer Vision",
    "Data Science": "Data Science",
    "Database Administration and Management": "Database Management Systems",
    "Database Systems": "Database Management Systems",
    "Database Systems Lab": "Database Management Systems",
    "Discrete Structure": "Discrete Structures",
    "Human Computer Interaction": "Human Computer Interaction",
    "Introduction to Economics": "Economics",
    "Islamic Studies": "Islamic Studies",
    "Linear Algebra": "Linear Algebra",
    "Machine Learning": "Machine Learning",
    "Mobile Application Development": "Mobile App Development",
    "Object Oriented Programming": "OOP",
    "Object Oriented Programming Lab": "OOP",
    "Pakistan Studies": "Pakistan Studies",
    "Professional Practices": "Professional Practices",
    "Programming Fundamentals": "Programming Fundamentals",
    "Programming Fundamentals Lab": "Programming Fundamentals",
    "Quran Translation I": "Quran Translation",
    "Quran Translation III": "Quran Translation",
    "Quran Translation V": "Quran Translation",
    "Quran Translation VII": "Quran Translation",
    "Fehm-e-Quran I": "Quran Translation",
    "Fehm-e-Quran III": "Quran Translation",
    "Software Design and Architecture": "Software Design and Architecture",
    "Software Engineering": "Software Engineering",
    "Software Requirement Engineering": "Software Requirement Engineering",
    "Technical and Business Writing": "Technical and Business Writing",
    "Web Technologies": "Web Engineering",
}


def skip(path: str, kind: str) -> bool:
    if BOOK_DIR.search(path):
        return True
    name = path.split("/")[-1]
    if name.startswith("."):
        return True
    if kind == "blob":
        ext = name.rsplit(".", 1)[-1].lower() if "." in name else ""
        if ext in SKIP_EXT:
            return True
        if ext in DOC_EXT and BOOK_NAME.search(path):
            return True
    return False


def main() -> None:
    with urllib.request.urlopen(TREE) as response:
        payload = json.load(response)
    if payload.get("truncated"):
        raise SystemExit("GitHub tree was truncated")

    kept = []
    skipped_books = 0
    for item in payload["tree"]:
        kind = "folder" if item["type"] == "tree" else "file"
        if item["type"] not in {"tree", "blob"}:
            continue
        if skip(item["path"], item["type"]):
            if BOOK_DIR.search(item["path"]) or (item["type"] == "blob" and BOOK_NAME.search(item["path"])):
                skipped_books += 1
            continue
        parent = item["path"].rsplit("/", 1)[0] if "/" in item["path"] else ""
        entry = {"path": item["path"], "name": item["path"].split("/")[-1], "kind": kind, "parent": parent}
        if kind == "file":
            entry["url"] = f"{REPO}/blob/main/{urllib.request.quote(item['path'])}"
        kept.append(entry)

    # Drop folders that have no remaining file underneath.
    files = [e["path"] for e in kept if e["kind"] == "file"]
    kept = [
        e for e in kept
        if e["kind"] == "file" or any(path == e["path"] or path.startswith(e["path"] + "/") for path in files)
    ]

    catalog = {"repo": REPO, "titles": TITLES, "entries": kept}
    OUT.write_text(json.dumps(catalog, indent=2), encoding="utf-8")
    folders = sum(1 for e in kept if e["kind"] == "folder")
    files_n = sum(1 for e in kept if e["kind"] == "file")
    print(f"folders {folders} files {files_n} skipped_bookish {skipped_books}")


if __name__ == "__main__":
    main()
