#version 330 core
uniform float time;
uniform vec2 resolution;
out vec4 O;
void main()
{
    vec2 R = resolution.xyx.xy;
    vec2 U = gl_FragCoord.xy.xy;
    U *= 7./R;
    O-=O;
    for(float i=-60.,a,z = 3.+sin(time/2.); i++ < 9.;
        O += ( mod(i,2.)* ( .7 - .3*sin(a) ) - O ) 
            * smoothstep(0.,15./R.y, 4./z*cos(a) -i/6. - U.y ))
        a = z*.5* ( U.x - sin( i/6. + time ) );
}