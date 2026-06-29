shader_type canvas_item;
uniform float scroll_speed;

void fragment() {
	// Called for every pixel the material is visible on.
	vec2 shifteduv = UV;
	shifteduv.x += TIME * scroll_speed;
	vec4 col = texture(TEXTURE, shifteduv);
	COLOR = col;
}
