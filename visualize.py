from glapp.App import *
from glapp.Utils import *
from glapp.Mesh import *
from PIL import Image
import os

class ShadertoyVisualizer(App):
    def __init__(self):
        super().__init__(1050, 800, 1050, 800)
        self.program_id = None
        self.shader_index = 0
        self.shader_list = sorted([file for file in os.listdir("shaders") if file.endswith('.fs')])

    def initialize(self):
        if self.program_id is not None:
            self.program_id = None
            self.screen_plane = None

        with open("shaders/vert.vs", 'r') as vert_file:
            vertex_shader_code = vert_file.read()
        with open(os.path.join("shaders", self.shader_list[self.shader_index]), 'r') as frag_file:
            fragment_shader_code = frag_file.read()

        self.program_id = create_program(vertex_shader_code, fragment_shader_code)
        self.screen_plane = Mesh(self.program_id)
        self.shader_index = (self.shader_index + 1) % len(self.shader_list)

    def display(self):
        glClear(GL_COLOR_BUFFER_BIT | GL_DEPTH_BUFFER_BIT)
        glUseProgram(self.program_id)
        res_id = glGetUniformLocation(self.program_id, "resolution")
        glUniform2f(res_id, self.screen_width, self.screen_height)
        #glUniform1i(glGetUniformLocation(self.program_id, "image"), 0)
        self.screen_plane.draw()

ShadertoyVisualizer().mainloop()
