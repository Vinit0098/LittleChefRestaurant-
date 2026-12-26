using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Synthesizes 9 cheerful, soft, 100% original WAV audio files (zero downloads, zero copyright issues).
    /// </summary>
    public static class LittleChefAudioGenerator
    {
        private const int SampleRate = 22050;

        public static void GenerateAllPhase6Audio()
        {
            EnsureDir("Assets/Audio/Music");
            EnsureDir("Assets/Audio/SFX");

            // Gentle cheerful looping C-major marimba melody (~8 seconds loop)
            SaveWav("Assets/Audio/Music/bgm_little_chef_loop.wav", GenerateCozyBgmLoop());

            // Crisp soft kid-friendly SFX
            SaveWav("Assets/Audio/SFX/sfx_button_pop.wav", GenerateToneSweep(420f, 660f, 0.08f, 0.35f));
            SaveWav("Assets/Audio/SFX/sfx_doorbell.wav", GenerateTwoNote(659.25f, 523.25f, 0.16f, 0.28f, 0.32f));
            SaveWav("Assets/Audio/SFX/sfx_ready_chime.wav", GenerateTwoNote(783.99f, 1046.50f, 0.11f, 0.22f, 0.36f));
            SaveWav("Assets/Audio/SFX/sfx_coin.wav", GenerateTwoNote(987.77f, 1318.51f, 0.07f, 0.22f, 0.36f));
            SaveWav("Assets/Audio/SFX/sfx_hint_soft.wav", GenerateToneSweep(310f, 240f, 0.11f, 0.24f));
            SaveWav("Assets/Audio/SFX/sfx_victory.wav", GenerateArpeggio(new[] { 523.25f, 659.25f, 783.99f, 1046.50f }, 0.12f, 0.34f));
            SaveWav("Assets/Audio/SFX/sfx_unlock.wav", GenerateArpeggio(new[] { 659.25f, 880f, 1174.66f, 1318.51f }, 0.09f, 0.30f));
            SaveWav("Assets/Audio/SFX/sfx_sizzle.wav", GenerateSoftSizzle(0.35f, 0.14f));

            AssetDatabase.Refresh();
        }

        private static float[] GenerateCozyBgmLoop()
        {
            float[] melody =
            {
                523.25f, 659.25f, 783.99f, 659.25f,
                587.33f, 783.99f, 880.00f, 783.99f,
                659.25f, 783.99f, 1046.50f, 783.99f,
                587.33f, 659.25f, 523.25f, 392.00f
            };
            float noteDur = 0.42f;
            int samplesPerNote = Mathf.RoundToInt(SampleRate * noteDur);
            float[] data = new float[melody.Length * samplesPerNote];

            for (int n = 0; n < melody.Length; n++)
            {
                float freq = melody[n];
                int start = n * samplesPerNote;
                for (int i = 0; i < samplesPerNote; i++)
                {
                    float t = i / (float)SampleRate;
                    float env = Mathf.Clamp01(i / (SampleRate * 0.015f)) * Mathf.Exp(-t * 4.5f);
                    float bass = Mathf.Sin(2f * Mathf.PI * (freq * 0.5f) * t) * 0.12f;
                    float voice = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.24f;
                    data[start + i] = (voice + bass) * env;
                }
            }
            return data;
        }

        private static float[] GenerateToneSweep(float fStart, float fEnd, float duration, float vol)
        {
            int count = Mathf.RoundToInt(SampleRate * duration);
            float[] data = new float[count];
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float ratio = i / (float)count;
                float freq = Mathf.Lerp(fStart, fEnd, ratio);
                phase += 2f * Mathf.PI * freq / SampleRate;
                float env = Mathf.Sin(ratio * Mathf.PI);
                data[i] = Mathf.Sin(phase) * env * vol;
            }
            return data;
        }

        private static float[] GenerateTwoNote(float f1, float f2, float d1, float d2, float vol)
        {
            int n1 = Mathf.RoundToInt(SampleRate * d1);
            int n2 = Mathf.RoundToInt(SampleRate * d2);
            float[] data = new float[n1 + n2];
            FillNote(data, 0, n1, f1, vol);
            FillNote(data, n1, n2, f2, vol);
            return data;
        }

        private static float[] GenerateArpeggio(float[] freqs, float noteDur, float vol)
        {
            int perNote = Mathf.RoundToInt(SampleRate * noteDur);
            float[] data = new float[freqs.Length * perNote];
            for (int i = 0; i < freqs.Length; i++)
            {
                FillNote(data, i * perNote, perNote + (i == freqs.Length - 1 ? 0 : 0), freqs[i], vol);
            }
            return data;
        }

        private static float[] GenerateSoftSizzle(float duration, float vol)
        {
            int count = Mathf.RoundToInt(SampleRate * duration);
            float[] data = new float[count];
            System.Random rng = new System.Random(7);
            float prev = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                prev = Mathf.Lerp(prev, white, 0.35f);
                float env = Mathf.Sin(t * Mathf.PI);
                data[i] = (white - prev) * env * vol;
            }
            return data;
        }

        private static void FillNote(float[] buffer, int offset, int length, float freq, float vol)
        {
            for (int i = 0; i < length && (offset + i) < buffer.Length; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Clamp01(i / (SampleRate * 0.008f)) * Mathf.Exp(-t * 8f);
                buffer[offset + i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * vol;
            }
        }

        private static void EnsureDir(string dir)
        {
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        }

        private static void SaveWav(string path, float[] samples)
        {
            using (FileStream fs = new FileStream(path, FileMode.Create))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                int byteCount = samples.Length * 2;
                bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + byteCount);
                bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((short)1); // PCM
                bw.Write((short)1); // Mono
                bw.Write(SampleRate);
                bw.Write(SampleRate * 2);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                bw.Write(byteCount);

                for (int i = 0; i < samples.Length; i++)
                {
                    short val = (short)Mathf.Clamp(samples[i] * 32767f, -32768f, 32767f);
                    bw.Write(val);
                }
            }
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
    }
}
