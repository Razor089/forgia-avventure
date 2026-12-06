#!/usr/bin/env python3
"""Genera le texture del tema di Forgia (tutte ripetibili senza giunture).

Sono procedurali: niente immagini di terzi, quindi nessun problema di licenza.
Uso: python3 scripts/texture.py <cartella di destinazione>
"""
import sys
import os
import numpy as np
from PIL import Image

rng = np.random.default_rng(1977)


def campo(n, m, esponente, rng=rng):
    """Rumore gaussiano periodico con spettro 1/f^esponente (si ripete senza giunture)."""
    fx = np.fft.fftfreq(m)[None, :]
    fy = np.fft.fftfreq(n)[:, None]
    f = np.sqrt(fx * fx + fy * fy)
    f[0, 0] = 1
    spettro = (rng.normal(size=(n, m)) + 1j * rng.normal(size=(n, m))) / f ** esponente
    spettro[0, 0] = 0
    c = np.real(np.fft.ifft2(spettro))
    c -= c.min()
    return c / c.max()


def anisotropo(n, m, sx, sy, rng=rng):
    """Rumore periodico allungato (fibre, venature del legno, metallo spazzolato)."""
    fx = np.fft.fftfreq(m)[None, :] * sx
    fy = np.fft.fftfreq(n)[:, None] * sy
    f = np.sqrt(fx * fx + fy * fy)
    f[0, 0] = 1
    spettro = (rng.normal(size=(n, m)) + 1j * rng.normal(size=(n, m))) * np.exp(-f * 6) / np.sqrt(f)
    spettro[0, 0] = 0
    c = np.real(np.fft.ifft2(spettro))
    c -= c.min()
    return c / c.max()


def worley(n, m, punti, rng=rng):
    """Rumore cellulare periodico: distanza dal punto più vicino (pori e grana del cuoio)."""
    p = rng.random((punti, 2)) * [n, m]
    yy, xx = np.mgrid[0:n, 0:m]
    d = np.full((n, m), 1e9)
    d2 = np.full((n, m), 1e9)
    for py, px in p:
        dy = np.abs(yy - py); dy = np.minimum(dy, n - dy)
        dx = np.abs(xx - px); dx = np.minimum(dx, m - dx)
        dist = np.sqrt(dx * dx + dy * dy)
        d2 = np.where(dist < d, d, np.minimum(d2, dist))
        d = np.minimum(d, dist)
    return d, d2


def colora(valori, scuro, chiaro):
    v = np.clip(valori, 0, 1)[..., None]
    a = np.array(scuro, float)
    b = np.array(chiaro, float)
    return a + (b - a) * v


def salva(rgb, percorso):
    Image.fromarray(np.clip(rgb, 0, 255).astype(np.uint8)).save(percorso, optimize=True)


def sfoca(a, r):
    """Sfocatura periodica (via FFT) con raggio r in pixel."""
    n, m = a.shape
    fy = np.fft.fftfreq(n)[:, None]; fx = np.fft.fftfreq(m)[None, :]
    g = np.exp(-2 * (np.pi * r) ** 2 * (fx * fx + fy * fy))
    return np.real(np.fft.ifft2(np.fft.fft2(a) * g))


def rilievo(h, forza):
    """Illuminazione dall'alto a sinistra di una mappa di altezze periodica."""
    gx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * forza
    gy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * forza
    nz = 1 / np.sqrt(gx * gx + gy * gy + 1)
    lx, ly, lz = -0.5, -0.6, 0.62
    return np.clip((-gx * lx - gy * ly + lz) * nz, 0, 1)


def grana_cuoio(n, celle, forza):
    d, d2 = worley(n, n, celle)
    passo = np.sqrt(n * n / celle)
    h = np.clip(1 - d / (passo * 0.75), 0, 1) ** 0.6       # ogni cella è un piccolo rilievo
    h = sfoca(h, 0.8) + 0.25 * campo(n, n, 1.4)
    return rilievo(h, forza)


def cuoio(dest):
    n = 256
    luce = grana_cuoio(n, 1400, 2.2)
    macchie = campo(n, n, 1.8)
    base = colora(0.55 * macchie + 0.45 * campo(n, n, 1.0), (40, 22, 14), (84, 48, 28))
    rgb = base * (0.55 + 0.75 * luce)[..., None]
    salva(rgb, os.path.join(dest, "cuoio.png"))


def cuoio_rosso(dest):
    n = 256
    luce = grana_cuoio(n, 1600, 2.0)
    macchie = campo(n, n, 1.8)
    base = colora(macchie, (78, 14, 14), (138, 30, 26))
    rgb = base * (0.6 + 0.65 * luce)[..., None]
    salva(rgb, os.path.join(dest, "cuoio_rosso.png"))


def pergamena(dest):
    n = 512
    nuvole = campo(n, n, 1.9)
    medie = campo(n, n, 1.2)
    fibre = anisotropo(n, n, 1.0, 7.0)
    puntini = (rng.random((n, n)) > 0.9985).astype(float)
    v = 0.55 * nuvole + 0.25 * medie + 0.20 * fibre
    rgb = colora(v, (214, 188, 140), (250, 238, 210))
    rgb -= (puntini * 60)[..., None]
    salva(rgb, os.path.join(dest, "pergamena.png"))


def pergamena_scura(dest):
    n = 512
    nuvole = campo(n, n, 2.0)
    fibre = anisotropo(n, n, 1.0, 6.0)
    v = 0.7 * nuvole + 0.3 * fibre
    rgb = colora(v, (176, 142, 92), (228, 202, 150))
    salva(rgb, os.path.join(dest, "pergamena_scura.png"))


def legno(dest):
    n, m = 256, 512
    yy, xx = np.mgrid[0:n, 0:m]
    distorsione = campo(n, m, 1.8) * 30 + anisotropo(n, m, 2.0, 0.1) * 8
    anelli = (yy + distorsione) * 7 / n
    anelli = anelli - np.floor(anelli)                    # dente di sega: venature nette
    venature = np.exp(-((anelli - 0.15) ** 2) / 0.004)
    fibra = anisotropo(n, m, 5.0, 0.12)
    v = 0.55 * fibra + 0.25 * (1 - venature) + 0.2 * campo(n, m, 1.5)
    rgb = colora(v, (38, 21, 12), (112, 70, 40))
    salva(rgb, os.path.join(dest, "legno.png"))


def ottone(dest):
    n, m = 64, 512
    spazzolato = anisotropo(n, m, 4.0, 0.08)
    fine = rng.normal(size=(n, m)) * 0.04
    v = 0.85 * spazzolato + fine + 0.1
    rgb = colora(v, (150, 112, 52), (232, 200, 122))
    salva(rgb, os.path.join(dest, "ottone.png"))


def tavolo(dest):
    """Fondo della mappa: carta di una vecchia mappa, con macchie più marcate."""
    n = 512
    nuvole = campo(n, n, 2.1)
    macchie = campo(n, n, 1.4)
    fibre = anisotropo(n, n, 1.0, 5.0)
    v = 0.5 * nuvole + 0.3 * macchie + 0.2 * fibre
    rgb = colora(v, (196, 166, 116), (238, 220, 180))
    salva(rgb, os.path.join(dest, "tavolo.png"))


if __name__ == "__main__":
    dest = sys.argv[1] if len(sys.argv) > 1 else "."
    os.makedirs(dest, exist_ok=True)
    for f in (cuoio, cuoio_rosso, pergamena, pergamena_scura, legno, ottone, tavolo):
        f(dest)
        print("ok", f.__name__)
