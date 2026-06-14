from OpenGL.GL import *

def create_shader(shader, src):
    shader_id = glCreateShader(shader)
    glShaderSource(shader_id, src)
    glCompileShader(shader_id)
    success = glGetShaderiv(shader_id, GL_COMPILE_STATUS)
    if not success:
        e = glGetShaderInfoLog(shader_id)
        glDeleteShader(shader_id)
        e = "\n" + e.decode("utf-8")
        raise Exception(e)
    return shader_id

def create_app(vert, frag):
    vert_id = create_shader(GL_VERTEX_SHADER, vert)
    frag_id = create_shader(GL_FRAGMENT_SHADER, frag)
    app_id = glCreateProgram()
    glAttachShader(app_id, vert_id)
    glAttachShader(app_id, frag_id)
    glLinkProgram(app_id)
    success = glGetProgramiv(app_id, GL_LINK_STATUS)
    if not success:
        e = glGetProgramInfoLog(app_id)
        raise RuntimeError(e)
    glDeleteShader(vert_id)
    glDeleteShader(frag_id)
    return app_id