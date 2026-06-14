import numpy as np
import pyaudio
from numpy.fft import fft

RATE = 44100
CHUNK = 1024

class AudioProcessor:
    def __init__(self):
        self.p = pyaudio.PyAudio()
        self.stream = self.p.open(
            format=pyaudio.paFloat32,
            channels=1,
            rate=RATE,
            input=True,
            output=False,
            frames_per_buffer=CHUNK)

        self.fft = np.zeros((2, 512), dtype=np.uint8)
        self.prev = np.zeros(1024)
        self.v = np.blackman(CHUNK)
        self.k = 0.8
        self.db_min = -100
        self.db_max = -30

    def get_chunk(self):
        return self.stream.read(CHUNK, exception_on_overflow=False)

    def process_audio(self):
        data = np.frombuffer(self.get_chunk(), dtype=np.float32)

        wave = np.clip(128 * (1 + data), 0, 255)
        self.fft[1] = wave[:512].astype(np.uint8)

        v_data = data * self.v
        spec = np.abs(fft(v_data))[:1024] / CHUNK

        prev = self.k * self.prev + (1 - self.k) * spec
        self.prev = prev

        db = 20 * np.log10(prev + 1e-6)

        s_spec = np.clip(255 / (self.db_max - self.db_min) * (db - self.db_min), 0, 255)

        self.fft[0] = s_spec[:512].astype(np.uint8)

    def get_fft(self):
        return self.fft

    def close(self):
        self.stream.stop_stream()
        self.stream.close()
        self.p.terminate()
