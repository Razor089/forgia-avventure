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


def sostituisci(testo, vecchio, nuovo):
    assert testo.count(vecchio) == 1, f"Parchment è cambiato, non trovo una sola volta: {vecchio}"
    return testo.replace(vecchio, nuovo)


# Safari su iPhone rifiuta import("data:...") e fetch("data:...") nelle pagine aperte come file:
# il motore diventa uno script normale e il base64 si decodifica senza richieste.
apre = '<script type="text/plain" id="glulxe.js">'
inizio = src.index(apre)
fine = src.index("</script>", inizio)
motore = src[inizio + len(apre):fine]
motore = sostituisci(motore, "export{un as default};", "window.forgiaGlulxe={default:un};")
motore = motore.replace("import.meta.url", "document.baseURI")
src = src[:inizio] + '<script id="glulxe.js">(function(){"use strict";' + motore + "})();" + src[fine:]
src = sostituisci(src, "return import(`data:text/javascript,${encodeURIComponent(a)}`)", "return window.forgiaGlulxe")
src = sostituisci(src, "let e=await fetch(`data:application/octet-stream;base64,${r}`);if(!e.ok)throw new Error(`Could not parse base64: ${e.status}`);"
                       "return new Uint8Array(await e.arrayBuffer())", "return Uint8Array.from(atob(r),c=>c.charCodeAt(0))")

dest = pathlib.Path(__file__).resolve().parent.parent / "src/Forgia.Core/Esportazione/parchment.html.gz"
dest.write_bytes(gzip.compress(src.encode("utf-8"), 9, mtime=0))
print(dest, dest.stat().st_size, "byte")
