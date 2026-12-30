// Agua con reflejo planar (D-046): una cámara reflejada bajo el plano del agua pinta la escena en
// «reflection_tex»; aquí se mezcla con ondas que distorsionan el reflejo, efecto Fresnel y brillo especular.
shader_type spatial;
render_mode cull_disabled;

uniform sampler2D reflection_tex : source_color, filter_linear;
uniform sampler2D ripple_tex : hint_normal, filter_linear_mipmap, repeat_enable;
uniform vec3 deep_color : source_color = vec3(0.03, 0.07, 0.08);
uniform float distortion = 0.02;

void fragment() {
	vec2 t = vec2(TIME * 0.02, TIME * 0.013);
	vec3 world = (INV_VIEW_MATRIX * vec4(VERTEX, 1.0)).xyz;
	vec3 n1 = texture(ripple_tex, world.xz * 0.35 + t).rgb * 2.0 - 1.0;
	vec3 n2 = texture(ripple_tex, world.xz * 0.21 - t * 1.3).rgb * 2.0 - 1.0;
	vec2 wobble = (n1.xy + n2.xy) * distortion;
	vec3 reflection = texture(reflection_tex, SCREEN_UV + wobble).rgb;
	float fresnel = 0.35 + 0.65 * pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 3.0);
	ALBEDO = deep_color;
	// Lo que refleja el agua (cámara reflejada) y un brillo frío de cielo nocturno en los bordes (Fresnel).
	EMISSION = reflection * fresnel * 1.4 + vec3(0.02, 0.05, 0.07) * fresnel;
	ROUGHNESS = 0.04;
	METALLIC = 0.0;
	SPECULAR = 0.8;
	NORMAL_MAP = normalize(vec3((n1.xy + n2.xy) * 0.5, 1.0)) * 0.5 + 0.5;
}
