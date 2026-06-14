#version 330 core
uniform float time;
uniform vec2 resolution;
uniform sampler2D fft;
out vec4 fragColor;
// credit: https://www.shadertoy.com/view/3tVBzD

#define PI 3.14159265
#define FFT(a) texelFetch(fft, ivec2(a, 0), 0).x
#define sat(a) clamp(a, 0., 1.)

float lenny(vec2 uv) { return abs(uv.x) + abs(uv.y); }

float _sph(vec3 p, float r) { return length(p) - r; }

float _cube(vec3 p, vec3 s) {
  vec3 l = abs(p) - s;
  return max(l.x, max(l.y, l.z));
}

float _plane(vec3 p) { return p.y; }

vec2 _min(vec2 a, vec2 b) {
  return (a.x < b.x) ? a : b;
}

vec2 map(vec3 p) {
  float sin_time = sin(time);
  float cos_time_05 = cos(time * 0.5);
  float sin_time_2 = sin(time * 2.0);
  vec2 gnd = vec2(_plane(-p), 0.0);
  vec3 sphPos1 = p + vec3(0.0, 2.0, sin_time_2);
  float sph1 = _sph(sphPos1, 0.5);
  vec3 sphPos2 = p - vec3(sin_time, -2.0 + cos_time_05, 0.0);
  float sph2 = _sph(sphPos2, 0.5);
  vec2 ex = vec2(min(sph1, sph2), 1.0);
  vec2 outD = _min(ex, gnd);
  float repa = 20.0;
  vec3 pa = p + vec3(0.0, 3.0, time * 15.0);
  pa.z = mod(pa.z + 0.5 * repa, repa) - repa * 0.5;
  pa.x += sin(pa.z - time) * 1.5;
  pa.y += cos(pa.z + time) + sin_time;
  vec2 cubeA = vec2(_cube(pa, vec3(0.1, 0.1, 5.0)), 1.0);
  float repb = 40.0;
  vec3 pb = p + vec3(3.0, 3.0, time * 25.0);
  pb.z = mod(pb.z + 0.5 * repb, repb) - repb * 0.5;
  vec2 cubeB = vec2(_cube(pb, vec3(0.2, 1.0, 15.0)), 2.0);
  float repc = 40.0;
  vec3 pc = p + vec3(-3.0, 0.0, time * 55.0);
  pc.z = mod(pc.z + 0.5 * repc, repc) - repc * 0.5;
  vec2 cubeC = vec2(_cube(pc, vec3(0.5, 0.05, 15.0)), 2.0);
  outD = _min(outD, cubeA);
  outD = _min(outD, cubeB);
  outD = _min(outD, cubeC);
  return outD;
}

vec3 getCam(vec3 rd, vec2 uv) {
  vec3 r = normalize(cross(rd, vec3(0.0, 1.0, 0.0)));
  vec3 u = normalize(cross(rd, r));
  float sin_time_05 = sin(time * 0.5);
  float mixFactor = mix(0.1, 0.5, sin_time_05 * 0.5 + 0.5);
  uv *= pow(sat(length(uv)), mixFactor);

  return normalize(rd + uv.x * r + uv.y * u);
}

vec3 normal(vec3 p, float d) {
  vec3 eps = vec3(0.01, 0.0, 0.0);
  return normalize(vec3(
    map(p + eps.xyy).x - d,
    map(p + eps.yxy).x - d,
    map(p + eps.yyx).x - d
  ));
}

vec3 rdr(vec2 uv) {
  vec3 col = vec3(0.392, 0.212, 0.471) * (1.0 - sat(lenny(uv * 2.0)));
  float sin_time_05 = sin(time * 0.5);
  float sin_time = sin(time);
  vec3 ro = vec3(sin_time_05 * 3.0, sin_time * 0.5 - 1.5, -7.0);
  vec3 ta = vec3(0.0, -2.0, 0.0);
  vec3 rd = normalize(ta - ro);
  rd = getCam(rd, uv);
  vec3 p = ro;
  for (int i = 0; i < 64; ++i) {
    vec2 res = map(p);
    if (res.x < 0.01) {
      vec3 n = normal(p, res.x);
      vec3 a = vec3(0.784, 0.000, 1.000);
      vec3 b = vec3(0.000, 1.000, 0.569);
      if (res.y == 2.0) {
        a = vec3(1.000, 0.020, 0.216);
        b = vec3(0.996, 0.765, 0.125);
      }
      col = mix(a, b, sat(0.5 + 0.5 * dot(n, normalize(vec3(1.0)))));
      if (res.y < 0.5) {
        col = vec3(0.5);
        float th = 0.9;
        vec2 sine = sat(sin(p.xz * 5.0 + vec2(0.0, time * 25.0)) - th) / th;
        float dgrd = mix(40.0, 1.0, pow(sat(length(p.xz * 0.01)), 0.05));
        col *= sat(max(sine.x, sine.y) * dgrd);
        col = mix(vec3(0.212, 0.227, 0.490) * 0.5, vec3(0.102, 1.000, 0.655), sat(col.x * 3.0));
      }
      break;
    }
    p += res.x * rd * 0.7;
  }
  col *= (1.0 - sat(lenny(uv))) + 0.5;
  col += vec3(0.102, 1.000, 0.655) * (1.0 - sat(lenny(uv))) * 0.15;
  return col;
}

float rand(vec2 co) {
  return fract(sin(dot(co.xy, vec2(12.9898, 78.233))) * 43758.5453);
}

vec3 quantize(vec2 uv, vec3 c, float th) {
  return floor(c / th + rand(uv)) * th;
}

vec2 pixpix(vec2 uv, float q) {
  return floor(uv / q) * q;
}

vec4 final(vec2 fragCoord) {
  vec2 uv = (fragCoord - 0.5 * resolution.xy) / resolution.x;
  uv *= mix(1.0, 1.9, FFT(10.0));
  uv = pixpix(uv, 0.005);
  vec3 col = rdr(uv);
  float len = sat(length(uv * 1.25));
  col *= 1.0 - len * len;
  col = quantize(uv, col, 0.25);
  col = mix(col, col.zxy, sat(sin(time)));
  col = mix(col, col.yzx, pow(sat(sin(time * 0.05 * FFT(100.0))), 5.0));
  return vec4(col, 1.0);
}

vec3 postFX(vec2 uv, float blur) {
  vec3 col = vec3(0.0);
  int cnt = 10;
  float fcnt = float(cnt);
  for (int i = 0; i < cnt; ++i) {
    float fi = float(i);
    float coef = fi / fcnt;
    float sz = 1.0 + coef * coef * blur;
    float samplePerTurn = 2.0;
    float an = (fi / (fcnt / samplePerTurn)) * PI;
    vec2 p = uv - vec2(sin(an), cos(an)) * an * blur * 0.1;
    col += final(p * resolution.xy).xyz;
  }
  return col / fcnt;
}

void main() {
  vec2 uv = gl_FragCoord.xy / resolution.xy;
  float sin_time = sin(time);
  float FFT5_pow5 = pow(FFT(5.0), 5.0);
  vec3 col = final(gl_FragCoord.xy).xyz;
  col = postFX(uv, mix(0.01, 0.05, sin_time * 0.5 + 0.5)) * mix(1.0, 2.0, FFT5_pow5);
  col = pow(col * 1.25, vec3(1.0 + length(uv - 0.5)));
  col *= pow(FFT(0.0), 0.1);
  fragColor = vec4(col, 1.0);
}
