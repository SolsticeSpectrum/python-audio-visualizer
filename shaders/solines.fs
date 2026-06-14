#version 330 core
uniform float time;
uniform vec2 resolution;
uniform sampler2D fft;
out vec4 fragColor;
// credit: https://www.shadertoy.com/view/MtBGRt

#define FAR 30.
#define SOUND_MULTIPLIER 1.0

float hash(vec2 p) {
  p = 50.0 * fract(p * 0.3183099 + vec2(0.71, 0.113));
  return -1.0 + 2.0 * fract(p.x * p.y * (p.x + p.y));
}

vec4 blueNoise(vec2 uv) {
  vec2 i = floor(uv);
  vec2 f = fract(uv);
  float a = hash(i);
  float b = hash(i + vec2(1.0, 0.0));
  float c = hash(i + vec2(0.0, 1.0));
  float d = hash(i + vec2(1.0, 1.0));
  vec2 u = f * f * (3.0 - 2.0 * f);
  float noise =
      mix(a, b, u.x) + (c - a) * u.y * (1.0 - u.x) + (d - b) * u.x * u.y;
  return vec4(0.5 + 0.5 * noise);
}

float getLowPassFilteredFFT(float x) { return texture(fft, vec2(x, 0.25)).r; }

float map(vec3 p) {
  float n = sin(dot(floor(p), vec3(7, 157, 113)));
  vec3 rnd = fract(vec3(2097152, 262144, 32768) * n) * .16 - .08;
  p = fract(p + rnd) - .5;
  float eq = getLowPassFilteredFFT(fract(n));
  float boxsize = 0.1 + eq * 0.6;
  p = abs(p);
  return max(p.x, max(p.y, p.z)) - boxsize + dot(p, p) * .5;
}

float trace(vec3 ro, vec3 rd) {
  float t = 0., d;
  for (int i = 0; i < 96; i++) {
    d = map(ro + rd * t);
    if (abs(d) < .002 || t > FAR)
      break;
    t += d * .75;
  }
  return t;
}

float traceRef(vec3 ro, vec3 rd) {
  float t = 0., d;
  for (int i = 0; i < 48; i++) {
    d = map(ro + rd * t);
    if (abs(d) < .0025 || t > FAR)
      break;
    t += d;
  }
  return t;
}

float softShadow(vec3 ro, vec3 lp, float k) {
  const int maxIterationsShad = 24;
  vec3 rd = (lp - ro);
  float shade = 1.;
  float dist = .005;
  float end = max(length(rd), 0.001);
  float stepDist = end / float(maxIterationsShad);
  rd /= end;
  for (int i = 0; i < maxIterationsShad; i++) {
    float h = map(ro + rd * dist);
    shade = min(shade, smoothstep(0.0, 1.0, k * h / dist));
    dist += clamp(h, .02, .2);
    if (h < 0.0 || dist > end)
      break;
  }
  return min(max(shade, 0.) + 0.25, 1.0);
}

vec3 getNormal(in vec3 p) {
  vec2 e = vec2(0.0035, -0.0035);
  return normalize(e.xyy * map(p + e.xyy) + e.yyx * map(p + e.yyx) +
                   e.yxy * map(p + e.yxy) + e.xxx * map(p + e.xxx));
}

vec3 getObjectColor(vec3 p) {
  vec3 col = vec3(1);
  if (fract(dot(floor(p), vec3(.5))) > 0.001)
    col = vec3(0.6, 0.3, 1.0);
  return col;
}

vec3 doColor(in vec3 sp, in vec3 rd, in vec3 sn, in vec3 lp) {
  vec3 ld = lp - sp;
  float lDist = max(length(ld), 0.001);
  ld /= lDist;
  float atten = 1. / (1.0 + lDist * 0.2 + lDist * lDist * 0.1);
  float diff = max(dot(sn, ld), 0.);
  float spec = pow(max(dot(reflect(-ld, sn), -rd), 0.0), 8.0);
  vec3 objCol = getObjectColor(sp);
  vec3 sceneCol =
      (objCol * (diff + 0.15) + vec3(1., .6, .2) * spec * 2.) * atten;
  return sceneCol;
}

void main() {
  vec2 uv = (gl_FragCoord.xy.xy / resolution.xyx.xy);
  uv -= vec2(0.5);
  uv.x *= resolution.xyx.x / resolution.xyx.y;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  const float it = 5.0;
  float c = 0.0;
  for (float i = 0.0; i < it; i += 1.0) {
    float i01 = i / it;
    float rnd = blueNoise(vec2(i01 * 1024.0, 0.0)).x;
    float react = SOUND_MULTIPLIER * texture(fft, vec2(i01, 0.0)).x;
    float c1 = (uv.x + 1.1 + react) * 0.004 *
               abs(1.0 / sin((uv.y + 0.25) +
                             sin(uv.x * 4.0 * rnd + rnd * 7.0 + time * 0.75) *
                                 (0.01 + 0.15 * react)));
    c = clamp(c + c1, 0.0, 1.0);
  }
  float s = 0.0;
  const float it2 = 20.0;
  for (float i = 0.0; i < it2; i += 1.0) {
    float i01 = i / it2;
    float react = SOUND_MULTIPLIER * texture(fft, vec2(i01, 0.0)).x;
    vec2 rnd = blueNoise(vec2(i01 * 1024.0, 0.0)).xy;
    vec2 rnd2 = rnd - 0.5;
    rnd2 =
        vec2(0.85 * sin(rnd2.x * 200.0 + rnd2.y * time * 0.1),
             -0.1 - 0.15 * sin(rnd2.x * rnd2.x * 200.0 + time * rnd2.x * 0.25));
    float r1 = 1.0 - length(uv - rnd2);
    float rad = (1.0 - clamp(0.03 * rnd.y + react * 0.05, 0.0, 1.0));
    r1 = smoothstep(rad, rad + 0.015, r1);
    s += r1;
  }
  vec3 bg = mix(vec3(0.93, 0.71, 0.62), vec3(0.9, 0.44, 0.44), r);
  bg = mix(bg, vec3(0.9, 0.91, 0.62), c);
  bg = mix(bg, vec3(0.9, 0.91, 0.82), s);
  fragColor = vec4(bg, 1.0);
}