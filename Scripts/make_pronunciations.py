"""Generates pronunciation mp3 files for the German terms of file 5 using get_azure_audio.AzureSpeech.

Usage: python make_pronunciations.py [first_index] [last_index]   (default 1 10)
Key is read from LanguageApp.Api appsettings.json (AzureSpeech.ApiKey) and never printed.
File names: <index>_German_<term>.mp3 ('|' is not allowed in Windows file names). Existing files are skipped.
"""
import csv, json, re, sys, time
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(Path(__file__).resolve().parent))
from get_azure_audio import AzureSpeech, RateLimitError

cfg = json.loads((ROOT / "LanguageApp.Api/src/LanguageApp.Api/appsettings.json").read_text(encoding="utf-8-sig"))["AzureSpeech"]
speech = AzureSpeech(cfg["ApiKey"], cfg["Region"])
out = ROOT / "Resources.v3/6.Pronunciations"
out.mkdir(exist_ok=True)
lo, hi = (int(a) for a in sys.argv[1:3]) if len(sys.argv) > 2 else (1, 10)

with open(ROOT / "Resources.v3/5.german_freq_dict.GermanRussian.csv", encoding="utf-8", newline="") as f:
    for row in csv.DictReader(f):
        i = int(row["Index"])
        if not lo <= i <= hi:
            continue
        term = row["Word"]
        path = out / f"{i}_German_{re.sub(r'[<>:\"/\\\\|?*]', '', term)}.mp3"
        if path.exists():
            continue
        for attempt in range(5):
            try:
                path.write_bytes(speech.synthesize(term, voice="de-DE-ConradNeural"))
                break
            except RateLimitError:
                time.sleep(2 ** attempt)
        else:
            sys.exit(f"gave up at {i} {term}")
        print(path.name, path.stat().st_size)
        time.sleep(0.2)
