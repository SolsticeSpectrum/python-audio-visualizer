import os
from glapp import App, Mesh
from utils import create_app

class ShadertoyVisualizer(App):
    def __init__(self):
        super().__init__(1050, 800, 1050, 800)
        self.app_id = None
        self.index = 0
        self.list = sorted([file for file in os.listdir("shaders") if file.endswith('.fs')])
        self.plane = None

    def init(self):
        super().init()

        #if self.app_id is not None:
        #    glDeleteProgram(self.app_id)

        with open("shaders/vert.vs", 'r') as vert_file:
            vert = vert_file.read()
        with open(os.path.join("shaders", self.list[self.index]), 'r') as frag_file:
            frag = frag_file.read()

        self.app_id = create_app(vert, frag)
        self.plane = Mesh(self.app_id)
        self.index = (self.index + 1) % len(self.list)

    def display(self):
        super().display()
        self.plane.draw()

if __name__ == "__main__":
    ShadertoyVisualizer().mainloop()
