import sys
import time
import pygame
import audioop
import numpy as np
from glapp.App import *
from OpenGL.GL import *

class Mesh:
    def __init__(self, program_id):
        self.vertices = [
            [-1, -1, 0],
            [-1, 1, 0],
            [1, -1, 0],
            [1, -1, 0],
            [-1, 1, 0],
            [1, 1, 0]
        ]

        self.program_id = program_id
        self.vao_ref = glGenVertexArrays(1)
        glBindVertexArray(self.vao_ref)
        position_ref = glGenBuffers(1)
        position_data = np.array(self.vertices, np.float32)
        position_id = glGetAttribLocation(self.program_id, "pos")
        glBindBuffer(GL_ARRAY_BUFFER, position_ref)
        glVertexAttribPointer(position_id, 3, GL_FLOAT, False, 0, None)
        glEnableVertexAttribArray(position_id)
        glBindBuffer(GL_ARRAY_BUFFER, position_ref)
        glBufferData(GL_ARRAY_BUFFER, position_data.ravel(), GL_STATIC_DRAW)

        self.audio_alpha = 0.92
        self.smoothed_audio_level = 0

    def draw(self):
        data = stream.read(CHUNK)
        audio_level = audioop.rms(data, 2) * 0.00005
        self.smoothed_audio_level = self.audio_alpha * self.smoothed_audio_level + (1 - self.audio_alpha) * audio_level
        self.base_time = pygame.time.get_ticks() * 0.001 + self.smoothed_audio_level
        timer_id = glGetUniformLocation(self.program_id, "time")
        glUniform1f(timer_id, self.base_time)

        mouse_id = glGetUniformLocation(self.program_id, "mouse")
        glUniform2f(mouse_id, pygame.mouse.get_pos()[0], pygame.mouse.get_pos()[1])
        glBindVertexArray(self.vao_ref)
        glDrawArrays(GL_TRIANGLES, 0, len(self.vertices))
