"""Texturas PBR procedurales de La Última Llama (paso «PBR textures» del 3D realista, D-046).

Cada material sale de un mapa de alturas hecho con ruido fractal tileable (se repite sin costuras). De la altura
salen el color (albedo), el relieve (normal, convención OpenGL que usa Godot) y la rugosidad.
Salida: src/Game/art/pbr/<material>_albedo.png, _normal.png, _rough.png (512×512).
Uso: python3 tools/modelos3d/texturas.py
"""
import os
import numpy as np
from PIL import Image

N = 512
OUT = os.path.join(os.path.dirname(__file__), "..", "..", "src", "Game", "art", "pbr")
rng = np.random.default_rng(1729)


def noise(scale, octaves=5, persistence=0.5, seed=None):
    """Ruido fractal tileable: ruido blanco filtrado en frecuencia (es periódico por construcción)."""
    r = np.random.default_rng(seed) if seed is not None else rng
    fx = np.fft.fftfreq(N)[:, None]
    fy = np.fft.fftfreq(N)[None, :]
    f = np.sqrt(fx ** 2 + fy ** 2) + 1e-6
    total = np.zeros((N, N))
    amp = 1.0
    for o in range(octaves):
        cutoff = scale * (2 ** o) / N
        spectrum = np.fft.fft2(r.standard_normal((N, N))) * np.exp(-(f / cutoff) ** 2)
        layer = np.real(np.fft.ifft2(spectrum))
        layer = (layer - layer.mean()) / (layer.std() + 1e-9)
        total += layer * amp
        amp *= persistence
    total -= total.min()
    return total / total.max()


def stretched(scale_x, scale_y, octaves=4, seed=None):
    """Ruido alargado en una dirección (vetas de corteza o de madera)."""
    r = np.random.default_rng(seed) if seed is not None else rng
    fx = np.fft.fftfreq(N)[:, None]
    fy = np.fft.fftfreq(N)[None, :]
    total = np.zeros((N, N))
    amp = 1.0
    for o in range(octaves):
        g = np.exp(-((fx / (scale_x * 2 ** o / N + 1e-6)) ** 2 + (fy / (scale_y * 2 ** o / N + 1e-6)) ** 2))
        layer = np.real(np.fft.ifft2(np.fft.fft2(r.standard_normal((N, N))) * g))
        total += (layer - layer.mean()) / (layer.std() + 1e-9) * amp
        amp *= 0.5
    total -= total.min()
    return total / total.max()


def cells(count, seed=None):
    """Distancia al centro más cercano (Voronoi tileable): piedras, escamas, placas."""
    r = np.random.default_rng(seed) if seed is not None else rng
    pts = r.random((count, 2)) * N
    yy, xx = np.mgrid[0:N, 0:N].astype(float)
    d1 = np.full((N, N), 1e9)
    d2 = np.full((N, N), 1e9)
    for px, py in pts:
        dx = np.abs(xx - px); dx = np.minimum(dx, N - dx)
        dy = np.abs(yy - py); dy = np.minimum(dy, N - dy)
        d = np.sqrt(dx * dx + dy * dy)
        d2 = np.where(d < d1, d1, np.minimum(d2, d))
        d1 = np.minimum(d1, d)
    edge = (d2 - d1)
    return d1 / d1.max(), edge / edge.max()


def ramp(t, stops):
    """Rampa de color: stops = [(posición, '#rrggbb'), ...]."""
    t = np.clip(t, 0, 1)
    pos = np.array([s[0] for s in stops])
    cols = np.array([[int(s[1][i:i + 2], 16) for i in (1, 3, 5)] for s in stops], float)
    out = np.zeros(t.shape + (3,))
    for c in range(3):
        out[..., c] = np.interp(t, pos, cols[:, c])
    return out


def normal_from(height, strength):
    gx = (np.roll(height, -1, 1) - np.roll(height, 1, 1)) * strength
    gy = (np.roll(height, -1, 0) - np.roll(height, 1, 0)) * strength
    n = np.dstack([-gx, gy, np.ones_like(height)])
    n /= np.linalg.norm(n, axis=2, keepdims=True)
    return ((n * 0.5 + 0.5) * 255).astype(np.uint8)


def save(name, albedo, height, rough, strength=6.0, alpha=None):
    os.makedirs(OUT, exist_ok=True)
    a = np.clip(albedo, 0, 255).astype(np.uint8)
    if alpha is not None:
        a = np.dstack([a, (np.clip(alpha, 0, 1) * 255).astype(np.uint8)])
    Image.fromarray(a).save(os.path.join(OUT, f"{name}_albedo.png"))
    Image.fromarray(normal_from(height, strength)).save(os.path.join(OUT, f"{name}_normal.png"))
    Image.fromarray((np.clip(rough, 0, 1) * 255).astype(np.uint8)).save(os.path.join(OUT, f"{name}_rough.png"))
    print(name)


def grime(albedo, amount, seed):
    """Desgaste: manchas de suciedad que oscurecen y desaturan."""
    g = noise(6, 4, seed=seed)
    k = np.clip((g - 0.55) * 3, 0, 1)[..., None] * amount
    grey = albedo.mean(axis=2, keepdims=True)
    return albedo * (1 - k) + grey * 0.45 * k


def main():
    # Corteza: vetas verticales profundas.
    h = stretched(3, 40, seed=1) * 0.7 + noise(30, 3, seed=2) * 0.3
    save("bark", grime(ramp(h, [(0, "#120d09"), (0.45, "#2e2318"), (0.8, "#4a3a2a"), (1, "#5e4c38")]), 0.5, 3), h, 0.75 + 0.2 * (1 - h), 9)

    # Piedra del bosque: bloques y grietas, con vetas.
    d, edge = cells(40, seed=4)
    h = np.clip(edge * 3, 0, 1) * 0.6 + noise(20, 5, seed=5) * 0.4
    save("stone", grime(ramp(h, [(0, "#16181a"), (0.4, "#3a3d40"), (0.75, "#5b5e60"), (1, "#7a7c7a")]), 0.6, 6), h, 0.65 + 0.3 * (1 - h), 7)

    # Suelo de musgo y hojarasca.
    m = noise(10, 6, seed=7)
    leaf = np.clip((noise(60, 3, seed=8) - 0.6) * 4, 0, 1)
    h = m * 0.7 + leaf * 0.3
    alb = ramp(m, [(0, "#0f1a0d"), (0.4, "#1f3317"), (0.7, "#30491f"), (1, "#45602a")])
    alb = alb * (1 - leaf[..., None]) + ramp(noise(80, 2, seed=9), [(0, "#3a2614"), (1, "#5c3c1c")]) * leaf[..., None]
    save("ground_moss", alb, h, 0.85 + 0.1 * m, 5)

    # Tierra y raíces (caminos).
    h = noise(14, 6, seed=10)
    save("ground_dirt", ramp(h, [(0, "#1a120c"), (0.5, "#33261a"), (1, "#4f3c29")]), h, 0.9 - 0.1 * h, 5)

    # Musgo (capa de desgaste que se acumula encima de rocas, troncos y ruinas).
    h = noise(40, 5, seed=11)
    save("moss", ramp(h, [(0, "#14260f"), (0.5, "#2c4a1a"), (1, "#5a7a2a")]), h, 0.95 * np.ones_like(h), 4)

    # Hojas (con transparencia): racimos de hojas alargadas.
    d, edge = cells(90, seed=12)
    alpha = np.clip((0.55 - d * 2.2) * 6, 0, 1) * np.clip(noise(30, 3, seed=13) * 1.6, 0, 1)
    h = 1 - d
    save("leaves", ramp(noise(25, 4, seed=14), [(0, "#0e1f0e"), (0.5, "#1f3a18"), (1, "#3d5a22")]), h, 0.7 * np.ones_like(h), 3, alpha=alpha)

    # Acero de armadura: cepillado, con golpes.
    brushed = stretched(200, 2, 2, seed=15)
    dents = noise(8, 3, seed=16)
    h = brushed * 0.2 + dents * 0.8
    save("steel", ramp(h, [(0, "#4a5058"), (1, "#9aa2ad")]), h, 0.25 + 0.35 * noise(10, 4, seed=17), 2)

    # Oro envejecido (adornos).
    h = noise(12, 4, seed=18)
    save("gold", ramp(h, [(0, "#5a3f10"), (0.6, "#a8802c"), (1, "#e0c070")]), h, 0.3 + 0.3 * h, 2)

    # Tela: trama de hilos.
    yy, xx = np.mgrid[0:N, 0:N]
    weave = (np.sin(xx / N * 2 * np.pi * 96) * np.sin(yy / N * 2 * np.pi * 96)) * 0.5 + 0.5
    h = weave * 0.4 + noise(20, 4, seed=19) * 0.6
    save("cloth", ramp(h, [(0, "#3a3a44"), (1, "#8a8a98")]), h, 0.9 * np.ones_like(h), 3)

    # Cuero: poros y arrugas.
    d, edge = cells(300, seed=20)
    h = edge * 0.3 + noise(16, 5, seed=21) * 0.7
    save("leather", ramp(h, [(0, "#2a1a10"), (0.6, "#4e3220"), (1, "#6e4a30")]), h, 0.6 + 0.2 * h, 4)

    # Piel (cara y manos): casi lisa.
    h = noise(30, 4, seed=22)
    save("skin", ramp(h, [(0, "#8a5a44"), (1, "#b07c62")]), h, 0.55 * np.ones_like(h), 1)

    # Pelaje: mechones alargados.
    h = stretched(4, 50, 4, seed=23)
    save("fur", ramp(h, [(0, "#1a140e"), (0.6, "#3e3022"), (1, "#5e4a34")]), h, 0.9 * np.ones_like(h), 8)

    # Plumas: escamas alargadas.
    d, edge = cells(160, seed=24)
    h = np.clip(edge * 2, 0, 1) * 0.5 + stretched(3, 30, 3, seed=25) * 0.5
    save("feathers", ramp(h, [(0, "#1a1622"), (0.6, "#3a3448"), (1, "#5a526a")]), h, 0.8 * np.ones_like(h), 6)

    # Quitina (escarabajos): placas brillantes.
    d, edge = cells(25, seed=26)
    h = 1 - d * 0.7 + noise(30, 3, seed=27) * 0.2
    save("chitin", ramp(h, [(0, "#06060a"), (0.7, "#14121c"), (1, "#2a2638")]), h, 0.25 + 0.2 * d, 5)

    # Cristal del Vacío (emisivo en el juego): facetas.
    d, edge = cells(30, seed=28)
    h = d
    save("crystal", ramp(h, [(0, "#c8a0ff"), (0.5, "#8a4ad8"), (1, "#3a1a6a")]), h, 0.08 + 0.1 * d, 4)

    # Madera de tablones (cabaña, cofres).
    grain = stretched(2, 60, 4, seed=29)
    planks = ((np.mgrid[0:N, 0:N][1] // (N // 6)) % 2) * 0.15
    h = grain * 0.8 + planks
    save("wood", grime(ramp(grain + planks, [(0, "#24180e"), (0.6, "#4a3320"), (1, "#6a4a2c")]), 0.4, 30), h, 0.8 * np.ones_like(h), 6)

    # Hueso y asta (Rey Ciervo).
    h = noise(18, 5, seed=31)
    save("bone", ramp(h, [(0, "#6a6050"), (0.6, "#a89a80"), (1, "#d8ccb0")]), h, 0.6 * np.ones_like(h), 4)

    # Agua: ondas suaves (el reflejo planar se mezcla encima).
    h = noise(6, 4, seed=32)
    save("water", ramp(h, [(0, "#05090c"), (1, "#0c161c")]), h, 0.05 * np.ones_like(h), 2)


if __name__ == "__main__":
    main()
