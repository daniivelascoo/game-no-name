// Cuerpo común de weathered_pbr y weathered_pbr_cut (ver weathered_pbr.gdshader).

uniform sampler2D albedo_tex : source_color, filter_linear_mipmap, repeat_enable;
uniform sampler2D normal_tex : hint_normal, filter_linear_mipmap, repeat_enable;
uniform sampler2D rough_tex : hint_default_white, filter_linear_mipmap, repeat_enable;
uniform sampler2D moss_tex : source_color, filter_linear_mipmap, repeat_enable;
uniform sampler2D moss_normal_tex : hint_normal, filter_linear_mipmap, repeat_enable;

uniform vec3 tint = vec3(1.0);
uniform float tint_amount : hint_range(0.0, 1.0) = 0.0;
uniform float tint_gain = 2.2;
uniform float metallic : hint_range(0.0, 1.0) = 0.0;
uniform float roughness_scale = 1.0;
uniform float uv_scale = 1.0;
uniform bool world_space = true;
uniform float normal_strength = 1.0;
uniform vec3 emission_color = vec3(0.0);
uniform float emission_energy = 0.0;
uniform bool alpha_cut = false;
uniform float moss_amount : hint_range(0.0, 1.0) = 0.0;
uniform float grime_amount : hint_range(0.0, 1.0) = 0.25;
uniform float wetness : hint_range(0.0, 1.0) = 0.0;
// Contraluz suave en los personajes para que se lean sobre el suelo oscuro desde la cámara alta.
uniform float rim : hint_range(0.0, 1.0) = 0.0;
// Ventana alrededor del Portador: el escenario alto (copas, troncos) se aclara con un tramado para no taparlo.
uniform bool reveal_hero = false;
global uniform vec2 hero_screen;
global uniform float reveal_radius;

varying vec3 tri_pos;
varying vec3 tri_normal;
varying vec3 world_pos;
varying vec3 world_normal;

void vertex() {
	world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	world_normal = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	tri_pos = world_space ? world_pos : VERTEX;
	tri_normal = world_space ? world_normal : NORMAL;
}

// Una función por tipo de textura: Godot exige que un mismo parámetro sampler reciba texturas con las mismas pistas.
vec4 triplanar(sampler2D tex, vec3 p, vec3 w) {
	return texture(tex, p.zy) * w.x + texture(tex, p.xz) * w.y + texture(tex, p.xy) * w.z;
}

vec4 triplanar_normal(sampler2D tex, vec3 p, vec3 w) {
	return texture(tex, p.zy) * w.x + texture(tex, p.xz) * w.y + texture(tex, p.xy) * w.z;
}

float triplanar_rough(sampler2D tex, vec3 p, vec3 w) {
	return texture(tex, p.zy).r * w.x + texture(tex, p.xz).r * w.y + texture(tex, p.xy).r * w.z;
}

float hash(vec3 p) {
	p = fract(p * 0.3183099 + 0.1);
	p *= 17.0;
	return fract(p.x * p.y * p.z * (p.x + p.y + p.z));
}

float vnoise(vec3 x) {
	vec3 i = floor(x);
	vec3 f = fract(x);
	f = f * f * (3.0 - 2.0 * f);
	return mix(mix(mix(hash(i), hash(i + vec3(1, 0, 0)), f.x), mix(hash(i + vec3(0, 1, 0)), hash(i + vec3(1, 1, 0)), f.x), f.y),
		mix(mix(hash(i + vec3(0, 0, 1)), hash(i + vec3(1, 0, 1)), f.x), mix(hash(i + vec3(0, 1, 1)), hash(i + vec3(1, 1, 1)), f.x), f.y), f.z);
}

float fbm(vec3 p) {
	float v = 0.0;
	float a = 0.5;
	for (int i = 0; i < 4; i++) { v += a * vnoise(p); p *= 2.07; a *= 0.5; }
	return v;
}

void fragment() {
	if (reveal_hero && world_pos.y > 0.9) {
		vec2 d = (SCREEN_UV - hero_screen) * vec2(VIEWPORT_SIZE.x / VIEWPORT_SIZE.y, 1.0);
		float k = smoothstep(reveal_radius, reveal_radius * 0.55, length(d)) * smoothstep(0.9, 1.8, world_pos.y);
		int bx = int(FRAGCOORD.x) % 4;
		int by = int(FRAGCOORD.y) % 4;
		float bayer = float((bx * 4 + by * 11) % 16) / 16.0;
		if (k > bayer + 0.02) discard;
	}
	vec3 w = pow(abs(normalize(tri_normal)), vec3(4.0));
	w /= (w.x + w.y + w.z);
	vec3 p = tri_pos * uv_scale;
	vec4 base = triplanar(albedo_tex, p, w);
	if (alpha_cut && base.a < 0.45) discard;
	vec3 albedo = base.rgb;
	float luma = dot(albedo, vec3(0.299, 0.587, 0.114));
	albedo = mix(albedo, tint * luma * tint_gain, tint_amount);
	float rough = triplanar_rough(rough_tex, p, w) * roughness_scale;
	vec3 nmap = triplanar_normal(normal_tex, p, w).rgb;

	// Desgaste procedural.
	float n = fbm(world_pos * 1.7);
	float up = clamp(world_normal.y, 0.0, 1.0);
	float moss = smoothstep(0.55, 0.85, up * 0.8 + n * 0.6) * moss_amount;
	vec3 moss_col = triplanar(moss_tex, p * 1.3, w).rgb;
	albedo = mix(albedo, moss_col, moss);
	rough = mix(rough, 0.95, moss);
	nmap = mix(nmap, triplanar_normal(moss_normal_tex, p * 1.3, w).rgb, moss);
	float grime = (1.0 - smoothstep(0.0, 0.6, world_pos.y)) * smoothstep(0.35, 0.75, n) * grime_amount;
	albedo *= 1.0 - grime * 0.55;
	float wet = wetness * smoothstep(0.3, 0.7, fbm(world_pos * 0.6 + 3.1));
	albedo *= 1.0 - wet * 0.35;
	rough = mix(rough, 0.12, wet);

	ALBEDO = albedo;
	METALLIC = metallic * (1.0 - moss);
	ROUGHNESS = clamp(rough, 0.04, 1.0);
	NORMAL_MAP = nmap;
	NORMAL_MAP_DEPTH = normal_strength;
	EMISSION = emission_color * emission_energy;
	RIM = rim;
	RIM_TINT = 0.3;
}
