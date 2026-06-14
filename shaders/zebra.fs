#version 330 core
uniform float time;
uniform vec2 resolution;
uniform sampler2D fft;
out vec4 fragColor;
// credit: https://www.shadertoy.com/view/XscfzB

#define PI 3.14159265359

float getFFT(float f) { return texture(fft, vec2(f, 0.0)).r; }

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = gl_FragCoord.xy / resolution.y;
  float t = time * 0.004;
  vec2 center = vec2(0.5, 0.5);
  float g = 3.1;
  center.x += sin(uv.y * g + t + time);
  center.y += cos(uv.x * g + t);
  float d = distance(uv, center);
  float r = 10.0;
  float k = -sin(d * 6.283 * r - t);
  float e = smoothstep(0.0, fwidth(k) * 1.5, k);
  float i = sqrt(max(e, 0.0));
  float bf = getFFT(0.1);
  float mf = getFFT(0.3);
  float hf = getFFT(0.6);
  vec3 f = hsv2rgb(vec3(fract(hf * 2.0), 0.7 + 0.3 * mf, 0.6 + 0.4 * bf));
  vec3 c = mix(vec3(0.0), f, i);
  fragColor = vec4(c, 1.0);
}