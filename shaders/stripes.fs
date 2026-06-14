#version 330 core
uniform float time;
uniform vec2 resolution;
uniform vec2 mouse;
uniform sampler2D fft;
out vec4 fragColor;
// credit: https://www.shadertoy.com/view/MsXfzr

#define PI 3.14159265359

float getFFT(float f) { return texture(fft, vec2(f, 0.0)).r; }

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void zebra(inout vec4 O, in vec2 uv, in float t, in float speed, float bands) {
  float d = uv.y + t * speed;
  O = vec4(vec3(smoothstep(.4, .41, abs(1.0 + sin(d * bands)) * 0.5)), 1.0);
}

void dots(inout vec4 O, in vec2 uv, in float t, in float speed) {
  uv.y -= t / 10.0;
  O = vec4(vec3(round(1.0 - length(vec2(0.5) - fract(uv * 20.)) * 5.)), 1.0);
}

void main() {
  vec2 uv = gl_FragCoord.xy / resolution.y;
  vec2 normalizedMouse = (mouse / resolution.y - 0.5) * 2.0;
  float t = time;
  float a = atan(normalizedMouse.y, normalizedMouse.x);
  uv -= 0.5;
  uv = mat2(cos(a), -sin(a), sin(a), cos(a)) * uv + 0.5;
  float speed = 0.1 + round(fract(cos(3.37 * uv.x + 7.5)) * 2.0 *
                                (1.0 - mouse.x / resolution.x * 2.0) -
                            1.0);
  vec4 basePattern;
  if (abs(speed) > 0.9) {
    zebra(basePattern, uv, t, speed, 13.7);
  } else if (abs(speed) > 0.3) {
    dots(basePattern, uv, t, speed);
  } else {
    zebra(basePattern, uv, t, speed, 100.2);
  }
  float bassFreq = getFFT(0.1);
  float midFreq = getFFT(0.3);
  float highFreq = getFFT(0.6);
  vec3 fftColor = hsv2rgb(vec3(fract(t * 0.1 + highFreq * 2.0),
                               0.7 + 0.3 * midFreq, 0.6 + 0.4 * bassFreq));
  vec3 finalColor = mix(vec3(0.0), fftColor, basePattern.r);
  fragColor = vec4(finalColor, 1.0);
}