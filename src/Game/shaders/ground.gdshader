// Suelo del bosque (D-046): mezcla suave, sin casillas, entre musgo con hojarasca, tierra de los caminos y musgo
// vivo. El color de vértice dice qué hay en cada punto (r: camino, g: musgo vivo, b: humedad) y un ruido rompe los
// bordes. Texturas PBR en proyección desde arriba.
shader_type spatial;

uniform sampler2D moss_albedo : source_color, filter_linear_mipmap, repeat_enable;
uniform sampler2D moss_normal : hint_normal, filter_linear_mipmap, repeat_enable;
uniform sampler2D dirt_albedo : source_color, filter_linear_mipmap, repeat_enable;
uniform sampler2D dirt_normal : hint_normal, filter_linear_mipmap, repeat_enable;
uniform sampler2D lush_albedo : source_color, filter_linear_mipmap, repeat_enable;
uniform sampler2D lush_normal : hint_normal, filter_linear_mipmap, repeat_enable;
uniform float uv_scale = 0.35;

varying vec3 world_pos;

float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float vnoise(vec2 p) {
	vec2 i = floor(p); vec2 f = fract(p); f = f * f * (3.0 - 2.0 * f);
	return mix(mix(hash(i), hash(i + vec2(1, 0)), f.x), mix(hash(i + vec2(0, 1)), hash(i + vec2(1, 1)), f.x), f.y);
}
float fbm(vec2 p) { float v = 0.0; float a = 0.5; for (int i = 0; i < 4; i++) { v += a * vnoise(p); p *= 2.03; a *= 0.5; } return v; }

void vertex() {
	world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	vec2 uv = world_pos.xz * uv_scale;
	float n = fbm(world_pos.xz * 0.9);
	float path = smoothstep(0.35, 0.65, COLOR.r + (n - 0.5) * 0.7);
	float lush = smoothstep(0.35, 0.65, COLOR.g + (n - 0.5) * 0.5);
	vec3 albedo = mix(texture(moss_albedo, uv).rgb, texture(dirt_albedo, uv * 1.3).rgb, path);
	vec3 nm = mix(texture(moss_normal, uv).rgb, texture(dirt_normal, uv * 1.3).rgb, path);
	albedo = mix(albedo, texture(lush_albedo, uv * 1.6).rgb * 1.25, lush);
	nm = mix(nm, texture(lush_normal, uv * 1.6).rgb, lush);
	float wet = COLOR.b * smoothstep(0.3, 0.7, n);
	ALBEDO = albedo * (1.0 - wet * 0.4);
	ROUGHNESS = mix(0.9, 0.15, wet);
	NORMAL_MAP = nm;
}
