"""Render the game's original loops, voice syllables and effects with NumPy."""

from pathlib import Path
import wave

import numpy as np


DESTINATION = (Path(__file__).resolve().parents[2] /
               "Unity/JejakAsa/Assets/_Project/Resources/AudioJejakAsa")
RATE = 32000
RNG = np.random.default_rng(20261129)
TAU = 2 * np.pi


def clock(seconds):
    return np.arange(round(seconds * RATE)) / RATE


def envelope(t, attack, decay, release=.045):
    return (1 - np.exp(-t / attack)) * np.exp(-t / decay) * np.minimum(1, (t[-1] - t) / release)


def colored_noise(t, rate):
    points = RNG.normal(0, 1, int(t[-1] * rate) + 2)
    return np.interp(t * rate, np.arange(len(points)), points)


def mix(target, audio, at, gain, pan=0):
    first = round(at * RATE)
    left = np.sqrt(.5 - pan * .45)
    right = np.sqrt(.5 + pan * .45)
    stereo = audio[:, None] * np.array([left, right]) * gain
    indices = (first + np.arange(len(audio))) % len(target)
    np.add.at(target, indices, stereo)


def nylon(midi, seconds):
    t = clock(seconds)
    f = 440 * 2 ** ((midi - 69) / 12)
    bend = TAU * f * t + .23 * (1 - np.exp(-t * 27))
    x = np.zeros_like(t)
    for harmonic, amount in enumerate((1, .34, .28, .13, .11, .045, .033, .021), 1):
        x += np.sin(bend * harmonic + harmonic * .15) * amount * np.exp(-t * (1.7 + harmonic * .72))
    contact = colored_noise(t, 3400) * .055 * np.exp(-t * 195)
    return (x + contact) * envelope(t, .005, 1.7, .11)


def wood(midi, seconds):
    t = clock(seconds)
    f = 440 * 2 ** ((midi - 69) / 12)
    p = TAU * t * f
    return (np.sin(p) + .21 * np.sin(p * 3.98) * np.exp(-17 * t)
            + .09 * np.sin(p * 9.03) * np.exp(-37 * t)) * envelope(t, .009, .23)


def air(midi, seconds):
    t = clock(seconds)
    f = 440 * 2 ** ((midi - 69) / 12)
    phase = TAU * t * f + .48 * np.sin(TAU * 4.7 * t)
    tone = np.sin(phase) + .34 * np.sin(phase * 2) + .14 * np.sin(phase * 3)
    return (tone + .045 * colored_noise(t, 1600)) * envelope(t, .145, .69, .19)


def drum(seconds=.29, pitch=78):
    t = clock(seconds)
    phase = TAU * (pitch * t + 29 * (1 - np.exp(-40 * t)) / 40)
    return (np.sin(phase) * .78 + .34 * colored_noise(t, 780) * np.exp(-30 * t)) * envelope(t, .003, .073)


def shaker(seconds=.18):
    t = clock(seconds)
    return (colored_noise(t, 6300) - colored_noise(t, 900) * .26) * envelope(t, .012, .035)


def written(path, samples, rms=.085, ceiling=.68):
    target = DESTINATION / (path + ".wav")
    target.parent.mkdir(parents=True, exist_ok=True)
    peak = max(np.max(np.abs(samples)), 1e-7)
    power = max(np.sqrt(np.mean(samples * samples)), 1e-7)
    samples = samples * min(ceiling / peak, rms / power)
    with wave.open(str(target), "wb") as output:
        output.setnchannels(1 if samples.ndim == 1 else 2)
        output.setsampwidth(2)
        output.setframerate(RATE)
        output.writeframes(np.round(samples * 32767).astype("<i2").tobytes())


D = (38, (57, 62, 64, 66, 69))
BM = (35, (54, 57, 59, 62, 66))
G = (43, (55, 59, 62, 66, 69))
A = (45, (57, 61, 64, 66, 71))
EM = (40, (55, 59, 62, 64, 67))
FS = (42, (54, 57, 61, 64, 69))

THEME = (
    ((.5, 66), (1.5, 69), (2.75, 64)), ((.25, 62), (2.5, 66)),
    ((.75, 67), (1.75, 69), (3, 71)), ((.25, 69), (2, 64)),
    ((0, 66), (1.5, 69), (2.5, 74)), ((.5, 73), (1.75, 69), (3, 66)),
    ((.5, 71), (1.75, 67)), ((.75, 66), (2.25, 64)),
    ((.5, 66), (1.5, 69), (3, 76)), ((.25, 74), (2, 71)),
    ((.5, 67), (1.5, 69), (2.75, 71)), ((.5, 73), (1.75, 69), (3, 64)),
    ((0, 67), (1.5, 66), (2.75, 62)), ((.5, 66), (2, 69)),
    ((0, 71), (1.5, 69), (2.75, 66)), ((0, 64), (2, 62)),
)
PROGRESSION = (D, BM, G, A, D, FS, EM, A, D, BM, G, A, EM, FS, G, A)


def room(track):
    wet = np.zeros_like(track)
    for delay, gain in ((.032, .095), (.064, .074), (.099, .047), (.147, .032), (.223, .021)):
        wet += np.roll(track[:, ::-1], round(delay * RATE), axis=0) * gain
    return track + wet


def score(name, bpm, mood):
    beat = 60 / bpm
    track = np.zeros((round(64 * beat * RATE), 2))
    chords = PROGRESSION
    if mood == "night":
        chords = (BM, G, D, FS, EM, G, BM, A) * 2
    if mood == "threat":
        chords = (BM, BM, EM, FS, BM, G, EM, FS) * 2

    for index, (root, notes) in enumerate(chords):
        bar = 4 * index * beat
        def note(sound, pitch, when, length, gain, pan):
            mix(track, sound(pitch, length), bar + when * beat + RNG.uniform(-.013, .013),
                gain * RNG.uniform(.86, 1.1), pan)

        if mood == "threat":
            for pulse in (0, 2.5):
                note(nylon, root, pulse, 1.55, .25, -.13)
            note(wood, notes[(index + 2) % 4] - 12, 1.5, .64, .19, .32)
            if index % 2 == 0:
                mix(track, drum(.65, 51), bar + beat * 2.75, .24, -.24)
            if index % 4 in (1, 3):
                note(air, notes[4] - 12, 2.7, 1.95, .11, .36)
            continue

        note(nylon, root + 12, 0, 1.45, .33, -.15)
        if mood not in ("night", "ending") or index % 2 == 0:
            note(nylon, root + 19, 2.5, .9, .19, -.16)
        arpeggio = (0, 2, 3, 2, 1, 4) if index % 2 == 0 else (1, 3, 2, 4, 0, 2)
        for step, (pulse, tone) in enumerate(zip((.45, 1, 1.5, 2.25, 3, 3.5), arpeggio)):
            if mood in ("night", "ending") and step in (1, 4):
                continue
            note(nylon, notes[tone], pulse, 1.06, .156 if step in (0, 3) else .105, -.29)

        for step, (pulse, pitch) in enumerate(THEME[index]):
            if mood == "night" and step == 2:
                continue
            if mood == "night":
                pitch = notes[(index + step + 2) % len(notes)]
                note(wood, pitch, pulse + .18, 1.2, .27, .32)
            elif mood == "ending":
                note(air if index % 4 == 2 else nylon, pitch, pulse + .10, 1.62, .22, .24)
            else:
                lead = wood if mood in ("posko", "route") else nylon
                note(lead, pitch, pulse, 1.1, .26, .24)
                if mood == "posko" and step == 0 and index % 4 == 2:
                    note(air, pitch - 12, pulse + .12, 1.52, .095, .46)

        if mood in ("posko", "route"):
            mix(track, drum(), bar + beat * 1.96, .16 if mood == "route" else .083, -.22)
            if mood == "route":
                mix(track, drum(.23, 91), bar + beat * 3.54, .115, -.28)
                for pulse in (.55, 1.53, 2.54, 3.54):
                    mix(track, shaker(), bar + pulse * beat, .09, .42)
    written("Musik/" + name, room(track), rms=.091 if mood != "threat" else .072)


def chirp(seconds, start, rise):
    t = clock(seconds)
    pitch = start + rise * np.sin(np.pi * t / t[-1]) + t * 800
    phase = TAU * np.cumsum(pitch) / RATE
    return (np.sin(phase) + .17 * np.sin(phase * 1.98)) * np.sin(np.pi * t / t[-1]) ** 2


def ambience(name, night):
    seconds = 24
    t = clock(seconds)
    track = np.zeros((len(t), 2))
    for column in range(2):
        wind = colored_noise(t, 43) * (.21 if night else .32)
        airbed = colored_noise(t, 290) * .09
        track[:, column] = (wind + airbed) * (.67 + .22 * np.sin(TAU * t / 8 + column))
        join = round(.18 * RATE)
        track[:join, column] *= np.linspace(0, 1, join)
        track[-join:, column] *= np.linspace(1, 0, join)
    if night:
        for start, pan in ((1.5, -.66), (6.1, .4), (11.4, -.28), (16.1, .62), (20.8, -.46)):
            for pulse in (0, .105, .22, .48, .6):
                mix(track, chirp(.06, 2790, 165), start + pulse, .18, pan)
    else:
        for start, pan in ((1.9, -.62), (6.5, .53), (13.4, -.34), (20.7, .48)):
            for pulse, pitch in ((0, 1820), (.185, 2190), (.36, 1990)):
                mix(track, chirp(.115, pitch, 510), start + pulse, .34, pan)
    written("Suasana/" + name, track, rms=.076)


def syllable(index, f0, tract, breath):
    variants = (
        ((450, 1390, 2410), (290, 2110, 2780), .086),
        ((565, 1120, 2390), (595, 1630, 2450), .102),
        ((370, 2050, 2730), (400, 850, 2260), .079),
    )
    first, last, seconds = variants[index]
    t = clock(seconds)
    progress = t / seconds
    pitch = f0 * (1.04 + .12 * np.sin(progress * np.pi) - .21 * progress)
    phase = TAU * np.cumsum(pitch) / RATE
    voiced = np.zeros_like(t)
    for harmonic in range(1, 22):
        freq = pitch * harmonic
        resonance = 0
        for start, end, width, gain in zip(first, last, (92, 150, 235), (.85, .58, .30)):
            formant = tract * (start + (end - start) * progress)
            resonance += gain * np.exp(-.5 * ((freq - formant) / width) ** 2)
        voiced += np.sin(harmonic * phase) * (resonance + .13) / (harmonic ** .79)
    onset = colored_noise(t, 4700) * breath * np.exp(-t * (64 + 19 * index))
    return (voiced * (1 - np.exp(-t * 96)) + onset) * envelope(t, .004, .082, .025)


def effects():
    def cue(name, cues, seconds, gain=.12):
        track = np.zeros((len(clock(seconds)), 2))
        for at, note, volume in cues:
            mix(track, wood(note, .47), at, volume, -.07 if at == 0 else .08)
        written("Efek/" + name, track.mean(axis=1), rms=gain)

    cue("PilihMenu", ((0, 77, .28),), .51, .066)
    cue("Konfirmasi", ((0, 69, .34), (.057, 74, .22)), .60, .086)
    cue("PaketDiserahkan", ((0, 66, .39), (.098, 69, .40), (.205, 74, .29)), .76)
    cue("HariBaru", ((0, 62, .38), (.16, 66, .30), (.32, 69, .32), (.50, 76, .24)), 1.02)
    cue("MisiBerhasil", ((0, 62, .3), (.12, 66, .29), (.24, 69, .3),
                         (.40, 74, .42), (.40, 78, .20), (.40, 81, .19)), 1.04)
    cue("MisiBerakhir", ((0, 66, .38), (.18, 64, .31), (.39, 59, .30)), .97, .10)

    t = clock(.24)
    package = (colored_noise(t, 1830) * .55 + colored_noise(t, 815) * .36)
    package *= envelope(t, .009, .043) * (1 + .55 * np.sin(TAU * 22 * t))
    written("Efek/AmbilPaket", package, rms=.14, ceiling=.68)
    for index in range(3):
        t = clock(.17)
        dirt = (.60 * colored_noise(t, 1800 + index * 280) + .47 * colored_noise(t, 280))
        dirt *= envelope(t, .004, .028 + index * .004)
        dirt += .44 * drum(.17, 83 + index * 14)
        written(f"Efek/Langkah{index + 1}", dirt, rms=.12, ceiling=.54)
        t = clock(.26)
        water = .53 * colored_noise(t, 2630) * envelope(t, .007, .072)
        drop = np.sin(TAU * (385 * t + (615 + 120 * index) * t * t))
        water += .29 * drop * envelope(t, .014, .065)
        written(f"Efek/Ciprat{index + 1}", water, rms=.105, ceiling=.54)
    t = clock(.55)
    obstacle = colored_noise(t, 3900) * (.58 + .32 * np.sin(TAU * 52 * t)) * envelope(t, .015, .051)
    obstacle += .57 * np.sin(TAU * (175 * t - 57 * t * t)) * envelope(t, .008, .086)
    written("Efek/Bahaya", obstacle, rms=.10)


if __name__ == "__main__":
    for title, tempo, arrangement in (
        ("LampuTeras", 82, "home"),
        ("MejaPosko", 90, "posko"),
        ("MenyusuriGang", 101, "route"),
        ("GangSelepasSenja", 76, "night"),
        ("DiBalikGang", 69, "threat"),
        ("SetelahPamit", 73, "ending"),
    ):
        score(title, tempo, arrangement)
    ambience("GangSiang", False)
    ambience("GangMalam", True)
    for voice, pitch, tract, strength in (
        ("Vicky", 159, .97, .52), ("Ophelia", 246, 1.12, .39),
        ("Ibu", 193, 1.00, .37), ("Jonathan", 131, .88, .60),
        ("Warga", 177, 1.06, .63), ("Preman", 105, .83, .69),
    ):
        for index in range(3):
            written(f"Dialog/{voice}{index + 1}", syllable(index, pitch, tract, strength), rms=.16)
    effects()
