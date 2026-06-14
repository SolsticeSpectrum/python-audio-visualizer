import pygame
from pygame.locals import *
from OpenGL.GL import *
from OpenGL.GLU import *
import os
import numpy as np
import audioop
from audio import AudioProcessor

class App:
    def __init__(self, x, y, w, h):
        os.environ['SDL_VIDEO_WINDOW_POS'] = "%d, %d" % (x, y)
        self.w = w
        self.h = h
        pygame.init()
        pygame.display.gl_set_attribute(pygame.GL_MULTISAMPLEBUFFERS, 1)
        pygame.display.gl_set_attribute(pygame.GL_MULTISAMPLESAMPLES, 4)
        pygame.display.gl_set_attribute(pygame.GL_CONTEXT_PROFILE_MASK, pygame.GL_CONTEXT_PROFILE_CORE)
        pygame.display.gl_set_attribute(pygame.GL_DEPTH_SIZE, 16)
        self.screen = pygame.display.set_mode((w, h), pygame.RESIZABLE | DOUBLEBUF | OPENGL)
        pygame.display.set_caption('ShaderToy Visualizer')
        self.app_id = None
        self.clock = pygame.time.Clock()
        self.swap = pygame.USEREVENT + 1
        pygame.time.set_timer(self.swap, 10000)

        self.ap = AudioProcessor()
        self.fft = None

        self.alpha = 0.92
        self.s_level = 0

    def resize(self, w, h):
        self.w = w
        self.h = h
        glViewport(0, 0, self.w, self.h)
        glMatrixMode(GL_PROJECTION)
        glLoadIdentity()
        gluPerspective(45, (self.w / self.h), 0.1, 50.0)
        glMatrixMode(GL_MODELVIEW)
        glLoadIdentity()

    def init(self):
        self.fft = glGenTextures(1)
        glBindTexture(GL_TEXTURE_2D, self.fft)
        glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MIN_FILTER, GL_NEAREST)
        glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MAG_FILTER, GL_NEAREST)
        glTexImage2D(GL_TEXTURE_2D, 0, GL_R8, 512, 2, 0, GL_RED, GL_UNSIGNED_BYTE, self.ap.get_fft())

    def display(self):
        glClear(GL_COLOR_BUFFER_BIT | GL_DEPTH_BUFFER_BIT)
        glUseProgram(self.app_id)

        glActiveTexture(GL_TEXTURE0)
        glBindTexture(GL_TEXTURE_2D, self.fft)
        self.ap.process_audio()
        glTexSubImage2D(GL_TEXTURE_2D, 0, 0, 0, 512, 2, GL_RED, GL_UNSIGNED_BYTE, self.ap.get_fft())
        glUniform1i(glGetUniformLocation(self.app_id, "fft"), 0)

        u_time = pygame.time.get_ticks() * 0.001
        glUniform1f(glGetUniformLocation(self.app_id, "time"), u_time)

        res_id = glGetUniformLocation(self.app_id, "resolution")
        glUniform2f(res_id, self.w, self.h)

        mouse_id = glGetUniformLocation(self.app_id, "mouse")
        glUniform2f(mouse_id, pygame.mouse.get_pos()[0], pygame.mouse.get_pos()[1])

    def mainloop(self):
        done = False
        self.init()

        while not done:
            for event in pygame.event.get():
                if event.type == pygame.QUIT:
                    done = True
                elif event.type == VIDEORESIZE:
                    self.resize(event.w, event.h)
                elif event.type == self.swap:
                    self.init()

            self.display()
            pygame.display.flip()
            self.clock.tick(60)

        self.ap.close()
        pygame.quit()

class Mesh:
    def __init__(self, app_id):
        self.vert = [
            [-1, -1, 0],
            [-1, 1, 0],
            [1, -1, 0],
            [1, -1, 0],
            [-1, 1, 0],
            [1, 1, 0]
        ]

        self.app_id = app_id
        self.vao_ref = glGenVertexArrays(1)
        glBindVertexArray(self.vao_ref)
        pos_ref = glGenBuffers(1)
        pos_data = np.array(self.vert, np.float32)
        pos_id = glGetAttribLocation(self.app_id, "pos")
        glBindBuffer(GL_ARRAY_BUFFER, pos_ref)
        glVertexAttribPointer(pos_id, 3, GL_FLOAT, False, 0, None)
        glEnableVertexAttribArray(pos_id)
        glBindBuffer(GL_ARRAY_BUFFER, pos_ref)
        glBufferData(GL_ARRAY_BUFFER, pos_data.ravel(), GL_STATIC_DRAW)

    def draw(self):
        glBindVertexArray(self.vao_ref)
        glDrawArrays(GL_TRIANGLES, 0, len(self.vert))
