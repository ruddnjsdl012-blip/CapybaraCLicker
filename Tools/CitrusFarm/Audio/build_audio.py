"""귤 왕국의 배경 음악과 효과음을 합성해 Assets/05_Audio/CitrusFarm에 저장한다.

실행: uv run --no-project --with numpy --with soundfile python Tools/CitrusFarm/Audio/build_audio.py
"""

from pathlib import Path

import numpy as np
import soundfile

RATE = 44100
OUTPUT = Path(__file__).resolve().parents[3] / "Assets" / "05_Audio" / "CitrusFarm"
NOTES = {"C": 0, "C#": 1, "D": 2, "Eb": 3, "E": 4, "F": 5, "F#": 6, "G": 7, "Ab": 8, "A": 9, "Bb": 10, "B": 11}
RNG = np.random.default_rng(3)


def frequency(name):
    # "C5" 같은 음 이름을 진동수로 바꾼다
    return 440 * 2 ** ((NOTES[name[:-1]] + (int(name[-1]) - 4) * 12 - 9) / 12)


def timeline(seconds):
    return np.arange(int(RATE * seconds)) / RATE


def fade(signal, attack=0.004, release=0.03):
    # 시작과 끝의 딱 소리를 없앤다
    a, r = max(1, int(RATE * attack)), max(1, int(RATE * release))
    signal[:a] *= np.linspace(0, 1, a)
    signal[-r:] *= np.linspace(1, 0, r)
    return signal


def marimba(freq, seconds=0.9, gain=1.0):
    t = timeline(seconds)
    tone = np.sin(2 * np.pi * freq * t) * np.exp(-t * 5.5)
    tone += 0.35 * np.sin(2 * np.pi * freq * 4 * t) * np.exp(-t * 16)
    tone += 0.12 * np.sin(2 * np.pi * freq * 9.2 * t) * np.exp(-t * 34)
    return fade(tone * gain)


def bell(freq, seconds=1.4, gain=1.0):
    t = timeline(seconds)
    tone = sum(a * np.sin(2 * np.pi * freq * k * t) * np.exp(-t * d) for k, a, d in ((1, 1, 3), (2.0, 0.45, 4.5), (3.01, 0.25, 7), (5.4, 0.1, 12)))
    return fade(tone * gain * 0.7)


def ukulele(freq, seconds=0.8, gain=1.0):
    t = timeline(seconds)
    tone = sum(np.sin(2 * np.pi * freq * k * t) * np.exp(-t * (4 + k * 2.2)) / k for k in range(1, 7))
    return fade(tone * gain * 0.6)


def bass(freq, seconds=0.5, gain=1.0):
    t = timeline(seconds)
    return fade((np.sin(2 * np.pi * freq * t) + 0.25 * np.sin(4 * np.pi * freq * t)) * np.exp(-t * 4.2) * gain)


def pad(freqs, seconds, gain=1.0):
    t = timeline(seconds)
    tone = sum(np.sin(2 * np.pi * f * (1 + d) * t + i) for i, f in enumerate(freqs) for d in (-0.0018, 0.0018))
    return fade(tone * gain / (len(freqs) * 2), min(0.5, seconds * 0.3), min(0.5, seconds * 0.3))


def noise(seconds, low, high):
    # 정해진 높이의 소리만 남긴 잡음
    size = int(RATE * seconds)
    spectrum = np.fft.rfft(RNG.standard_normal(size))
    freqs = np.fft.rfftfreq(size, 1 / RATE)
    spectrum[(freqs < low) | (freqs > high)] = 0
    signal = np.fft.irfft(spectrum, size)
    return signal / (np.abs(signal).max() + 1e-9)


def shaker(gain=1.0):
    t = timeline(0.07)
    return noise(0.07, 5000, 12000) * np.exp(-t * 60) * gain


def kick(gain=1.0):
    t = timeline(0.22)
    return fade(np.sin(2 * np.pi * (95 * t - 130 * t**2)) * np.exp(-t * 17) * gain)


def mix(events, seconds, loop=False):
    # (시각, 소리)를 한 줄에 더한다. 반복 음악은 끝에 남은 울림을 앞으로 돌려 이음매를 없앤다
    size = int(RATE * seconds)
    longest = max(int(at * RATE) + len(sound) for at, sound in events)
    buffer = np.zeros(max(size, longest))
    for at, sound in events:
        start = int(at * RATE)
        buffer[start:start + len(sound)] += sound
    if loop:
        tail = buffer[size:]
        buffer = buffer[:size]
        buffer[:len(tail)] += tail[:size]
        return buffer
    return buffer


def save(name, signal, peak):
    OUTPUT.mkdir(parents=True, exist_ok=True)
    signal = np.tanh(signal / np.abs(signal).max() * 1.15) / np.tanh(1.15) * peak
    # soundfile이 한 번에 크게 쓰면 OGG 변환기가 넘칠 수 있어 나눠 쓴다
    with soundfile.SoundFile(OUTPUT / f"{name}.ogg", "w", RATE, 1, format="OGG", subtype="VORBIS") as file:
        for start in range(0, len(signal), RATE):
            file.write(signal[start:start + RATE].astype(np.float32))


CHORDS = {
    "C": ["C4", "E4", "G4"], "Am": ["A3", "C4", "E4"], "F": ["F3", "A3", "C4"], "G": ["G3", "B3", "D4"],
    "Em": ["E3", "G3", "B3"], "Dm": ["D3", "F3", "A3"], "Fm": ["F3", "Ab3", "C4"], "E": ["E3", "Ab3", "B3"],
}


def music(progression, melody, bpm, lead, swing=0.0, drums=True, pads=0.0, strum=0.35):
    beat = 60 / bpm
    events = []
    for bar, chord in enumerate(progression):
        start = bar * 4 * beat
        notes = [frequency(n) for n in CHORDS[chord]]
        events += [(start, bass(notes[0] / 2, 0.6, 0.55)), (start + 2 * beat, bass(notes[2] / 2, 0.5, 0.42))]
        if strum:
            for step in (0, 1.5, 2, 3, 3.5):
                for i, note in enumerate(notes):
                    events.append((start + step * beat + i * 0.014, ukulele(note, 0.6, strum * (0.5 if step % 1 else 0.7))))
        if pads:
            events.append((start, pad(notes + [notes[0] * 2], 4 * beat, pads)))
        if drums:
            events += [(start, kick(0.5)), (start + 2 * beat, kick(0.4))]
            events += [(start + (k * 0.5 + (swing if k % 2 else 0)) * beat, shaker(0.13 if k % 2 else 0.07)) for k in range(8)]
    for bar, line in enumerate(melody):
        position = 0.0
        for token in line.split():
            name, length = token.split(":")
            length = float(length)
            if name != "-":
                offset = swing if position % 1 == 0.5 else 0
                events.append((max(0, (bar * 4 + position + offset) * beat), lead(frequency(name), max(0.5, length * beat + 0.5), 0.55)))
            position += length
    return mix(events, len(progression) * 4 * beat, loop=True)


def build_music():
    farm_chords = ["C", "Am", "F", "G", "C", "Am", "F", "G", "F", "G", "Em", "Am", "Dm", "G", "C", "G"]
    farm_melody = [
        "E5:1 G5:.5 A5:.5 G5:1 E5:1", "C5:1 E5:.5 G5:.5 A5:2", "A5:.5 G5:.5 F5:1 A5:1 C6:1", "B5:1 A5:.5 G5:.5 D5:2",
        "E5:1 G5:.5 A5:.5 G5:1 C6:1", "A5:1 G5:.5 E5:.5 C5:2", "F5:.5 G5:.5 A5:1 G5:.5 F5:.5 E5:1", "D5:1 E5:.5 D5:.5 G5:2",
        "A5:1 C6:1 A5:.5 G5:.5 F5:1", "G5:1 B5:1 D6:1 B5:1", "G5:.5 A5:.5 B5:1 G5:1 E5:1", "A5:1.5 G5:.5 E5:2",
        "F5:1 A5:.5 F5:.5 D5:1 F5:1", "G5:.5 A5:.5 G5:.5 F5:.5 D5:1 G5:1", "E5:1 G5:1 C6:2", "-:1 G5:.5 A5:.5 B5:1 G5:1",
    ]
    save("bgm_farm", music(farm_chords, farm_melody, 112, marimba, swing=0.08), 0.62)

    winter_chords = ["Am", "Em", "F", "C", "Dm", "Am", "Fm", "E"]
    winter_melody = [
        "A4:2 C5:1 E5:1", "D5:2 B4:2", "C5:1.5 A4:.5 F5:2", "E5:3 -:1", "D5:1 F5:1 A5:2", "G5:1 E5:1 C5:2", "Ab4:2 C5:2", "B4:3 -:1",
    ]
    save("bgm_winter", music(winter_chords, winter_melody, 84, bell, drums=False, pads=0.5, strum=0), 0.58)

    ending_chords = ["F", "G", "C", "Am", "F", "G", "Em", "Am", "Dm", "G", "C", "C"]
    ending_melody = [
        "A5:1 C6:1 A5:1 F5:1", "B5:1 D6:1 B5:1 G5:1", "C6:2 G5:1 E5:1", "A5:3 -:1", "A5:1 C6:1 F5:1 A5:1", "G5:1 B5:1 D6:2",
        "B5:1.5 G5:.5 E5:2", "A5:2 C6:2", "F5:1 A5:1 D5:1 F5:1", "G5:1 A5:1 B5:1 D6:1", "C6:4", "-:1 E5:.5 G5:.5 C6:2",
    ]
    save("bgm_ending", music(ending_chords, ending_melody, 96, bell, pads=0.45, strum=0.3), 0.62)


def sweep(start, end, seconds, gain=1.0, decay=8):
    t = timeline(seconds)
    phase = 2 * np.pi * (start * t + (end - start) * t**2 / (2 * seconds))
    return fade(np.sin(phase) * np.exp(-t * decay) * gain)


def melody(notes, gap, tone, seconds=0.7):
    return mix([(i * gap, tone(frequency(n), seconds, 0.8)) for i, n in enumerate(notes)], len(notes) * gap)


def build_effects():
    t = timeline(1.8)
    wind = noise(1.8, 250, 1300) * np.sin(np.pi * t / 1.8) ** 2 * (0.7 + 0.3 * np.sin(2 * np.pi * 2.3 * t))
    clap = noise(0.12, 900, 5000) * np.exp(-timeline(0.12) * 38)
    effects = {
        "sfx_harvest": mix([(0, sweep(420, 880, 0.12, 1, 20)), (0.012, marimba(880, 0.22, 0.35))], 0.2),
        "sfx_build": mix([(0, kick(1.1)), (0.02, clap * 0.45), (0.07, marimba(frequency("G5"), 0.4, 0.6)), (0.14, marimba(frequency("C6"), 0.5, 0.6))], 0.6),
        "sfx_research": melody(["E5", "G5", "B5", "E6"], 0.07, bell, 0.8),
        "sfx_yuzu_appear": melody(["C6", "E6", "G6", "C7", "G6", "C7"], 0.055, bell, 0.6),
        "sfx_yuzu_catch": mix([(0, sweep(300, 1500, 0.3, 0.7, 4)), (0.1, melody(["C5", "E5", "G5", "C6", "E6", "G6"], 0.06, bell, 0.9))], 1.2),
        "sfx_button": mix([(0, marimba(660, 0.14, 0.8)), (0, clap * 0.12)], 0.14),
        "sfx_popup_open": mix([(0, marimba(frequency("C5"), 0.3, 0.7)), (0.06, marimba(frequency("G5"), 0.35, 0.7))], 0.4),
        "sfx_popup_close": mix([(0, marimba(frequency("G5"), 0.3, 0.6)), (0.06, marimba(frequency("C5"), 0.35, 0.6))], 0.4),
        "sfx_reward": melody(["G5", "C6", "E6", "G6"], 0.08, marimba, 0.6),
        "sfx_achievement": mix([(0, melody(["C5", "E5", "G5"], 0.09, bell, 0.6)), (0.3, bell(frequency("C6"), 1.2, 0.9)), (0.3, bell(frequency("E6"), 1.2, 0.6))], 1.5),
        "sfx_error": mix([(0, marimba(196, 0.2, 0.9)), (0.1, marimba(165, 0.3, 0.9))], 0.4),
        "sfx_cold_start": wind,
        "sfx_cold_clear": mix([(0, melody(["F4", "A4", "C5", "F5", "A5", "C6"], 0.09, bell, 1.0)), (0.55, bell(frequency("F6"), 1.3, 0.7))], 1.9),
        "sfx_roulette_tick": mix([(0, clap[: int(RATE * 0.03)] * 0.7), (0, marimba(1500, 0.05, 0.5))], 0.05),
        "sfx_rebirth": mix([(0, sweep(180, 1400, 1.1, 0.5, 1)), (0.25, melody(["C5", "G5", "C6", "G6"], 0.16, bell, 1.2)), (1.0, bell(frequency("C7"), 1.2, 0.6))], 2.2),
        "sfx_kingdom": mix(
            [(at, bell(frequency(n), 1.0, 0.8)) for at, n in ((0, "C5"), (0.16, "C5"), (0.32, "C5"), (0.48, "E5"), (0.8, "G5"), (1.0, "E5"), (1.2, "G5"))]
            + [(1.55, bell(frequency(n), 2.2, 0.8)) for n in ("C5", "E5", "G5", "C6")] + [(1.55, kick(0.9))], 3.7),
    }
    for name, signal in effects.items():
        save(name, signal, 0.8)


if __name__ == "__main__":
    build_music()
    build_effects()
    for file in sorted(OUTPUT.glob("*.ogg")):
        info = soundfile.info(file)
        data, _ = soundfile.read(file)
        print(f"{file.name:24} {info.duration:6.2f}초 {file.stat().st_size // 1024:5}KB 최대 {np.abs(data).max():.2f} 평균 {np.sqrt((data**2).mean()):.3f}")
