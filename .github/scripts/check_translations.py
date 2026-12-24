"""Checks Translations/*.json against AGENTS.md section 5.1. Exits with 1 on a problem.

- Only the 20 file names the game loads (LocalizationManager, game 0.8.8).
  English is the text in the code, so there is no en.json or en_GB.json.
- Each file is a JSON array of ["id", "text"] pairs without duplicate IDs.
- Every file has the same IDs.
- Every translation keeps the placeholders ({0}, {1}...) of the others.
- Every Loc.Str / Loc.StrN text in Source/ ("Fusion_Horizon.<name>")
  is translated with the placeholders of its English text, and Loc.StrN has N
  placeholders; no file keeps such an ID that the code no longer uses.

- No text is empty.
- Every prototype in Source/ModIDs.*.cs has its <id>__name and <id>__desc, except
  the products registered by Community Products, which ships their texts; a
  recipe only its <id>__desc, and only if its RecipeSpec has a description.

Limits: the check cannot see that an English text changed; Loc.Str IDs must be written as a plain string
literal followed by the English text as a plain literal.

Run from the repository root: python3 .github/scripts/check_translations.py
"""

import json
import pathlib
import re
import sys

GAME_LANGUAGES = {
    "ca", "cs", "de", "es", "et", "fr", "hu", "it", "ja", "ko", "nb_NO", "nl",
    "pl", "pt_BR", "ru", "sv", "tr", "uk", "zh_Hans", "zh_Hant",
}
MOD_DIR = "src/FusionHorizonDLL"
MOD_PREFIX = "Fusion_Horizon."
SHARED_PREFIX = "CommunityProducts."  # registered and translated by that mod
PLACEHOLDER = re.compile(r"\{\d+\}")


def load(path: pathlib.Path, errors: list) -> dict:
    try:
        # The game reads the files with File.ReadAllText, which accepts a BOM.
        data = json.loads(path.read_text(encoding="utf-8-sig"))
    except (ValueError, UnicodeDecodeError) as e:
        errors.append(f"{path}: not valid UTF-8 JSON ({e}).")
        return None
    entries = {}
    for i, entry in enumerate(data if isinstance(data, list) else []):
        if not (isinstance(entry, list) and len(entry) == 2 and all(isinstance(x, str) for x in entry)):
            errors.append(f"{path}: entry {i} is not an [\"id\", \"text\"] pair.")
            continue
        if entry[0] in entries:
            errors.append(f"{path}: duplicate ID {entry[0]}.")
        entries[entry[0]] = entry[1]
    if not isinstance(data, list):
        errors.append(f"{path}: must be a JSON array.")
    return entries


LOC_STR = re.compile(r'Loc\.Str(\d?)\(\s*"(' + re.escape(MOD_PREFIX) + r'[^"]+)"\s*,\s*"((?:[^"\\]|\\.)*)"')


def code_strings(root: pathlib.Path, errors: list) -> dict:
    """ID -> English text of every Loc.Str / Loc.StrN call in Source/, ignoring // comments."""
    strings = {}
    for source in sorted(root.glob("Source/**/*.cs")):
        code = "\n".join(re.sub(r"//.*", "", line) for line in source.read_text(encoding="utf-8-sig").splitlines())
        for arity, string_id, english in LOC_STR.findall(code):
            placeholders = set(PLACEHOLDER.findall(english))
            expected = {f"{{{i}}}" for i in range(int(arity or 0))}
            if placeholders != expected:
                errors.append(f"{source.relative_to(root)}: {string_id} is Loc.Str{arity} but its English text has {sorted(placeholders)}.")
            strings[string_id] = english
    return strings


PROTO_ID = re.compile(r'(\w+)\s*=\s*new\("([^"]+)"\)')
RECIPE_WITH_TEXT = re.compile(r"new RecipeSpec\(ModIDs\.Recipes\.(\w+),")


def prototype_strings(root: pathlib.Path) -> set:
    """String IDs the game builds for this mod's own prototypes."""
    recipes_with_text = set(RECIPE_WITH_TEXT.findall((root / "Source/Data/RecipesData.cs").read_text(encoding="utf-8-sig")))
    strings = set()
    for kind in ("Machines", "Products", "Research", "Recipes"):
        for name, proto_id in PROTO_ID.findall((root / f"Source/ModIDs.{kind}.cs").read_text(encoding="utf-8-sig")):
            if proto_id.startswith(SHARED_PREFIX):
                continue
            if kind != "Recipes":
                strings |= {f"{proto_id}__name", f"{proto_id}__desc"}
            elif name in recipes_with_text:
                strings.add(f"{proto_id}__desc")
    return strings


def main() -> int:
    root = pathlib.Path.cwd() / MOD_DIR
    errors = []
    files = {p.stem: p for p in sorted((root / "Translations").glob("*.json"))}

    for lang in sorted(set(files) - GAME_LANGUAGES):
        errors.append(f"Translations/{lang}.json: the game never loads this file name.")
    for lang in sorted(GAME_LANGUAGES - set(files)):
        errors.append(f"Translations/{lang}.json: missing.")

    loaded = {lang: load(path, errors) for lang, path in files.items() if lang in GAME_LANGUAGES}
    tables = {lang: t for lang, t in loaded.items() if t is not None}
    all_ids = set().union(*tables.values()) if tables else set()
    all_ids |= prototype_strings(root)

    for lang, table in sorted(tables.items()):
        for missing in sorted(all_ids - set(table)):
            errors.append(f"Translations/{lang}.json: missing {missing}.")
        for empty in sorted(i for i, text in table.items() if not text.strip()):
            errors.append(f"Translations/{lang}.json: {empty} is empty.")

    for string_id in sorted(all_ids):
        found = {lang: sorted(PLACEHOLDER.findall(t[string_id])) for lang, t in tables.items() if string_id in t}
        if len({tuple(v) for v in found.values()}) > 1:
            errors.append(f"{string_id}: placeholders differ between languages: {found}.")

    english = code_strings(root, errors)
    for string_id, text in sorted(english.items()):
        expected = sorted(PLACEHOLDER.findall(text))
        for lang, table in sorted(tables.items()):
            if string_id in table and sorted(PLACEHOLDER.findall(table[string_id])) != expected:
                errors.append(f"Translations/{lang}.json: {string_id} must keep the placeholders {expected} of the English text.")
    used = set(english)
    for string_id in sorted(used - all_ids):
        errors.append(f"{string_id}: used in Source/ but not translated.")
    for string_id in sorted(i for i in all_ids if i.startswith(MOD_PREFIX) and i not in used):
        errors.append(f"{string_id}: translated but no longer used in Source/.")

    for error in errors:
        print(f"::error::{error}")
    print(f"{len(tables)} languages, {len(all_ids)} IDs: " + ("OK." if not errors else f"{len(errors)} problem(s)."))
    return 1 if errors else 0


if __name__ == "__main__":
    sys.exit(main())
