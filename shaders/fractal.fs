#version 330 core
uniform float time;
uniform vec2 resolution;
uniform sampler2D fft;
out vec4 O;
// credit: https://www.shadertoy.com/view/XcBcR3

#define R(p, a, r) mix(a *dot(p, a), p, cos(r)) + sin(r) * cross(p, a)
#define H(h) (cos((h) * 6.3 + vec3(0, 23, 21)) * .5 + .5)

vec3 pow3(vec3 x, int y) {
  while (y > 0) {
    x *= x;
    y = y - 1;
  }
  return x;
}

float get_fft(float x) { return texelFetch(fft, ivec2(128. * x, 0), 0).x; }

void main() {
  O = vec4(0);
  float bass = texelFetch(fft, ivec2(1, 0), 0).x;
  bass = clamp((bass - 0.5) * 2.0, 0.0, 1.0);
  vec3 p = vec3(0), r = resolution.xyx,
       d = normalize(
           vec3((bass * 2. + gl_FragCoord.xy.xy - .5 * r.xy) / r.y, 1));
  for (float i = 0., g = 0., e, s; ++i < 99.;
       O.rgb += mix(vec3(1), H(log(s)), .7) * .08 * exp(-i * i * e)) {
    p = g * d;
    p.z -= .6;
    p = R(p, normalize(vec3(1, 2, 3)), time * .3);
    s = 4.;
    for (int j = 0; j++ < 8;) {
      p = abs(p), p = p.x < p.y ? p.zxy : p.zyx,
      s *= e = 1.8 / min(dot(p, p), 1.3),
      p = p * e - vec3(12, 3, 3) + 2. * get_fft((e) / 99.);
    }
    g += e = length(p.xz) / s;
  }
  O = vec4(pow3(O.rgb, 2), 1.);
}