shader_type canvas_item;

uniform vec4 line_color : source_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform float base_thickness : hint_range(0, 30) = 10.0; 
uniform float base_intensity : hint_range(0, 10) = 0.0;
uniform float glow_falloff : hint_range(0, 10) = 1.5;
uniform float pulse_speed : hint_range(0, 10) = 2.0;
uniform float pulse_amount : hint_range(0, 1) = 0.3;

void fragment() {
    vec4 tex_color = texture(TEXTURE, UV);
    float glow_mask = 0.0;
    
    float pulse = 1.0 + (sin(TIME * pulse_speed) * pulse_amount);
    float current_thickness = base_thickness * pulse;

    if (tex_color.a < 0.9) {
        for (float i = 1.0; i <= 8.0; i++) {
            float dist = (i / 8.0) * current_thickness * TEXTURE_PIXEL_SIZE.x;
            
            float a = 0.0;
            a += texture(TEXTURE, UV + vec2(dist, 0)).a;
            a += texture(TEXTURE, UV + vec2(-dist, 0)).a;
            a += texture(TEXTURE, UV + vec2(0, dist)).a;
            a += texture(TEXTURE, UV + vec2(0, -dist)).a;
            
            if (a > 0.0) {
                glow_mask = max(glow_mask, 1.0 - (i / 8.0));
            }
        }
    }

    float intensity = pow(glow_mask, glow_falloff) * base_intensity;    
    vec4 final_glow = line_color * intensity * (1.0 - tex_color.a);
    
    COLOR = (tex_color * COLOR) + final_glow;
}