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
Pass --no-timestamp (anywhere) to use output_path exactly as given.
The file is created empty before the first request and each word's block is appended right after its API call.
Parent folders are created when missing.

Output file format:
  Ladung (de -> ru)
  Translations:
  1. (noun; die) Ladung (погрузка, кладь, груз)
  2. (noun) Fracht
  Definitions:
  1. (noun) first definition
  2. (noun) second definition
Translations: "(part of speech; article) translation (back translations)". Definitions: "(part of speech) text".
A word without translations/definitions gets "(none)"; a failed lookup gets "Error: ...".
Requires: requests
"""
import json
import os
import sys
import time
from datetime import datetime
from pathlib import Path

import requests

URL = "https://translate.googleapis.com/translate_a/single"
DELAY_SECONDS = 1.0  # pause between words; grows after each rate-limit hit (see fetch_word)
MAX_DELAY_SECONDS = 5.0
RETRY_DELAYS_SECONDS = (5, 30, 60, 120, 300, 600, 900, 900)  # waits after consecutive 429/503 on one word
DEFAULT_OUTPUT_PATH = Path(__file__).resolve().parent / "definitions.txt"
DEFAULT_SOURCE = "de"
DEFAULT_TARGET = "ru"

_session = requests.Session()
_delay = float(os.environ.get("TRANSLATE_DELAY_SECONDS", DELAY_SECONDS))  # lets a driver carry the learned pause across runs


def fetch_word(word: str, source: str, target: str) -> tuple[list[str], list[str]]:
    """Returns (translations, definitions) as ready-to-print lines. Definitions are in the source language."""
    # dt=t main translation, dt=bd alternative translations (index 1), dt=md definitions (index 12)
    params = [("client", "gtx"), ("sl", source), ("tl", target), ("q", word)] + [("dt", d) for d in ("t", "bd", "md")]
    payload = None
    for wait in (*RETRY_DELAYS_SECONDS, None):
        r = _session.get(URL, params=params, timeout=20)
        if r.status_code == 200:
            payload = r.json()
            break
        if r.status_code in (429, 503):
            global _delay
            _delay = min(_delay * 1.5, MAX_DELAY_SECONDS)  # slow down for the rest of the run
            if wait is not None:
                print(f"{r.status_code} on {word!r}, waiting {wait}s (pause between words now {_delay:.1f}s)", file=sys.stderr, flush=True)
                time.sleep(wait)
            continue
        r.raise_for_status()
        raise RuntimeError(f"Google returned {r.status_code}")
    if payload is None:
        raise RuntimeError(f"Google kept returning 429/503 after {len(RETRY_DELAYS_SECONDS) + 1} attempts")

    def at(i):
        return payload[i] if len(payload) > i and payload[i] else []

    translations = []
    for group in at(1):  # group: [pos, [words], [[word, back_translations, _, _, article], ...], ...]
        pos = group[0]
        for entry in group[2] if len(group) > 2 and group[2] else [[w, None] for w in group[1]]:
            tags = "; ".join(x for x in (pos, entry[4] if len(entry) > 4 else None) if x)
            back = entry[1] if len(entry) > 1 and entry[1] else []
            translations.append((f"({tags}) " if tags else "") + entry[0] + (f" ({', '.join(back)})" if back else ""))
    if not translations:  # no dictionary entry (e.g. a phrase): use the plain machine translation
        main = "".join(seg[0] for seg in at(0) if seg and seg[0])
        translations = [main] if main else []
    definitions = [f"({group[0]}) " + entry[0] if group[0] else entry[0] for group in at(12) for entry in group[1]]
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
    args = [a for a in sys.argv[1:] if a != "--no-timestamp"]
    if len(args) not in (1, 2):
        print(__doc__, file=sys.stderr)
        return 2
    items = load_input(args[0])
    output_path = Path(args[1]) if len(args) == 2 else DEFAULT_OUTPUT_PATH
    if "--no-timestamp" not in sys.argv:
        output_path = timestamped(output_path)

    output_path.parent.mkdir(parents=True, exist_ok=True)
    output_path.write_text("", encoding="utf-8")  # create the empty file up front; blocks are appended as they finish
    for i, item in enumerate(items):
        word, source, target = parse_item(item)
        lines = [f"{word} ({source} -> {target})"]
        try:
            translations, definitions = fetch_word(word, source, target)
            lines.append("Translations:" + ("" if translations else " (none)"))
            lines += [f"{n}. {t}" for n, t in enumerate(translations, 1)]
            lines.append("Definitions:" + ("" if definitions else " (none)"))
            lines += [f"{n}. {d}" for n, d in enumerate(definitions, 1)]
        except Exception as ex:  # noqa: BLE001
            lines.append(f"Error: {ex}")
        with output_path.open("a", encoding="utf-8") as f:
            f.write(("\n" if i else "") + "\n".join(lines) + "\n")
        if i < len(items) - 1:
            time.sleep(_delay)

    print(f"Wrote {len(items)} word(s) to {output_path}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
