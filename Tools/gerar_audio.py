"""Gera os sons originais do SpaceDefender com a biblioteca padrão do Python."""
from array import array
from math import exp, pi, sin
from pathlib import Path
import random
import wave

RATE = 24000
TAU = 2 * pi
OUT = Path(__file__).resolve().parents[1] / "Assets/SpaceDefender/Audio"


def wav(name, samples):
    data = array("h", (round(max(-1, min(1, x)) * 32767) for x in samples))
    with wave.open(str(OUT / f"{name}.wav"), "wb") as file:
        file.setparams((1, 2, RATE, 0, "NONE", "not compressed"))
        file.writeframes(data.tobytes())


def glide(name, duration, start, end, noise=0):
    randomizer = random.Random(125)
    samples = []
    for i in range(round(duration * RATE)):
        t = i / RATE
        phase = TAU * (start * t + (end - start) * t * t / (2 * duration))
        envelope = min(1, t / .009) * (1 - t / duration) ** 1.8
        tone = .66 * sin(phase) + .18 * sin(2 * phase)
        samples.append(envelope * (tone + noise * randomizer.uniform(-1, 1)))
    wav(name, samples)


def signal(name, notes, spacing, duration):
    samples = [0.0] * round((len(notes) * spacing + duration) * RATE)
    for step, hz in enumerate(notes):
        offset = round(step * spacing * RATE)
        for i in range(round(duration * RATE)):
            t = i / RATE
            envelope = min(1, t / .012) * (1 - t / duration) ** 2.4
            samples[offset + i] += .43 * envelope * (sin(TAU * hz * t) + .21 * sin(TAU * hz * 2 * t))
    wav(name, samples)


def orbit():
    beat = .6
    roots = (45, 41, 48, 43)
    melody = ((69, 72, 76, 74), (65, 69, 72, 69), (67, 72, 76, 79), (67, 71, 74, 71))
    samples = [0.] * round(32 * beat * RATE)

    def note(midi, begin, duration, volume, pad=False):
        hz = 440 * 2 ** ((midi - 69) / 12)
        offset = round(begin * RATE)
        for i in range(round(duration * RATE)):
            t = i / RATE
            envelope = min(1, t / (.5 if pad else .018)) * (1 - t / duration) ** (1.3 if pad else 2.5)
            phase = TAU * hz * t
            value = sin(phase) + .19 * sin(phase * 2.003) + .07 * sin(phase * 3)
            samples[(i + offset) % len(samples)] += volume * envelope * value

    for bar in range(8):
        root = roots[bar % 4]
        begin = bar * 4 * beat
        for interval in (0, 7, 12):
            note(root + interval, begin, 3.8 * beat, .14, True)
        for action in range(4):
            note(root - 12, begin + action * beat, .52, .17)
            pitch = melody[bar % 4][(action + bar // 4) % 4]
            note(pitch, begin + action * beat + .29, .62, .12)
            note(pitch, begin + action * beat + .51, .54, .038)

    wav("orbita", samples)


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    glide("pulo", .22, 320, 760)
    glide("dano", .40, 220, 64, .38)
    glide("robo", .41, 415, 105, .32)
    signal("derrota", (1140, 680, 390), .064, .22)
    signal("coleta", (660, 990, 1320), .055, .16)
    signal("bloqueio", (262, 196), .12, .2)
    signal("saida", (392, 523, 659, 784), .099, .30)
    orbit()
