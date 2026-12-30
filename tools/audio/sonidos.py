"""Efectos de sonido originales de La Última Llama, sintetizados con numpy (D-046).

Cada sonido se construye con ruido filtrado, osciladores y envolventes, y pasa por una reverberación corta de
bosque. Son nuestros: no dependen de ninguna biblioteca de sonidos con licencia.
Salida: src/Game/audio/sfx/<id>.wav (44,1 kHz, 16 bits, mono). Uso: python3 tools/audio/sonidos.py
"""
import os
import wave
import numpy as np

SR = 44100
OUT = os.path.join(os.path.dirname(__file__), "..", "..", "src", "Game", "audio", "sfx")
rng = np.random.default_rng(7)


def t(d):
    return np.arange(int(SR * d)) / SR


def env(n, attack=0.005, release=0.2, curve=3.0):
    x = np.arange(n) / SR
    a = np.clip(x / max(attack, 1e-4), 0, 1)
    r = np.exp(-curve * np.maximum(0, x - attack) / max(release, 1e-4))
    return a * r


def noise(d):
    return rng.standard_normal(int(SR * d))


def lowpass(x, cutoff):
    """Filtro de un polo; cutoff puede variar en el tiempo (array)."""
    cutoff = np.broadcast_to(np.asarray(cutoff, float), x.shape)
    a = np.exp(-2 * np.pi * cutoff / SR)
    y = np.zeros_like(x)
    acc = 0.0
    for i in range(len(x)):
        acc = (1 - a[i]) * x[i] + a[i] * acc
        y[i] = acc
    return y


def highpass(x, cutoff):
    return x - lowpass(x, cutoff)


def bandpass(x, lo, hi):
    return lowpass(highpass(x, lo), hi)


def sweep(f0, f1, d, shape="sine"):
    f = np.geomspace(f0, f1, int(SR * d))
    ph = 2 * np.pi * np.cumsum(f) / SR
    if shape == "saw":
        return 2 * ((ph / (2 * np.pi)) % 1) - 1
    if shape == "square":
        return np.sign(np.sin(ph))
    return np.sin(ph)


def reverb(x, amount=0.25, length=0.6):
    """Reverberación corta: ruido con caída exponencial como respuesta del bosque."""
    ir = rng.standard_normal(int(SR * length)) * np.exp(-6 * t(length) / length)
    ir = lowpass(ir, 3000)
    wet = np.convolve(x, ir)[: len(x) + int(SR * length * 0.5)]
    dry = np.concatenate([x, np.zeros(len(wet) - len(x))])
    wet /= np.max(np.abs(wet)) + 1e-9
    return dry + wet * amount * np.max(np.abs(x))


def save(name, x, gain=0.8):
    x = x / (np.max(np.abs(x)) + 1e-9) * gain
    fade = min(len(x), int(SR * 0.01))
    x[-fade:] *= np.linspace(1, 0, fade)
    os.makedirs(OUT, exist_ok=True)
    with wave.open(os.path.join(OUT, f"{name}.wav"), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes((np.clip(x, -1, 1) * 32767).astype(np.int16).tobytes())
    print(name)


def main():
    # Tajo: silbido de aire que sube y baja.
    d = 0.32
    n = noise(d)
    cut = 800 + 5000 * np.sin(np.pi * t(d) / d) ** 2
    save("tajo", reverb(bandpass(n, 300, 1) * 0 + lowpass(highpass(n, 600), cut) * env(len(n), 0.04, 0.12), 0.15))

    # Golpe en carne o madera: golpe grave + chasquido.
    d = 0.35
    body = np.sin(2 * np.pi * np.cumsum(np.geomspace(140, 55, int(SR * d))) / SR) * env(int(SR * d), 0.002, 0.12)
    click = lowpass(noise(d), 2500) * env(int(SR * d), 0.001, 0.03)
    save("golpe", reverb(body * 1.2 + click * 0.8, 0.2))

    # Golpe en caparazón o armadura: metálico, con armónicos inarmónicos.
    d = 0.6
    tt = t(d)
    metal = sum(np.sin(2 * np.pi * f * tt) * np.exp(-tt * k) for f, k in ((620, 9), (1530, 12), (2410, 16), (3870, 22)))
    save("golpe_duro", reverb(metal * 0.6 + lowpass(noise(d), 4000) * env(len(tt), 0.001, 0.02), 0.3))

    # Hechizo: brillo de cristal ascendente (Selene, Luz, Lumen).
    d = 0.9
    tt = t(d)
    shimmer = sum(np.sin(2 * np.pi * f * tt * (1 + 0.3 * tt)) * np.exp(-tt * (3 + i)) for i, f in enumerate((880, 1320, 1760, 2640)))
    save("hechizo", reverb(shimmer * env(len(tt), 0.05, 0.6, 2) + highpass(noise(d), 6000) * env(len(tt), 0.1, 0.4) * 0.2, 0.5))

    # Fuego: soplido con crepitar.
    d = 0.7
    n = noise(d)
    crackle = (rng.random(int(SR * d)) > 0.9985) * rng.standard_normal(int(SR * d)) * 4
    save("fuego", reverb(lowpass(n, 900) * env(len(n), 0.05, 0.4, 2) + highpass(lowpass(crackle, 5000), 800), 0.2))

    # Hielo: cristal que se resquebraja.
    d = 0.6
    n = noise(d)
    cracks = (rng.random(int(SR * d)) > 0.997) * 3.0
    save("hielo", reverb(highpass(n, 4000) * env(len(n), 0.01, 0.3) * 0.5 + bandpass(cracks + n * 0.05, 1500, 7000) * env(len(n), 0.001, 0.4), 0.4))

    # Rayo: zumbido eléctrico con chispazos.
    d = 0.5
    zap = sweep(1800, 120, d, "saw") * env(int(SR * d), 0.002, 0.25)
    save("rayo", reverb(zap * 0.6 + highpass(noise(d), 2000) * (rng.random(int(SR * d)) > 0.7) * env(int(SR * d), 0.002, 0.2), 0.2))

    # Vacío: grave que se hunde y un susurro (Hollow, Fatuos, cristales violetas).
    d = 1.0
    tt = t(d)
    void = sweep(220, 55, d) * env(len(tt), 0.05, 0.6, 2) + bandpass(noise(d), 300, 1200) * env(len(tt), 0.2, 0.5) * 0.3
    save("vacio", reverb(void, 0.6, 1.0))

    # Proyectil: silbido corto.
    d = 0.25
    save("proyectil", reverb(sweep(1400, 500, d) * env(int(SR * d), 0.005, 0.12) * 0.6 + highpass(noise(d), 3000) * env(int(SR * d), 0.005, 0.08) * 0.3, 0.15))

    # Estallido del Fatuo: explosión apagada.
    d = 1.0
    n = noise(d)
    boom = lowpass(n, np.geomspace(3000, 120, len(n))) * env(len(n), 0.002, 0.45, 2)
    save("estallido", reverb(boom + sweep(90, 35, d) * env(len(n), 0.002, 0.4), 0.4, 0.9))

    # Muerte de criatura: suspiro que se apaga y polvo.
    d = 0.8
    save("muerte", reverb(sweep(320, 90, d, "saw") * env(int(SR * d), 0.01, 0.4) * 0.3 + lowpass(noise(d), 1500) * env(int(SR * d), 0.02, 0.3) * 0.6, 0.4))

    # Portador herido: golpe seco y respiración corta.
    d = 0.4
    save("herido", reverb(np.sin(2 * np.pi * np.cumsum(np.geomspace(200, 80, int(SR * d))) / SR) * env(int(SR * d), 0.002, 0.1) + bandpass(noise(d), 400, 2500) * env(int(SR * d), 0.03, 0.15) * 0.5, 0.2))

    # Esquiva: rozar de tela rápido.
    d = 0.22
    n = noise(d)
    save("esquiva", lowpass(highpass(n, 1200), 6000) * env(len(n), 0.02, 0.07), 0.6)

    # Paso en el bosque: hojas y tierra.
    d = 0.12
    n = noise(d)
    save("paso", lowpass(n, 1800) * env(len(n), 0.003, 0.03) + highpass(n, 4000) * env(len(n), 0.003, 0.02) * 0.3, 0.35)

    # Cofre: madera que cruje, bisagra y un brillo de recompensa.
    d = 1.2
    tt = t(d)
    creak = sweep(180, 260, 0.5, "saw")
    creak = np.concatenate([lowpass(creak, 1200) * env(len(creak), 0.05, 0.3), np.zeros(len(tt) - len(creak))])
    chime = np.zeros(len(tt))
    for i, f in enumerate((660, 990, 1320)):
        start = int(SR * (0.45 + i * 0.09))
        seg = np.sin(2 * np.pi * f * t(d)[: len(tt) - start]) * np.exp(-t(d)[: len(tt) - start] * 5)
        chime[start:] += seg * 0.5
    save("cofre", reverb(creak + chime, 0.4))

    # Runa apagada: zumbido que se corta.
    d = 0.6
    save("runa", reverb(sweep(600, 150, d, "square") * env(int(SR * d), 0.002, 0.25) * 0.4 + sweep(1200, 300, d) * env(int(SR * d), 0.002, 0.2) * 0.4, 0.5))

    # Rugido del Rey Ciervo: grave con armónicos y ruido.
    d = 1.8
    tt = t(d)
    f = 70 + 25 * np.sin(2 * np.pi * 3 * tt) * np.exp(-tt)
    ph = 2 * np.pi * np.cumsum(f) / SR
    roar = sum(np.sin(ph * k) / k for k in range(1, 9)) * env(len(tt), 0.15, 1.0, 1.5)
    save("rugido", reverb(roar + bandpass(noise(d), 200, 1400) * env(len(tt), 0.1, 0.8, 1.5) * 0.5, 0.5, 1.2))

    # Interfaz: mover y confirmar.
    d = 0.08
    save("ui_mover", np.sin(2 * np.pi * 1200 * t(d)) * env(int(SR * d), 0.002, 0.03), 0.4)
    d = 0.25
    save("ui_aceptar", reverb((np.sin(2 * np.pi * 880 * t(d)) + np.sin(2 * np.pi * 1320 * t(d)) * (t(d) > 0.07)) * env(int(SR * d), 0.002, 0.12), 0.3), 0.5)

    # Ambiente del bosque (bucle): viento entre hojas y grillos lejanos.
    d = 12.0
    tt = t(d)
    wind = lowpass(noise(d), 500) * (0.6 + 0.4 * np.sin(2 * np.pi * tt / 6.0))
    leaves = highpass(lowpass(noise(d), 5000), 2000) * (0.5 + 0.5 * np.sin(2 * np.pi * tt / 4.0 + 1)) * 0.15
    crickets = np.zeros(len(tt))
    for k in range(18):
        start = int(rng.uniform(0, d - 1) * SR)
        chirp = np.sin(2 * np.pi * rng.uniform(3800, 4600) * t(0.6)) * (np.sin(2 * np.pi * 30 * t(0.6)) > 0.3) * env(int(SR * 0.6), 0.05, 0.3)
        crickets[start:start + len(chirp)] += chirp * 0.05
    loop = wind + leaves + crickets
    blend = int(SR * 1.0)
    loop[:blend] = loop[:blend] * np.linspace(0, 1, blend) + loop[-blend:] * np.linspace(1, 0, blend)
    save("ambiente_bosque", loop[: len(loop) - blend], 0.5)


if __name__ == "__main__":
    main()
