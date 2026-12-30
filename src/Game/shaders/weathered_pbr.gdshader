// PBR con desgaste procedural (D-046). Un único sombreador para escenario y personajes:
// - Texturas PBR (albedo, normal, rugosidad) en proyección triplanar: no hace falta desenvolver UVs.
// - «tint» recolorea la textura conservando su detalle (luminancia × color).
// - Desgaste: musgo que se acumula en las caras que miran arriba, mugre cerca del suelo y humedad (más oscuro y
//   más brillante). Todo con ruido, sin texturas pintadas a mano.
// - Emisión para cristales, runas y ascuas (alimenta el bloom).
shader_type spatial;
render_mode depth_draw_opaque, cull_back;
#include "res://shaders/weathered_pbr.gdshaderinc"
