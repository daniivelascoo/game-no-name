---
name: verificar-en-godot
description: Compilar y ejecutar La Última Llama en Godot 4.8 sin manos (opciones de DevCapture), sacar capturas y revisarlas para confirmar que un cambio se ve y funciona. Úsala tras cualquier cambio en src/Game o en contenido, y antes de abrir una PR.
---

# Verificar en Godot

## Preparar

```bash
dotnet build src/Game/Game.csproj                      # compila el C# del juego
godot --headless --path src/Game --import              # importa el arte nuevo (después de tocar art/)
```
- Si borras `src/Game/.godot`, vuelve a compilar antes de ejecutar: el ensamblado compilado vive ahí.
- Para empezar desde cero, borra el guardado: Linux `~/.local/share/godot/app_userdata/La Última Llama`,
  Windows `%APPDATA%\Godot\app_userdata\La Última Llama`.
- Sin pantalla (servidor o CI): `xvfb-run -a -s "-screen 0 1920x1080x24" godot --rendering-driver vulkan --resolution 1280x720 …`. El render es Forward+ (D-046): sin GPU hace falta el Vulkan por software (`apt install mesa-vulkan-drivers`) y cada captura tarda minutos. Los avisos de ALSA (audio) no son errores.
- Las capturas salen a 480×270 (la resolución interna). Amplíalas ×2–×4 con NEAREST para revisarlas.
- Para depurar la presentación HD-2D, vuelca a PNG `Hd2dView.Play` (mundo 2D) o la vista de efectos y compara.

## Ejecutar con capturas

```bash
godot --path src/Game -- --capture=/tmp/cap --at=1.5,3,5 [opciones]
```

| Opción | Uso |
| --- | --- |
| `--autoplay` | El Portador va solo a por los enemigos y cruza puertas |
| `--god` | No pierde vida |
| `--goto=jefe`, `tesoro`, `santuario` o `sala:<id>` | Salta a esa sala |
| `--mesa` | Abre la Mesa de Ataques |
| `--mouse=x,y` | Fija el ratón (coordenadas de 480×270); la mira aparece en el suelo debajo |
| `--die=2,10` | Muere en esos segundos |
| `--keys=2:interact,3:move_down` | Pulsa acciones de `InputSetup` en esos segundos |

Ejemplos:
- Flujo completo: `--die=4,10 --keys=2:interact,6:interact,7.5:interact,11:move_down,12:interact,13.5:interact`.
- Animación: varias capturas seguidas (`--at=2,2.1,2.2,2.3`), unidas en una tira y ampliadas ×2–×4 con PIL.

## Revisar de verdad

1. `grep -E "^ERROR|Exception" log | grep -v ERR_CANT_OPEN`: tiene que salir vacío.
2. Abre las capturas (Read) y comprueba lo que la funcionalidad promete: textos que caben, nada tapado, la
   cámara sigue al personaje, los colores y la luz están bien, y no parece demasiado retro.
3. Si algo no se ve bien, corrígelo antes de la PR. Envía al autor las capturas más representativas.

Para una revisión independiente, lanza el agente `verificador-godot` con lo que hay que comprobar.
