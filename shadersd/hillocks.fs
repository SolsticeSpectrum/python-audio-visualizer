#version 330 core
uniform float time;
uniform vec2 mouse;
uniform vec2 resolution;
out vec4 fo;
// hash without sine: https://www.shadertoy.com/view/4djSRW
vec3 hash32(vec2 p) {
	vec3 p3 = fract(vec3(p.xyx) * vec3(443.8975, 397.2973, 491.1871));
    p3 += dot(p3, p3.yxz+19.19);
    return fract(vec3((p3.x+p3.y)*p3.z, (p3.x+p3.z)*p3.y, (p3.y+p3.z)*p3.x));
}

// for the hill shapes
float Fractal(vec2 p, vec2 off, float l, float L) {
    // 'unroll' p horizontally (complex exp)
    p = vec2(exp(-p.y)*cos(p.x), exp(-p.y)*sin(p.x));// + vec2(.1*sin(.2*time), .1*cos(.2*time));
    
    // a bit of complex sine for variation
    p *= .831;
    p = .05 + vec2(sin(p.x)*cosh(p.y), cos(p.x)*sinh(p.y));
    
    // iterate
    for(int i=0; i<6; i++) {
        // standard Julia
        p = vec2(p.x*p.x-p.y*p.y, 2.*p.x*p.y) - off;
        
        // pinned inversion
        p = p / dot(p, p) + vec2(-.000085, 0.);
        p = p / dot(p, p);
    }

    return length(p) + p.x / 1.05; // + p.y * .25;
}

void main() {
	vec2 res = resolution.xyx.xy;
	vec2 p = (gl_FragCoord.xy-res/2.) / res.y;
	float t = .5 * time;
    
    // shift everything down a tad
    p.y += .1;
    
	// original p
    vec2 op = p;
    
    // shift camera
    vec2 offs =
        vec2(.33 * t, .3+.2*sin(.178*t)) // scrolling
        + (mouse.xy-res/2.) / res.y * float(mouse.y>0.); // panning
    
    // sun pos
    vec2 spos = vec2(.6, 0.) - p;
    
    // background
    vec3 bg =
        mix(
            // sun
            vec3(1.7, 1.3, 1.),
            // fog & sky
            mix(
                vec3(1.),
                vec3(.3, .5, 1.),
                clamp(p.y+.4, 0., 1.)
            ),
            // sun shape and position
            .3 + .5 * length(p-spos)
        );
    
    // initial color
    vec3 col = bg;
    
    // number of layers
    const float L = 9.;
    
    // hill layers
    for(float l=1.; l<L; l++) {
        // original p
        p = op;
        
        // scale layer
        p /= pow(2., l) / 10. / L;
    
        // scrolling and panning
        p += offs;
        
        // move horizontally at each layer
        p.x += 1.7 * l;
        
        // hill shape
        vec2 fo = vec2(1., fract(-l*.25));
        float fr = clamp(-2.+.005*Fractal(p, fo, l, L), 0., 1.);
        
        // hill shading
        float fr2 = clamp(-2.+.005*Fractal(p+.02*spos, fo, l, L), 0., 1.);
    
        // mix col with bg & previous layers
        col =
            mix(
                col,
                // mix bg with hill color
                mix(
                    bg,
                    // mix in ground fog 
                    mix(
                        bg, // fog color
                        vec3(.1, .5, .1) - .4 * fr2 + .1, // hill color
                        clamp((p.y+4.)/4., 0., 1.)
                    ),
                    (l-.5)/L
                    //1.-exp(-(l-.5)/L)
                ),
                min(1., fr/.1)
            );
            
        // general movement of motes
        p += t * vec2(.5, .15);
        
        // scrolling and panning / 2.0 (makes them appear to exist between hill layers when mousing)
        p += .5 * offs;
        
        // hash for motes
        vec3 rnd = hash32(floor(p));
        
        // set mote size
        rnd.z = mix(.02, .25, rnd.z);
        
        // set mote position within its cell
        rnd.xy =
            .5 + (.5-rnd.z) * vec2(
                cos(.9*t+7.*rnd.x),
                sin(.7*t+5.*rnd.y)
            );
        
        // mix col with motes
        col =
            mix(
                col,
                mix(
                    bg,
                    // mote color and shading
                    //vec3(.8, 1., .7) - .65 * smoothstep(0., 1., 1.-length(fract(p+.2*rnd.z)-rnd.xy)/rnd.z),
                    vec3(1.5, 1.3, .9) - .65 * smoothstep(0., 1., 1.-length(fract(p+.33*spos*rnd.z)-rnd.xy)/rnd.z),
                    l/L
                ),
                min(1., rnd.z * 4. * smoothstep(0., 1., 1.-length(fract(p)-rnd.xy)/rnd.z))
            );
    }
    
	fo = vec4(col, 1.);
}