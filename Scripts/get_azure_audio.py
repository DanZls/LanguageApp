"""Generates pronunciation audio for a JSON list of words with Azure Text-to-Speech (same service,
voices and mp3 format as LanguageApp.Api/Services/AzureTextToSpeechService.cs).

Usage:
  python Scripts/get_azure_audio.py '[{"word": "Haus", "language": "de"}, ["Wort", "de"]]' [output_dir]
  python Scripts/get_azure_audio.py @words.json [output_dir]        # read the JSON from a file
  echo '[...]' | python Scripts/get_azure_audio.py - [output_dir]   # read the JSON from stdin

Input items: {"word", "language", "voice"} objects or [word, language, voice] lists.
"language" is a short tag (de, ru, en, bg, fr, es; default "de"); "voice" optionally overrides the default
Azure voice (e.g. "de-DE-KatjaNeural").

Output (in output_dir, default: "audio" next to this script):
  * one mp3 per word, named [language in English][word].mp3, e.g. [german][Haus].mp3
  * audio_<timestamp>.csv: columns "word", "language" (English name) and "content_base64" (the mp3 bytes,
    base64), one row per mp3, e.g. "привет","russian","//OkxAAA..." Every cell is wrapped in "" (embedded quotes
    doubled), per RFC 4180.
    Saved as UTF-8 with BOM so Excel reads non-ASCII words correctly.

Credentials: env AZURE_SPEECH_KEY and AZURE_SPEECH_REGION, otherwise "AzureSpeech" section of
LanguageApp.Api/appsettings.json.
Requires: requests
"""
import base64
import csv
import json
import os
import re
import sys
import time
from datetime import datetime
from pathlib import Path

import requests

DELAY_SECONDS = 0.3
SCRIPT_DIR = Path(__file__).resolve().parent
DEFAULT_OUTPUT_DIR = SCRIPT_DIR / "audio"
APPSETTINGS_PATH = SCRIPT_DIR.parent / "LanguageApp.Api" / "appsettings.json"
OUTPUT_FORMAT = "audio-24khz-96kbitrate-mono-mp3"  # same as Audio24Khz96KBitRateMonoMp3 in the API
DEFAULT_LANGUAGE = "de"

# short tag -> (language name in English, Azure locale, default voice)
LANGUAGES = {
    "de": ("german", "de-DE", "de-DE-ConradNeural"),
    "ru": ("russian", "ru-RU", "ru-RU-DmitryNeural"),
    "en": ("english", "en-US", "en-US-GuyNeural"),
    "bg": ("bulgarian", "bg-BG", "bg-BG-BorislavNeural"),
    "fr": ("french", "fr-FR", "fr-FR-HenriNeural"),
    "es": ("spanish", "es-ES", "es-ES-AlvaroNeural"),
}

_session = requests.Session()


def get_credentials() -> tuple[str, str]:
    key, region = os.environ.get("AZURE_SPEECH_KEY"), os.environ.get("AZURE_SPEECH_REGION")
    if not (key and region) and APPSETTINGS_PATH.exists():
        section = json.loads(APPSETTINGS_PATH.read_text(encoding="utf-8")).get("AzureSpeech", {})
        key, region = key or section.get("ApiKey"), region or section.get("Region")
    if not (key and region):
        raise SystemExit("Azure Speech credentials not found (set AZURE_SPEECH_KEY and AZURE_SPEECH_REGION).")
    return key, region


def xml_escape(s: str) -> str:
    return s.replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;").replace('"', "&quot;")


def synthesize(word: str, locale: str, voice: str, key: str, region: str, retries: int = 3) -> bytes:
    ssml = f"<speak version='1.0' xml:lang='{locale}'><voice name='{voice}'>{xml_escape(word)}</voice></speak>"
    headers = {
        "Ocp-Apim-Subscription-Key": key,
        "Content-Type": "application/ssml+xml",
        "X-Microsoft-OutputFormat": OUTPUT_FORMAT,
        "User-Agent": "LanguageApp-audio-script",
    }
    url = f"https://{region}.tts.speech.microsoft.com/cognitiveservices/v1"
    for attempt in range(retries):
        r = _session.post(url, headers=headers, data=ssml.encode("utf-8"), timeout=30)
        if r.status_code == 200:
            return r.content
        if r.status_code in (429, 503):
            time.sleep(2 ** attempt)
            continue
        raise RuntimeError(f"Azure returned {r.status_code}: {r.text[:200]}")
    raise RuntimeError(f"Azure kept returning 429/503 after {retries} attempts")


def load_input(arg: str):
    if arg == "-":
        return json.load(sys.stdin)
    if arg.startswith("@"):
        return json.loads(Path(arg[1:]).read_text(encoding="utf-8"))
    return json.loads(arg)


def parse_item(item) -> tuple[str, str, str | None]:
    if isinstance(item, dict):
        return item["word"], item.get("language", DEFAULT_LANGUAGE), item.get("voice")
    return item[0], item[1] if len(item) > 1 else DEFAULT_LANGUAGE, item[2] if len(item) > 2 else None


def audio_file_name(language_name: str, word: str) -> str:
    safe_word = re.sub(r'[<>:"/\|?*\x00-\x1f]', "_", word).strip()
    return f"[{language_name}][{safe_word}].mp3"


def write_csv(path: Path, rows: list[tuple[str, str, bytes]]) -> None:
    with path.open("w", encoding="utf-8-sig", newline="") as f:
        writer = csv.writer(f, quoting=csv.QUOTE_ALL)
        writer.writerow(["word", "language", "content_base64"])
        for word, language_name, content in rows:
            writer.writerow([word, language_name, base64.b64encode(content).decode("ascii")])


def main() -> int:
    if len(sys.argv) not in (2, 3):
        print(__doc__, file=sys.stderr)
        return 2
    items = load_input(sys.argv[1])
    output_dir = Path(sys.argv[2]) if len(sys.argv) == 3 else DEFAULT_OUTPUT_DIR
    key, region = get_credentials()
    output_dir.mkdir(parents=True, exist_ok=True)

    csv_rows, failures = [], 0
    for i, item in enumerate(items):
        word, language, voice = parse_item(item)
        try:
            if language not in LANGUAGES:
                raise ValueError(f"unsupported language {language!r} (supported: {', '.join(LANGUAGES)})")
            language_name, locale, default_voice = LANGUAGES[language]
            audio = synthesize(word, locale, voice or default_voice, key, region)
            name = audio_file_name(language_name, word)
            (output_dir / name).write_bytes(audio)
            csv_rows.append((word, language_name, audio))
            print(f"OK    {name} ({len(audio)} bytes)")
        except Exception as ex:  # noqa: BLE001
            failures += 1
            print(f"ERROR {word} ({language}): {ex}", file=sys.stderr)
        if i < len(items) - 1:
            time.sleep(DELAY_SECONDS)

    csv_path = output_dir / f"audio_{datetime.now():%Y%m%d_%H%M%S}.csv"
    write_csv(csv_path, csv_rows)
    print(f"Wrote {len(csv_rows)} mp3 file(s) and {csv_path.name} to {output_dir.resolve()}" + (f"; {failures} failed" if failures else ""))
    return 1 if failures else 0


if __name__ == "__main__":
    sys.exit(main())
