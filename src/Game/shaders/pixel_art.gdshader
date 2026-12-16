// Filtro de pixel art del escenario 3D (GDD §14, D-029): paleta limitada, tramado ordenado 4×4 y contorno oscuro.
// Se aplica a la imagen de 480×270 del escenario; los sprites y la interfaz van por encima, sin filtro.
shader_type canvas_item;

uniform vec2 resolution = vec2(480.0, 270.0);
uniform float levels = 7.0;
uniform float dither = 0.3;
uniform float edge = 0.11;

float luma(sampler2D tex, vec2 uv) {
    return dot(texture(tex, uv).rgb, vec3(0.299, 0.587, 0.114));
}

float bayer(vec2 p) {
    const float m[16] = float[16](0.0, 8.0, 2.0, 10.0, 12.0, 4.0, 14.0, 6.0, 3.0, 11.0, 1.0, 9.0, 15.0, 7.0, 13.0, 5.0);
    int i = int(mod(p.x, 4.0)) + int(mod(p.y, 4.0)) * 4;
    return m[i] / 16.0 - 0.5;
}

void fragment() {
    vec2 px = 1.0 / resolution;
    vec3 c = texture(TEXTURE, UV).rgb;
    float l0 = luma(TEXTURE, UV);
    float e = max(max(abs(l0 - luma(TEXTURE, UV + vec2(px.x, 0.0))), abs(l0 - luma(TEXTURE, UV - vec2(px.x, 0.0)))),
                  max(abs(l0 - luma(TEXTURE, UV + vec2(0.0, px.y))), abs(l0 - luma(TEXTURE, UV - vec2(0.0, px.y)))));
    c = floor(c * levels + 0.5 + bayer(floor(UV * resolution)) * dither) / levels;
    if (e > edge && l0 < luma(TEXTURE, UV + vec2(0.0, px.y)) + 0.02) c *= 0.35;
    COLOR = vec4(c, 1.0);
}
