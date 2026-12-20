"""Translates 3.Dictionary.Filtered.csv (de -> ru) into batch files of 500 words.

Per batch the file is created first, then each word's result is appended and flushed right after
its API call, so progress survives interruption. Re-running resumes where it stopped.
Stops immediately on any API/network error (e.g. 409, 429, 503).

File format (per word):
    ## word
    T: translation line        (one per translation)
    D: definition line         (one per definition)
    <blank line>
"""
import sys
import time
from pathlib import Path

import requests

sys.path.insert(0, str(Path(__file__).parent))
from get_google_api_translation import GoogleTranslator

ROOT = Path(__file__).parent.parent / "Resources.GermanFrequencyList"
SOURCE = ROOT / "3.Dictionary.Filtered.csv"
OUT_DIR = ROOT / "4.Files.GermanRussianGoogleTranslations"
BATCH_SIZE = 500
DELAY = 1.5


def done_words(path: Path) -> set[str]:
    if not path.exists():
        return set()
    return {l[3:].rstrip("\n") for l in path.read_text(encoding="utf-8").splitlines(True) if l.startswith("## ")}


def main(limit: int | None = None) -> int:
    words = [l.split(",")[0] for l in SOURCE.read_text(encoding="utf-8").splitlines() if l.strip()]
    OUT_DIR.mkdir(exist_ok=True)
    translator = GoogleTranslator(requests.Session())
    calls = 0
    for start in range(0, len(words), BATCH_SIZE):
        batch = words[start:start + BATCH_SIZE]
        path = OUT_DIR / f"{start + 1:05d}-{start + len(batch):05d}.txt"
        path.touch(exist_ok=True)  # create the file first
        done = done_words(path)
        todo = [w for w in batch if w not in done]
        if todo:
            print(f"{path.name}: {len(done)}/{len(batch)} done, {len(todo)} to go", flush=True)
        with path.open("a", encoding="utf-8", newline="\n") as f:
            for w in todo:
                if limit is not None and calls >= limit:
                    return 0
                try:
                    r = translator.lookup(w, "de", "ru")
                except Exception as ex:  # any API/network error stops the process
                    print(f"STOPPED at '{w}' ({path.name}): {type(ex).__name__}: {ex}", flush=True)
                    return 1
                f.write(f"## {w}\n" + "".join(f"T: {t}\n" for t in r.translations)
                        + "".join(f"D: {d}\n" for d in r.definitions) + "\n")
                f.flush()
                calls += 1
                time.sleep(DELAY)
    print("All batches complete.", flush=True)
    return 0


if __name__ == "__main__":
    sys.exit(main(int(sys.argv[1]) if len(sys.argv) > 1 else None))
