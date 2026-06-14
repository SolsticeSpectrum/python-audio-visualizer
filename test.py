import pygame
from OpenGL.GL import *
import time

def check_vsync_and_timing():
       pygame.init()
       pygame.display.gl_set_attribute(pygame.GL_DOUBLEBUFFER, 1)
       pygame.display.gl_set_attribute(pygame.GL_SWAP_CONTROL, 1)  # Enable vsync
       display = pygame.display.set_mode((800, 600), pygame.OPENGL | pygame.DOUBLEBUF)
       
       clock = pygame.time.Clock()
       start_time = time.time()
       frames = 0
       
       while frames < 600:  # Run for 600 frames
           for event in pygame.event.get():
               if event.type == pygame.QUIT:
                   return
           
           glClear(GL_COLOR_BUFFER_BIT | GL_DEPTH_BUFFER_BIT)
           # Your rendering code here
           
           pygame.display.flip()
           frames += 1
           
           # Print frame time every 60 frames
           if frames % 60 == 0:
               current_time = time.time()
               elapsed = current_time - start_time
               print(f"Frame {frames}: Avg frame time: {elapsed / 60 * 1000:.2f}ms")
               start_time = current_time
           
           clock.tick(60)
       
       pygame.quit()

if __name__ == "__main__":
       check_vsync_and_timing()
