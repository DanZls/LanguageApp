"""Fetches translations and definitions for a JSON list of words from Google Translate's unofficial
gtx endpoint and writes them to a timestamped .txt file.

Usage:
  python Scripts/get_google_api_translations.py '[{"word": "Ladung", "language": "de", "target": "ru"}]' [output_path]
  python Scripts/get_google_api_translations.py @words.json [output_path]   # read the JSON from a file
  echo '[...]' | python Scripts/get_google_api_translations.py - [output_path]   # read the JSON from stdin

Input items: {"word", "language", "target"} objects or [word, language, target] lists.
"language" (source) defaults to "de", "target" (translation language) defaults to "ru".

output_path (optional, default: definitions.txt next to this script) is the output file path;
a timestamp is added to its name: out/words.txt -> out/words_20261129_213045.txt.
Parent folders are created when missing.

Output file format:
  Ladung (de -> ru)
  Translations: погрузка; кладь; груз
  Definitions:
  1. first definition
  2. second definition
A word without translations/definitions gets "(none)"; a failed lookup gets "Error: ...".
Requires: requests
"""
import json
import sys
import time
from datetime import datetime
from pathlib import Path

import requests

URL = "https://translate.googleapis.com/translate_a/single"
DELAY_SECONDS = 0.3
DEFAULT_OUTPUT_PATH = Path(__file__).resolve().parent / "definitions.txt"
DEFAULT_SOURCE = "de"
DEFAULT_TARGET = "ru"

_session = requests.Session()


def fetch_word(word: str, source: str, target: str, retries: int = 3) -> tuple[list[str], list[str]]:
    """Returns (translations, definitions). Definitions are in the source language."""
    # dt=t main translation, dt=bd alternative translations (index 1), dt=md definitions (index 12)
    params = [("client", "gtx"), ("sl", source), ("tl", target), ("q", word)] + [("dt", d) for d in ("t", "bd", "md")]
    payload = None
    for attempt in range(retries):
        r = _session.get(URL, params=params, timeout=20)
        if r.status_code == 200:
            payload = r.json()
            break
        if r.status_code in (429, 503):
            time.sleep(2 ** attempt)
            continue
        r.raise_for_status()
        raise RuntimeError(f"Google returned {r.status_code}")
    if payload is None:
        raise RuntimeError(f"Google kept returning 429/503 after {retries} attempts")

    def at(i):
        return payload[i] if len(payload) > i and payload[i] else []

    translations = [t for group in at(1) for t in group[1]]
    if not translations:  # no dictionary entry (e.g. a phrase): use the plain machine translation
        main = "".join(seg[0] for seg in at(0) if seg and seg[0])
        translations = [main] if main else []
    definitions = [entry[0] for group in at(12) for entry in group[1]]
    return translations, definitions


def load_input(arg: str):
    if arg == "-":
        return json.load(sys.stdin)
    if arg.startswith("@"):
        return json.loads(Path(arg[1:]).read_text(encoding="utf-8"))
    return json.loads(arg)


def parse_item(item) -> tuple[str, str, str]:
    if isinstance(item, dict):
        return item["word"], item.get("language", DEFAULT_SOURCE), item.get("target", DEFAULT_TARGET)
    return (
        item[0],
        item[1] if len(item) > 1 else DEFAULT_SOURCE,
        item[2] if len(item) > 2 else DEFAULT_TARGET,
    )


def timestamped(path: Path) -> Path:
    return path.with_name(f"{path.stem}_{datetime.now():%Y%m%d_%H%M%S}{path.suffix}")


def main() -> int:
    if len(sys.argv) not in (2, 3):
        print(__doc__, file=sys.stderr)
        return 2
    items = load_input(sys.argv[1])
    output_path = timestamped(Path(sys.argv[2]) if len(sys.argv) == 3 else DEFAULT_OUTPUT_PATH)

    blocks = []
    for i, item in enumerate(items):
        word, source, target = parse_item(item)
        lines = [f"{word} ({source} -> {target})"]
        try:
            translations, definitions = fetch_word(word, source, target)
            lines.append("Translations: " + ("; ".join(translations) or "(none)"))
            lines.append("Definitions:" + ("" if definitions else " (none)"))
            lines += [f"{n}. {d}" for n, d in enumerate(definitions, 1)]
        except Exception as ex:  # noqa: BLE001
            lines.append(f"Error: {ex}")
        blocks.append("\n".join(lines))
        if i < len(items) - 1:
            time.sleep(DELAY_SECONDS)

    output_path.parent.mkdir(parents=True, exist_ok=True)
    output_path.write_text("\n\n".join(blocks) + "\n", encoding="utf-8")
    print(f"Wrote {len(items)} word(s) to {output_path}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
