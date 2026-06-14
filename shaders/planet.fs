#version 330 core
uniform float time;
uniform vec2 resolution;
uniform sampler2D fft;
out vec4 fragColor;
// credit: https://www.shadertoy.com/view/ftV3zK

#define FFT(a) (texture(fft, vec2(a, 0.)).x - .25)
#define sat(a) clamp(a, 0., 1.)
#define PI 3.141592653

mat2 r2d(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

vec2 _min(vec2 a, vec2 b) { return (a.x < b.x) ? a : b; }

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float seed;
float rand() {
  seed++;
  return hash11(seed);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  float a = hash11(dot(i, vec2(1.0, 113.0)));
  float b = hash11(dot(i + vec2(1.0, 0.0), vec2(1.0, 113.0)));
  float c = hash11(dot(i + vec2(0.0, 1.0), vec2(1.0, 113.0)));
  float d = hash11(dot(i + vec2(1.0, 1.0), vec2(1.0, 113.0)));
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(a, b, u.x) + (c - a) * u.y * (1.0 - u.x) + (d - b) * u.x * u.y;
}

float swirlNoise(vec2 p) {
  float n = noise(p);
  float angle = n * 2.0 * PI;
  float strength = 0.4;
  mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
  vec2 q = p + strength * rot * vec2(cos(angle), sin(angle));
  return noise(q);
}

float fBm(vec2 p) {
  float f = 0.0;
  float a = 0.5;
  for (int i = 0; i < 5; i++) {
    f += a * swirlNoise(p);
    p *= 2.0;
    a *= 0.5;
  }
  return f;
}

vec2 map(vec3 p) {
  vec2 acc = vec2(10000., -1.);
  acc = _min(acc, vec2(-p.y, 0.));
  return acc;
}

vec3 getEnv(vec3 rd) {
  rd.xy *= r2d(.5);
  vec2 uv = vec2(atan(rd.z, rd.x) / PI, (acos(rd.y) / PI - .5) * 2.);
  float gradf = 3.;
  vec3 up = mix(vec3(0.161, 0.055, 0.239), vec3(0.639, 0.059, 0.341),
                sat(uv.y * gradf));
  vec3 low = mix(vec3(0.161, 0.055, 0.239), vec3(0.157, 0.345, 0.337),
                 sat(-uv.y * gradf));
  vec3 back = mix(low, up, float(uv.y > 0. ? low : up));
  float stars = pow(noise(uv * 1000.), 20.);
  uv.x *= 1.75;
  float an = atan(uv.y, uv.x);
  back += (.35 * vec3(0.945, 0.220, 0.310) * sat(sin(an * 12.) + .8)) *
              (1. - sat(length(uv * 2.))) +
          .5 * vec3(0.945, 0.263, 0.216) * sat(sin(an * 7. + 1.) + .7) *
              (1. - sat(length(uv * 1.5))) +
          .5 * vec3(1.000, 0.533, 0.502) * sat(sin(an * 5.) + .5) *
              (1. - sat(length(uv * 1.)));
  float rep = 0.05;
  vec2 uv2 = uv - vec2(0., 0.05);
  uv2 *= 1.5;
  float id = floor((uv2.x + rep * .5) / rep);
  uv2.x = mod(uv2.x + rep * .5, rep) - rep * .5;
  float height = pow(FFT(abs(id * .01)), 1.) * .8;
  float shape = max(abs(uv2.y) - height, abs(uv2.x) - 0.001);
  vec3 rgbs = mix(vec3(0.208, 0.675, 0.431) * 0.,
                  vec3(0.180 + sin(id + time) * .5 + .5, 0.820,
                       0.659 + sin(-id + time) * .5 + .5),
                  sat((abs(uv2.y)) * 10.));
  back += rgbs * (1. - sat(shape * 400.)) * (1. - sat(abs(uv.x * 2.) - .5));
  float psz = .3;
  float planet = length(uv) - psz;
  vec3 col = back + stars * vec3(0.580, 0.804, 0.820) * .5;
  float mountainNoise = fBm(uv * 30. * length(uv));
  vec3 planetrgb =
      vec3(0.161, 0.055, 0.239) * .75 +
      vec3(0.961, 0.000, 0.192) * pow(mountainNoise, 2.) * sat(uv.y * 5.);
  planetrgb += vec3(1.000, 0.173, 0.078) *
               (1. - sat((abs(planet) - .001) * 50.)) * sat(uv.y * 5.);
  col = mix(col, planetrgb, 1. - sat(planet * 400.));
  col += .5 * vec3(1.000, 0.173, 0.078) *
         (1. - sat((abs(planet) - .01) * 20.)) * sat(uv.y * 5.);
  col += vec3(1.000, 0.314, 0.141) * (1. - sat(planet * 100.)) * .15;
  col += .25 * rgbs * (1. - sat(shape * 10.)) *
         (1. - sat(abs(uv.x * 2.) - .5)) * sat(planet * 10.);
  return col;
}

float _cube(vec3 p, vec3 s) {
  vec3 l = abs(p) - s;
  return max(l.x, max(l.y, l.z));
}

vec3 getCam(vec3 rd, vec2 uv) {
  vec3 r = normalize(cross(rd, vec3(0., 1., 0.)));
  vec3 u = normalize(cross(rd, r));
  return normalize(rd + (r * uv.x + u * uv.y) * 5.);
}

vec3 getNorm(vec3 p, float d) {
  vec2 e = vec2(0.001, 0.);
  return normalize(vec3(d) -
                   vec3(map(p - e.xyy).x, map(p - e.yxy).x, map(p - e.yyx).x));
}

vec3 trace(vec3 ro, vec3 rd, int steps) {
  vec3 p = ro;
  for (int i = 0; i < steps; ++i) {
    vec2 res = map(p);
    if (res.x < 0.001)
      return vec3(res.x, distance(p, ro), res.y);
    p += rd * res.x;
  }
  return vec3(-1.);
}

vec3 getMat(vec3 res, vec3 rd, vec3 p, vec3 n) { return vec3(.1); }

vec3 rdr(vec2 uv) {
  vec3 col = vec3(0.);
  float t = 4.68;
  vec3 ro = vec3(sin(t) * 5., -1.5 + sin(time * .25) * .2,
                 cos(t) * 5. + sin(time * .25));
  vec3 ta = vec3(0., -2., 0.);
  vec3 rd = normalize(ta - ro);
  rd = getCam(rd, uv);
  float d = 100.;
  vec3 res = trace(ro, rd, 128);
  if (res.y > 0.) {
    d = res.y;
    vec3 p = ro + rd * res.y;
    vec3 n = getNorm(p, res.x);
    col = getMat(res, rd, p, n);
    float move = p.x + time;
    float river = (abs(p.z - sin(move * 1.) * .5 - sin(move * .5) * 2.) - 1.5);
    float spec = mix(.25, 1., 1. - sat(river * 400.));
    float gloss = mix(.5, .05, 1. - sat(river * 400.));
    vec3 refl =
        normalize(reflect(rd, n) + gloss * (vec3(rand(), rand(), rand()) - .5));
    vec3 resrefl = trace(p + n * 0.01, refl, 256);
    vec3 reflec = vec3(0.);
    float gridrep = 1.;
    vec2 griduv = vec2(move, p.z);
    griduv = mod(griduv + gridrep * .5, gridrep) - gridrep * .5;
    float gridth = .001;
    float grid = min(abs(griduv.x) - gridth, abs(griduv.y) - gridth);
    col += sat(river * 400.) * vec3(0.220, 0.800, 0.412) *
           (1. - sat(grid * 40.)) * (1. - sat(res.y / 10.));
    if (resrefl.y > 0.) {
      vec3 prefl = p + refl * resrefl.y;
      vec3 nrefl = getNorm(prefl, resrefl.x);
      reflec = getMat(resrefl, refl, prefl, nrefl);
    } else
      reflec = getEnv(refl);
    col += reflec * spec;
  } else
    col = getEnv(rd);
  col += vec3(0.816, 0.541, 1.000) * (1. - sat(exp(-d * 0.2 + .5))) *
         sat(rd.y * 1. + .5);
  col += vec3(1.000, 0.314, 0.141) * (1. - sat(exp(-d * 0.2 + 1.5))) *
         sat(rd.y * 3. + .5);
  col += vec3(0.302, 0.698, 1.000) *
         pow(1. - sat(abs((rd.y - .05) * 15.)), 2.) * (1. - sat(abs(rd.z)));
  return col;
}

void main() {
  vec2 uv = (gl_FragCoord.xy.xy - .5 * resolution.xyx.xy) / resolution.xyx.xx;
  seed = noise(uv * 1000.0);
  seed += fract(time);
  vec3 col = rdr(uv);
  col *= 1. - sat(length(uv * 1.5));
  col = pow(col, vec3(1.2));
  col = pow(col, vec3(1.3));
  col += pow(col, vec3(0.9)) * 0.35;
  fragColor = vec4(col, 1.0);
}