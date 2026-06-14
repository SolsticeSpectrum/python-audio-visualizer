#version 330 core
uniform float time;
uniform vec2 mouse;
uniform vec2 resolution;
out vec4 O;
void zebra(inout vec4 O, in vec2 uv, in float t, in float speed, float bands) {
    float d = uv.y + t * speed;
    O = vec4(smoothstep(.4, .41, abs(1.0 + sin( d * bands))*0.5));
}
void dots(inout vec4 O, in vec2 uv, in float t, in float speed) {
    uv.y -= time / 10.0;
    O = vec4(round(1.0-length(vec2(0.5) - fract(uv*20.))*5.));
}
void main()
{
    vec2 uv = gl_FragCoord.xy.xy / resolution.xyx.y, mouse_glslmc_0 = (vec2(mouse.xyxy.xy / resolution.xyx.y) - .5 )*2.;
    float t = time, a = atan(mouse_glslmc_0.y,mouse_glslmc_0.x);
    uv-=.5;
    uv = mat2(cos(a),-sin(a),sin(a),cos(a)) * uv + .5;
    float speed = 0.1 + round( fract( cos( 3.37 * uv.x + 7.5 )) * 2. * (1. - mouse.xyxy.x / resolution.xyx.x * 2.) -1.0);
    if(abs(speed) > .9) {
      zebra(O, uv, t, speed, 13.7);
    } else if(abs(speed) > .3) {
      dots(O, uv, t, speed);
    } else {
      zebra(O, uv, t, speed, 100.2);
    }   
}

/*
vec2 rotate2D(vec2 _st, float _angle){
    _st -= .5;
    _st =  mat2(cos(_angle),-sin(_angle),sin(_angle),cos(_angle)) * _st;
    return _st + .5;
}
void main()
{
    float t = time;
    vec2 u = gl_FragCoord.xy.xy / resolution.xyx.y;
    
    // rotate everything with mouse_glslmc_0
    vec2 mouse_glslmc_0 = (vec2(mouse.xyxy.xy / resolution.xyx.y) - .5 ) * 2.;
    float angle = atan(mouse_glslmc_0.y,mouse_glslmc_0.x);
    float ta = t*0.1;
    u = rotate2D(u,angle+ta);
   
    // random speed in both directions
    float minimumSpeed = .1;
    float speed =  round( fract( cos( 3.37 * u.x + 7.5 ))*2.-1.) ;
    speed += minimumSpeed;
        
    // hm
    float d = u.y + t * speed;
    float bands = 13.7;
    float g = (1. + sin( d * bands)) * .5;
    O = vec4(round(g));
}
*/