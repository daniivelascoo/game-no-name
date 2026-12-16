"""Renderiza las escenas de concepto 3D (escenas.html) a PNG con Chrome sin pantalla.

Uso:  python3 tools/concepto3d/render.py [escena,escena,...]   (por defecto, todas)
      Retrato de una criatura: retrato:<id>, por ejemplo retrato:espora
      Pixel art: RES=480 python3 tools/concepto3d/render.py ...  (resolución interna de 480×270)
      Tamaño de la imagen: ANCHO=1920 (con RES=480 da un escalado exacto ×4)
      Distancia de cámara: CAM=0.7 (multiplica la distancia de la cámara de juego)
Salida: tools/concepto3d/salida/<escena>.png  (1600×900)

Necesita: Python 3 con playwright, Google Chrome y three@0.170.0 en tools/concepto3d/node_modules
(`npm i --prefix tools/concepto3d three@0.170.0`). Sirve la carpeta por HTTP y sustituye la CDN por la copia
local, así funciona también sin acceso a internet. Los iconos de la barra se toman de src/Game/art/icons.
"""
import asyncio, base64, glob, json, os, sys, threading, http.server, functools
from playwright.async_api import async_playwright

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, "..", ".."))
SCENES = ["exploracion", "combate", "jefe", "seleccion", "santuario", "ruinas", "cripta", "fragua"]
OUT = os.path.join(HERE, "salida")


def build_page():
    icons = {os.path.basename(f)[:-4]: "data:image/png;base64," + base64.b64encode(open(f, "rb").read()).decode()
             for f in glob.glob(os.path.join(REPO, "src/Game/art/icons/*.png"))}
    html = open(os.path.join(HERE, "escenas.html"), encoding="utf-8").read()
    heroes = {os.path.basename(f)[:-4]: "data:image/png;base64," + base64.b64encode(open(f, "rb").read()).decode()
              for f in glob.glob(os.path.join(REPO, "src/Game/art/heroes/*.png")) + glob.glob(os.path.join(REPO, "src/Game/art/enemies/*.png"))}
    html = html.replace("__ICONS__", json.dumps(icons)).replace("__HEROES__", json.dumps(heroes)).replace("https://cdn.jsdelivr.net/npm/three@0.170.0/", "/node_modules/three/")
    open(os.path.join(HERE, "_render.html"), "w", encoding="utf-8").write(html)


def serve():
    class Quiet(http.server.SimpleHTTPRequestHandler):
        def log_message(self, *args):
            pass
    handler = functools.partial(Quiet, directory=HERE)
    server = http.server.ThreadingHTTPServer(("127.0.0.1", 0), handler)
    threading.Thread(target=server.serve_forever, daemon=True).start()
    return server


async def main(names):
    os.makedirs(OUT, exist_ok=True)
    build_page()
    server = serve()
    port = server.server_address[1]
    async with async_playwright() as p:
        browser = await p.chromium.launch(channel="chrome", args=["--use-gl=angle", "--use-angle=swiftshader", "--enable-unsafe-swiftshader"])
        for name in names:
            page = await browser.new_page(viewport={"width": int(os.environ.get("ANCHO", 1600)), "height": int(os.environ.get("ANCHO", 1600)) * 9 // 16})
            errors = []
            page.on("pageerror", lambda e: errors.append(str(e)))
            shot, _, extra = name.partition(":")
            opts = {k: os.environ[k.upper()] for k in ("pix", "res", "cam") if os.environ.get(k.upper())}
            query = f"shot={shot}" + (f"&bicho={extra}&heroe={extra}" if extra else "") + "".join(f"&{k}={v}" for k, v in opts.items())
            await page.goto(f"http://127.0.0.1:{port}/_render.html?{query}")
            await page.wait_for_function("document.title === 'listo'", timeout=120000)
            suffix = "".join(f"_{k}{v}" for k, v in opts.items())
            await page.screenshot(path=os.path.join(OUT, f"{name.replace(':', '_')}{suffix}.png"))
            print(name, "ok" if not errors else errors)
            await page.close()
        await browser.close()
    server.shutdown()
    os.remove(os.path.join(HERE, "_render.html"))


if __name__ == "__main__":
    asyncio.run(main(sys.argv[1].split(",") if len(sys.argv) > 1 else SCENES))
