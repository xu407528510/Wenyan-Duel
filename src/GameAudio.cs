using System;
using System.IO;
using System.Reflection;

namespace Wenyan
{
    internal sealed class GameAudio : IDisposable
    {
        public const int SampleRate = 22050;
        private readonly AudioMix mix = new AudioMix();
        private WaveOutput output;

        public bool SetMusic(bool enabled)
        {
            bool available = !enabled || OpenOutput();
            mix.SetMusic(enabled && available);
            Signal();
            return available;
        }

        public bool PlayCorrect(int winners)
        {
            if (!OpenOutput())
                return false;
            mix.Play(winners);
            Signal();
            return true;
        }

        public void StopEffect()
        {
            mix.Play(0);
            Signal();
        }

        private bool OpenOutput()
        {
            if (output != null && output.Available)
                return true;
            if (output != null)
                output.Dispose();
            output = new WaveOutput(SampleRate, mix.Fill);
            return output.Available;
        }

        private void Signal()
        {
            if (output != null)
                output.Signal();
        }

        public void Dispose()
        {
            if (output != null)
                output.Dispose();
        }

        private sealed class AudioMix
        {
            private readonly object gate = new object();
            private readonly short[] music = Load("quiz-music.wav");
            private readonly short[][] cues = { null, Load("correct-a.wav"), Load("correct-b.wav"), Load("correct-both.wav") };
            private bool musicOn;
            private int musicIndex;
            private float musicGain;
            private int cueIndex;
            private int cue;

            public void SetMusic(bool enabled)
            {
                lock (gate)
                    musicOn = enabled;
            }

            public void Play(int winners)
            {
                lock (gate)
                {
                    cue = winners;
                    cueIndex = 0;
                }
            }

            public bool Fill(short[] stereo)
            {
                lock (gate)
                {
                    if (!musicOn && musicGain == 0 && cue == 0)
                        return false;
                    for (int index = 0; index < stereo.Length; index += 2)
                    {
                        float target = musicOn ? (cue == 0 ? 0.29f : 0.12f) : 0;
                        musicGain += Math.Max(-0.001f, Math.Min(0.001f, target - musicGain));
                        float bed = music[musicIndex] * musicGain;
                        if (musicGain > 0 && ++musicIndex == music.Length)
                            musicIndex = 0;
                        float accent = cue == 0 ? 0 : cues[cue][cueIndex] * 0.84f;
                        stereo[index] = (short)(bed + accent * (cue == 2 ? 0.70f : 1));
                        stereo[index + 1] = (short)(bed + accent * (cue == 1 ? 0.70f : 1));
                        if (cue != 0 && ++cueIndex == cues[cue].Length)
                            cue = 0;
                    }
                    return true;
                }
            }

            private static short[] Load(string name)
            {
                using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
                using (var reader = new BinaryReader(stream))
                {
                    // The bundled tracks are PCM16 mono WAV files at SampleRate, with a canonical 44-byte header.
                    stream.Position = 40;
                    byte[] bytes = reader.ReadBytes(reader.ReadInt32());
                    var samples = new short[bytes.Length / sizeof(short)];
                    Buffer.BlockCopy(bytes, 0, samples, 0, bytes.Length);
                    return samples;
                }
            }
        }
    }
}
