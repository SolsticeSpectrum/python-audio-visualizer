#version 330 core
uniform float time;
uniform vec2 resolution;
uniform sampler2D fft;
out vec4 fragColor;
// credit https://www.shadertoy.com/view/MsdBR8

#define FAR 30.
#define MAX_BOXSIZE 0.4

float getLowPassFilteredFFT(float x) { return texture(fft, vec2(x, 0.25)).r; }

float map(vec3 p) {
  float n = sin(dot(floor(p), vec3(7, 157, 113)));
  vec3 rnd = fract(vec3(2097152, 262144, 32768) * n) * .16 - .08;
  p = fract(p + rnd) - .5;
  float eq = getLowPassFilteredFFT(fract(n));
  float boxsize = 0.1 + min(eq * 0.6, MAX_BOXSIZE - 0.1);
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
  vec2 uv = (gl_FragCoord.xy - resolution.xy * .5) / resolution.y;
  vec3 rd = normalize(vec3(uv, 1.0));
  float cs = cos(time * 0.25), si = sin(time * 0.25);
  rd.xy = mat2(cs, si, -si, cs) * rd.xy;
  rd.xz = mat2(cs, si, -si, cs) * rd.xz;
  vec3 ro = vec3(0., 0., time * 1.5);
  vec3 lp = ro + vec3(0., 1., -.5);
  float t = trace(ro, rd);
  float fog = smoothstep(0., .95, t / FAR);
  ro += rd * t;
  vec3 sn = getNormal(ro);
  vec3 sceneColor = doColor(ro, rd, sn, lp);
  float sh = softShadow(ro, lp, 16.);
  rd = reflect(rd, sn);
  t = traceRef(ro + rd * .01, rd);
  ro += rd * t;
  sn = getNormal(ro);
  sceneColor += doColor(ro, rd, sn, lp) * .35;
  sceneColor *= sh;
  sceneColor = mix(sceneColor, vec3(0), fog);
  fragColor = vec4(sqrt(clamp(sceneColor, 0.0, 1.0)), 1.0);
}