import pygame
import pyaudio
import audioop
import numpy
from pygame.locals import *
from OpenGL.GL import *
from OpenGL.GLU import *
from time import perf_counter
import os

RATE = 44100
BUFFERSIZE = 2**12
CHUNK = 1024

p = pyaudio.PyAudio()
stream = p.open(
    format=pyaudio.paInt16,
    channels=2,
    rate=RATE,
    input=True,
    output=True,
    frames_per_buffer=CHUNK)

class App():
    def __init__(self, screen_posX, screen_posY, screen_width, screen_height):
        os.environ['SDL_VIDEO_WINDOW_P0S'] = "%d, %d" % (screen_posX, screen_posY)
        self.screen_width = screen_width
        self.screen_height = screen_height
        pygame.init()
        pygame.display.gl_set_attribute(pygame.GL_MULTISAMPLEBUFFERS, 1)
        pygame.display.gl_set_attribute(pygame.GL_MULTISAMPLESAMPLES, 4)
        pygame.display.gl_set_attribute(pygame.GL_CONTEXT_PROFILE_MASK, pygame.GL_CONTEXT_PROFILE_CORE)
        pygame.display.gl_set_attribute(pygame.GL_DEPTH_SIZE, 16)
        self.screen = pygame.display.set_mode((screen_width, screen_height), pygame.RESIZABLE, DOUBLEBUF | OPENGL)
        pygame.display.set_caption('ShaderToy Visualizer')
        self.program_id = None
        self.clock = pygame.time.Clock()
        self.swap = pygame.USEREVENT + 1
        pygame.time.set_timer(self.swap, 10000)

    def resize(self, width, height):
        self.screen_width = width
        self.screen_height = height
        glViewport(0, 0, self.screen_width, self.screen_height)
        glMatrixMode(GL_PROJECTION)
        glLoadIdentity()
        gluPerspective(45, (self.screen_width / self.screen_height), 0.1, 50.0)
        glMatrixMode(GL_MODELVIEW)
        glLoadIdentity()

    def mainloop(self):
        done = False
        self.initialize()

        while not done:
            for event in pygame.event.get():
                if event.type == pygame.QUIT:
                    done = True
                elif event.type == VIDEORESIZE:
                    self.resize(event.w, event.h)
                elif event.type == self.swap:
                    self.initialize()

            self.display()
            pygame.display.flip()
            self.clock.tick(60)
        pygame.quit()
