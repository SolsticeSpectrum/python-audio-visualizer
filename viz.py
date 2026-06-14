import numpy as np
import cv2
import pyaudio
import librosa
import threading
import queue

CHUNK = 1024
FORMAT = pyaudio.paFloat32
CHANNELS = 1
RATE = 44100
WINDOW_SIZE = 512

def list_devices():
    p = pyaudio.PyAudio()
    info = p.get_host_api_info_by_index(0)
    devices = info.get('deviceCount')
    
    for i in range(devices):
        if (p.get_device_info_by_host_api_device_index(0, i).get('maxInputChannels')) > 0:
            print(f"Device id {i} - {p.get_device_info_by_host_api_device_index(0, i).get('name')}")
    
    p.terminate()

def select_device():
    list_devices()
    while True:
        try:
            device_id = int(input("Enter ID of the device to use: "))
            return device_id
        except ValueError:
            print("Enter a valid number!")

def callback(data, frame, time, status):
    audio_queue.put(np.frombuffer(data, dtype=np.float32))
    return (None, pyaudio.paContinue)

def texturize():
    global texture
    window = np.blackman(WINDOW_SIZE * 2)
    spectrum = np.zeros(WINDOW_SIZE + 1)

    while True:
        if audio_queue.qsize() > 10:
            audio_queue.queue.clear()
        chunk = audio_queue.get()

        data = np.clip(128 * (1 + chunk[:WINDOW_SIZE]), 0, 255).astype(np.uint8)
        texture[1] = data

        pad = np.pad(chunk, (0, WINDOW_SIZE))[:WINDOW_SIZE * 2] * window
        fft = np.abs(np.fft.rfft(pad))
        db = 20 * np.log10(np.maximum(fft / (WINDOW_SIZE * 2), 1e-6))
        smooth= 0.8 * spectrum + 0.2 * db
        spectrum = smooth
        db_min, db_max = -100, -30
        scale= np.clip(255 * (smooth - db_min) / (db_max - db_min), 0, 255)
        texture[0] = scale[:WINDOW_SIZE].astype(np.uint8)

def main():
    global texture, audio_queue
    texture = np.zeros((2, WINDOW_SIZE), dtype=np.uint8)
    audio_queue = queue.Queue()

    device = select_device()

    p = pyaudio.PyAudio()
    stream = p.open(format=FORMAT,
                    channels=CHANNELS,
                    rate=RATE,
                    input=True,
                    input_device_index=device,
                    frames_per_buffer=CHUNK,
                    stream_callback=callback)

    thread = threading.Thread(target=texturize)
    thread.daemon = True
    thread.start()

    cv2.namedWindow('FFT Visualizer', cv2.WINDOW_NORMAL)
    cv2.resizeWindow('FFT Visualizer', 1024, 512)

    stream.start_stream()

    try:
        while True:
            frame = np.zeros((512, 512, 3), dtype=np.uint8)
            frame[:256, :, 2] = np.repeat(texture[0][np.newaxis, :], 256, axis=0)
            frame[256:, :, 2] = np.repeat(texture[1][np.newaxis, :], 256, axis=0)
            
            cv2.imshow('FFT Visualizer', frame)
            if cv2.waitKey(1) & 0xFF == ord('q'):
                break
    finally:
        stream.stop_stream()
        stream.close()
        p.terminate()
        cv2.destroyAllWindows()

if __name__ == "__main__":
    main()