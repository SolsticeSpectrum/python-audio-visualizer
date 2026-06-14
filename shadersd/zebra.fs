#version 330 core
uniform float time;
uniform vec2 mouse;
uniform vec2 resolution;
out vec4 fragColor;
void main()
{
    vec2 uv = gl_FragCoord.xy/resolution.xyx.y;
    float t = time*.004;
    vec2 center = vec2(mouse.xyxy/1000.0);
    float g = 3.1;
    center.x+=sin(uv.y*g+t+time);
    center.y+=cos(uv.x*g+t);
    float d = distance(uv,center);
	float k = -sin(d*6.283*10. - t);
	float e = smoothstep(0., fwidth(k)*1.5, k);
	fragColor = vec4(sqrt(max(e, 0.)));
}