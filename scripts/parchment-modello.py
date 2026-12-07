#!/usr/bin/env python3
"""Rigenera il modello HTML di Parchment usato da "Esporta il gioco con interprete".

Uso:
  git clone --recurse-submodules https://github.com/curiousdannii/parchment
  cd parchment && npm install && node build.js tools web
  node tools/make-single-file.js --story_file=QUALSIASI.ulx --out=/tmp/sf
  python3 scripts/parchment-modello.py /tmp/sf/parchment.html

Toglie la storia incorporata e le opzioni, al loro posto lascia i segnaposto
<!--FORGIA-STORIA--> e {{FORGIA-TITOLO}} che Forgia riempie all'esportazione.
"""
import gzip, re, sys, pathlib

src = pathlib.Path(sys.argv[1]).read_text(encoding="utf-8")
storia = re.compile(r'<script type="text/plain;gzip" id="[^"]+\.(?:ulx|gblorb)">[^<]*</script>\s*'
                    r'<script>parchment_options = \{.*?\}</script>', re.S)
src, n = storia.subn("<!--FORGIA-STORIA-->", src, count=1)
assert n == 1, "storia incorporata non trovata"
src, n = re.subn(r"<title>[^<]*</title>", "<title>{{FORGIA-TITOLO}}</title>", src, count=1)
assert n == 1, "titolo non trovato"
dest = pathlib.Path(__file__).resolve().parent.parent / "src/Forgia.Core/Esportazione/parchment.html.gz"
dest.write_bytes(gzip.compress(src.encode("utf-8"), 9, mtime=0))
print(dest, dest.stat().st_size, "byte")
