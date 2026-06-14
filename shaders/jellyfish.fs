#version 330 core
uniform float time;
uniform vec2 resolution;
uniform sampler2D fft;
out vec4 fragColor;
// credit: https://www.shadertoy.com/view/lXXyDM

#define PI 3.14159265359
#define TWO_PI 6.28318530718

float getFFT(float f) { return texture(fft, vec2(f, 0.0)).r; }

float smoothFFT(float f, float s) {
  float r = getFFT(f);
  r = pow(r, 2.5);
  return mix(r, 0.5, s);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdTentacle(vec2 p, float l, float a) {
  p = vec2(p.x * cos(a) + p.y * sin(a), -p.x * sin(a) + p.y * cos(a));
  float w = 0.05 * sin(p.y * 10.0 + time * 5.0);
  p.x -= w;
  float t = mix(0.03, 0.001, clamp(p.y / l, 0.0, 1.0));
  return length(vec2(p.x, max(0.0, p.y))) - t;
}

float sdJellyfish(vec2 p, float r, float t) {
  float a = atan(p.y, p.x);
  float l = length(p);
  float b = l - r * (1.0 + 0.2 * sin(a * 8.0 + time));
  float n = 1e10;
  for (int i = 0; i < int(t); i++) {
    float tt = float(i) / t;
    float o = TWO_PI * tt;
    float x = p.x - (r + 0.2) * cos(o);
    float y = p.y - (r + 0.2) * sin(o);
    float g = 0.4 + 0.3 * sin(time * 2.0 + tt * TWO_PI);
    n = min(n, sdTentacle(vec2(x, y), g, o));
  }
  return min(b, n);
}

vec2 rotate2D(vec2 p, float a) {
  float s = sin(a);
  float c = cos(a);
  return vec2(p.x * c - p.y * s, p.x * s + p.y * c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy.xy - 0.5 * resolution.xyx.xy) / resolution.xyx.y;
  float bF = smoothFFT(0.1, 0.5);
  float mF = smoothFFT(0.2, 0.3);
  float hF = smoothFFT(0.5, 0.3);
  float r = 0.2 + 0.4 * bF;
  float t = 12.0;
  vec2 s = vec2(0.2 * cos(time * 0.5), 0.1 * sin(time * 0.7));
  uv = rotate2D(uv, time * 0.1);
  float j = sdJellyfish(uv - s, r, t);
  vec3 col = vec3(0.0);
  if (j < 0.0) {
    float p = 0.5 + 0.5 * sin(time * 5.0 + uv.y * 10.0);
    vec3 c = hsv2rgb(
        vec3(fract(time * 0.1 + hF * 2.0), 0.7 + 0.3 * mF, 0.6 + 0.4 * p * bF));

    col = c * (1.0 - smoothstep(-0.01, 0.01, j));
  }
  vec2 bgUV = uv * 0.5 - 0.1 * vec2(cos(time * 0.2), sin(time * 0.3));
  float bgNoise = fract(sin(dot(bgUV, vec2(12.9898, 78.233))) * 43758.5453);
  vec3 bgColor = hsv2rgb(vec3(fract(0.7 + time * 0.02 + bF * 0.1), 0.5,
                              0.1 + 0.05 * bgNoise + 0.05 * bF));
  col = mix(bgColor, col, smoothstep(0.0, 0.01, -j));
  col += 0.05 * vec3(0.2, 0.5, 1.0) / (abs(j) + 0.1);
  float v = 1.0 - smoothstep(0.5, 1.5, length(uv));
  col *= v;
  for (int i = 0; i < 10; i++) {
    vec2 fS =
        vec2(sin(time * (0.1 + float(i) * 0.03) + float(i)),
             mod(1.5 - time * (0.1 + float(i) * 0.03) + float(i), 3.0) - 1.5);
    float l = 0.007 + 0.003 * sin(time + float(i)) + 0.003 * bF;
    float f = length(uv - fS) - l;
    col += vec3(0.2, 0.5, 1.0) * (1.0 - smoothstep(0.0, 0.003, f)) * 0.2;
  }
  fragColor = vec4(col, 1.0);
}