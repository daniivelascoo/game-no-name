"""Exporta el sprite de cada Portador (Brena, Ix, Nox, Maela) a src/Game/art/sprites/<id>.png."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, "..", ".."))
sys.path.insert(0, HERE)
from PIL import Image
from spr import native
exec(open(os.path.join(HERE, "personajes.py")).read())
exec(open(os.path.join(HERE, "portadores.py")).read())
OUT = os.path.join(REPO, "src/Game/art/sprites")
for name, grid, palette in NEW:
    Image.fromarray(native(grid, palette)[0], "RGBA").save(f"{OUT}/{name}.png")
    print(name)
