using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Raranes.EditorTools
{
    /// <summary>
    /// Sintetiza toda la musica y efectos del juego en WAV (16-bit mono, 22050 Hz).
    /// No se usan recursos externos ni material de procedencia dudosa.
    /// </summary>
    public static class SoundFactory
    {
        const int SR = 22050;

        public static void GenerateAll()
        {
            Directory.CreateDirectory("Assets/Audio/Music");
            Directory.CreateDirectory("Assets/Audio/SFX");

            // La música (Menu, Forest, SnakeTension, BurrowAmbience, Victory, GameOver) y los
            // efectos Hop, Land, Apple, Heart, Fall y Burrow son pistas compuestas aparte y
            // guardadas en el repo: aquí ya no se regeneran para no sobrescribirlas.


            Write("Assets/Audio/SFX/Detect.wav", DetectSfx(), false);
            Write("Assets/Audio/SFX/Capture.wav", CaptureSfx(), false);
            Write("Assets/Audio/SFX/Win.wav", WinSfx(), false);
            Write("Assets/Audio/SFX/Click.wav", ClickSfx(), false);
            Write("Assets/Audio/SFX/Hurt.wav", HurtSfx(), false);
            Write("Assets/Audio/SFX/SnakeAlert.wav", SnakeAlertSfx(), false);
            Write("Assets/Audio/SFX/SnakeChase.wav", SnakeChaseSfx(), false);
            Write("Assets/Audio/SFX/SnakeMove.wav", SnakeMoveSfx(), false);
            Write("Assets/Audio/SFX/SnakeCapture.wav", SnakeCaptureSfx(), false);
            Write("Assets/Audio/SFX/SnakeAmbient.wav", SnakeAmbientSfx(), false);

            // Nivel 4: música del territorio de Ssspencer (anochecer) y su capa de tensión,
            // del mismo largo y tempo para sonar sincronizadas. Solo se crean si no existen,
            // así una pista compuesta aparte puede reemplazarlas sin que el constructor la pise.
            if (!File.Exists("Assets/Audio/Music/TerritoryMusic.wav"))
                Write("Assets/Audio/Music/TerritoryMusic.wav", TerritoryMusic(), true);
            if (!File.Exists("Assets/Audio/Music/TerritoryTension.wav"))
                Write("Assets/Audio/Music/TerritoryTension.wav", TerritoryTension(), true);

            // Nivel 3: música del pantano (atardecer violeta con niebla) y su capa de tensión.
            if (!File.Exists("Assets/Audio/Music/SwampMusic.wav"))
                Write("Assets/Audio/Music/SwampMusic.wav", SwampMusic(), true);
            if (!File.Exists("Assets/Audio/Music/SwampTension.wav"))
                Write("Assets/Audio/Music/SwampTension.wav", SwampTension(), true);

            // Nivel 5: música de la Gran Manzana (atardecer → noche) y su capa de tensión para el frenesí.
            if (!File.Exists("Assets/Audio/Music/FinalMusic.wav"))
                Write("Assets/Audio/Music/FinalMusic.wav", FinalMusic(), true);
            if (!File.Exists("Assets/Audio/Music/FinalTension.wav"))
                Write("Assets/Audio/Music/FinalTension.wav", FinalTension(), true);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("RARANES: audio generado.");
        }

        static float[] New(float seconds) => new float[Mathf.RoundToInt(seconds * SR)];

        static void AddTone(float[] b, float start, float dur, float freq, float amp, int harmonics, float attack, float release)
        {
            int s = Mathf.RoundToInt(start * SR);
            int n = Mathf.RoundToInt(dur * SR);

            for (int i = 0; i < n; i++)
            {
                int idx = s + i;
                if (idx < 0 || idx >= b.Length) continue;

                float t = i / (float)SR;
                float env = Mathf.Min(1f, t / Mathf.Max(0.001f, attack)) *
                            Mathf.Min(1f, (dur - t) / Mathf.Max(0.001f, release));
                env = Mathf.Clamp01(env);

                float v = 0f;
                for (int h = 1; h <= harmonics; h++)
                    v += Mathf.Sin(2f * Mathf.PI * freq * h * t) / (h * h);

                b[idx] += v * amp * env;
            }
        }

        static void AddSweep(float[] b, float start, float dur, float f0, float f1, float amp)
        {
            int s = Mathf.RoundToInt(start * SR);
            int n = Mathf.RoundToInt(dur * SR);
            float phase = 0f;

            for (int i = 0; i < n; i++)
            {
                int idx = s + i;
                if (idx < 0 || idx >= b.Length) continue;

                float t = i / (float)SR;
                float f = Mathf.Lerp(f0, f1, t / dur);
                phase += 2f * Mathf.PI * f / SR;
                float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / dur));
                b[idx] += Mathf.Sin(phase) * amp * env;
            }
        }

        static void AddNoise(float[] b, float start, float dur, float amp, int seed, float smoothing)
        {
            int s = Mathf.RoundToInt(start * SR);
            int n = Mathf.RoundToInt(dur * SR);
            System.Random rng = new System.Random(seed);
            float last = 0f;

            for (int i = 0; i < n; i++)
            {
                int idx = s + i;
                if (idx < 0 || idx >= b.Length) continue;

                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                last += (white - last) * smoothing;
                float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(i / (float)n));
                b[idx] += last * amp * env;
            }
        }

        static void Fade(float[] b, float seconds)
        {
            int n = Mathf.RoundToInt(seconds * SR);
            for (int i = 0; i < n && i < b.Length; i++)
            {
                float k = i / (float)n;
                b[i] *= k;
                b[b.Length - 1 - i] *= k;
            }
        }

        static void Normalize(float[] b)
        {
            float max = 0.0001f;
            for (int i = 0; i < b.Length; i++) max = Mathf.Max(max, Mathf.Abs(b[i]));
            float gain = max > 0.9f ? 0.9f / max : 1f;
            for (int i = 0; i < b.Length; i++) b[i] = Mathf.Clamp(b[i] * gain, -1f, 1f);
        }

        static float[] MenuMusic()
        {
            float[] b = New(16f);
            float[] scale = { 261.63f, 293.66f, 329.63f, 392.00f, 440.00f, 523.25f, 587.33f, 659.25f };
            int[] motif = { 0, 2, 4, 2, 1, 3, 5, 3, 0, 2, 4, 6, 5, 4, 2, 0, 2, 4, 6, 4, 3, 5, 7, 5, 4, 6, 7, 6, 4, 2, 0, -1 };

            AddTone(b, 0f, 16f, 130.81f, 0.06f, 3, 1.2f, 1.2f);

            for (int i = 0; i < motif.Length; i++)
            {
                if (motif[i] < 0) continue;
                AddTone(b, i * 0.5f, 0.46f, scale[motif[i]], 0.16f, 2, 0.01f, 0.22f);
            }

            for (int i = 0; i < 11; i++)
            {
                float f = (i % 2 == 0) ? 130.81f : 196.00f;
                AddTone(b, i * 1.5f, 1.3f, f, 0.07f, 2, 0.05f, 0.4f);
            }

            Normalize(b);
            Fade(b, 0.08f);
            return b;
        }

        static float[] ForestMusic()
        {
            float[] b = New(20f);
            float[] scale = { 220.00f, 261.63f, 293.66f, 329.63f, 392.00f, 440.00f, 523.25f, 587.33f };
            int[] motif = { 0, 3, 2, 5, 4, 2, 1, 3, 0, 4, 3, 6, 5, 3, 2, 0, 1, 4, 3, 5, 2, 0, -1, 3, 4, 2 };

            AddNoise(b, 0f, 20f, 0.035f, 90210, 0.012f);
            AddTone(b, 0f, 20f, 110f, 0.05f, 2, 2f, 2f);

            for (int i = 0; i < motif.Length; i++)
            {
                if (motif[i] < 0) continue;
                AddTone(b, i * 0.8f, 0.75f, scale[motif[i]], 0.13f, 2, 0.02f, 0.35f);
            }

            AddTone(b, 3.2f, 0.5f, 1046.5f, 0.05f, 1, 0.01f, 0.2f);
            AddTone(b, 11.4f, 0.45f, 1174.66f, 0.045f, 1, 0.01f, 0.2f);
            AddTone(b, 16.2f, 0.5f, 987.77f, 0.04f, 1, 0.01f, 0.2f);

            Normalize(b);
            Fade(b, 0.15f);
            return b;
        }

        static float[] GameOverMusic()
        {
            float[] b = New(5f);
            float[] notes = { 440f, 349.23f, 293.66f, 220f, 174.61f };

            for (int i = 0; i < notes.Length; i++)
            {
                AddTone(b, i * 0.85f, 0.95f, notes[i], 0.18f, 3, 0.02f, 0.4f);
                AddTone(b, i * 0.85f, 0.95f, notes[i] / 2f, 0.09f, 2, 0.02f, 0.4f);
            }

            Normalize(b);
            Fade(b, 0.12f);
            return b;
        }

        static float[] VictoryMusic()
        {
            float[] b = New(6f);
            float[] notes = { 261.63f, 329.63f, 392f, 523.25f, 659.25f, 783.99f, 1046.5f };

            for (int i = 0; i < notes.Length; i++)
            {
                AddTone(b, i * 0.55f, 0.6f, notes[i], 0.17f, 3, 0.01f, 0.25f);
                AddTone(b, i * 0.55f, 0.6f, notes[i] / 2f, 0.08f, 2, 0.01f, 0.25f);
            }

            AddTone(b, 3.85f, 2f, 523.25f, 0.16f, 3, 0.02f, 0.8f);
            AddTone(b, 3.85f, 2f, 659.25f, 0.12f, 3, 0.02f, 0.8f);
            AddTone(b, 3.85f, 2f, 783.99f, 0.1f, 3, 0.02f, 0.8f);

            Normalize(b);
            Fade(b, 0.1f);
            return b;
        }

        static float[] JumpSfx()
        {
            float[] b = New(0.18f);
            AddSweep(b, 0f, 0.18f, 320f, 760f, 0.5f);
            Normalize(b);
            return b;
        }

        static float[] LandSfx()
        {
            float[] b = New(0.14f);
            AddSweep(b, 0f, 0.12f, 150f, 70f, 0.5f);
            AddNoise(b, 0f, 0.1f, 0.25f, 55, 0.05f);
            Normalize(b);
            return b;
        }

        static float[] AppleSfx()
        {
            float[] b = New(0.28f);
            AddTone(b, 0f, 0.12f, 1046.5f, 0.3f, 2, 0.005f, 0.08f);
            AddTone(b, 0.1f, 0.18f, 1567.98f, 0.28f, 2, 0.005f, 0.12f);
            Normalize(b);
            return b;
        }

        static float[] DetectSfx()
        {
            float[] b = New(0.4f);
            AddTone(b, 0f, 0.15f, 880f, 0.3f, 2, 0.005f, 0.04f);
            AddTone(b, 0.2f, 0.18f, 660f, 0.3f, 2, 0.005f, 0.06f);
            Normalize(b);
            return b;
        }

        static float[] CaptureSfx()
        {
            float[] b = New(0.65f);
            AddSweep(b, 0f, 0.6f, 520f, 80f, 0.45f);
            AddNoise(b, 0f, 0.45f, 0.2f, 77, 0.08f);
            Normalize(b);
            return b;
        }

        static float[] WinSfx()
        {
            float[] b = New(0.95f);
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
            for (int i = 0; i < notes.Length; i++)
                AddTone(b, i * 0.2f, 0.28f, notes[i], 0.28f, 2, 0.005f, 0.1f);
            Normalize(b);
            return b;
        }

        static float[] ClickSfx()
        {
            float[] b = New(0.06f);
            AddTone(b, 0f, 0.05f, 1200f, 0.3f, 1, 0.002f, 0.02f);
            Normalize(b);
            return b;
        }

        static float[] HurtSfx()
        {
            float[] b = New(0.32f);
            AddSweep(b, 0f, 0.3f, 300f, 120f, 0.4f);
            Normalize(b);
            return b;
        }

        static float[] SnakeAlertSfx()
        {
            float[] b = New(0.55f);
            AddNoise(b, 0f, 0.5f, 0.42f, 911, 0.035f);
            AddSweep(b, 0f, 0.34f, 260f, 180f, 0.22f);
            AddSweep(b, 0.08f, 0.3f, 95f, 60f, 0.16f);
            Fade(b, 0.03f);
            Normalize(b);
            return b;
        }

        static float[] SnakeChaseSfx()
        {
            float[] b = New(0.9f);
            AddNoise(b, 0f, 0.82f, 0.34f, 912, 0.045f);
            AddNoise(b, 0.18f, 0.55f, 0.18f, 916, 0.12f);
            AddSweep(b, 0f, 0.78f, 190f, 120f, 0.25f);
            AddSweep(b, 0.2f, 0.55f, 80f, 55f, 0.18f);
            Fade(b, 0.05f);
            Normalize(b);
            return b;
        }

        static float[] SnakeMoveSfx()
        {
            float[] b = New(0.3f);
            AddNoise(b, 0f, 0.26f, 0.2f, 913, 0.18f);
            AddSweep(b, 0f, 0.22f, 100f, 68f, 0.12f);
            Fade(b, 0.02f);
            Normalize(b);
            return b;
        }

        static float[] SnakeCaptureSfx()
        {
            float[] b = New(0.72f);
            AddNoise(b, 0f, 0.58f, 0.48f, 914, 0.025f);
            AddSweep(b, 0f, 0.62f, 460f, 75f, 0.45f);
            AddSweep(b, 0.12f, 0.4f, 70f, 45f, 0.3f);
            Fade(b, 0.04f);
            Normalize(b);
            return b;
        }

        static float[] SnakeAmbientSfx()
        {
            float[] b = New(2.2f);
            AddNoise(b, 0f, 2.0f, 0.16f, 915, 0.07f);
            AddSweep(b, 0.2f, 1.5f, 72f, 48f, 0.08f);
            Fade(b, 0.35f);
            Normalize(b);
            return b;
        }

        // ---------------------------------------------------------------- Nivel 4

        const float TerritoryBeat = 60f / 84f;   // 84 pulsos por minuto
        const int TerritoryBars = 12;            // 12 compases de 4/4 ≈ 34 s

        // Re frigio: el semitono Re–Mib suena a peligro sin dejar de ser un juego para niños.
        static readonly float[] TerritoryRoots = { 73.42f, 73.42f, 73.42f, 73.42f, 58.27f, 58.27f, 65.41f, 65.41f, 73.42f, 73.42f, 77.78f, 69.30f };

        static float[] TerritoryMusic()
        {
            float beat = TerritoryBeat;
            float[] b = New(TerritoryBars * 4 * beat);
            for (int bar = 0; bar < TerritoryBars; bar++)
            {
                float t0 = bar * 4 * beat;
                float root = TerritoryRoots[bar];
                // bordón grave: raíz + quinta
                AddTone(b, t0, 4 * beat, root, 0.16f, 3, 0.4f, 0.4f);
                AddTone(b, t0, 4 * beat, root * 1.5f, 0.07f, 2, 0.5f, 0.5f);
                // ostinato pulsado en corcheas (como pasos con cuidado)
                float[] steps = { 2f, 3f, 2f, 2.25f, 2f, 3f, 4f, 3f };
                for (int i = 0; i < 8; i++)
                    AddTone(b, t0 + i * beat * 0.5f, beat * 0.45f, root * steps[i], i % 2 == 0 ? 0.09f : 0.06f, 4, 0.005f, 0.3f);
            }
            // melodía de flauta, espaciada (cada dos compases)
            float D4 = 293.66f, Eb4 = 311.13f, F4 = 349.23f, G4 = 392f, A4 = 440f, C5 = 523.25f;
            float[][] phrases =
            {
                new[] { A4, G4, F4, Eb4, D4 },
                new[] { D4, F4, G4, A4, G4 },
                new[] { C5, A4, G4, F4, Eb4 },
                new[] { D4, Eb4, D4, A4, D4 },
                new[] { F4, Eb4, D4, Eb4, D4 },
                new[] { A4, C5, A4, G4, F4 },
            };
            float[] rhythm = { 1f, 0.5f, 0.5f, 1f, 3f };
            for (int p = 0; p < phrases.Length; p++)
            {
                float t = (p * 2 + 0.5f) * 4 * beat;
                for (int n = 0; n < phrases[p].Length; n++)
                {
                    float dur = rhythm[n] * beat;
                    AddTone(b, t, dur * 0.95f, phrases[p][n], 0.08f, 2, 0.06f, Mathf.Min(0.4f, dur * 0.6f));
                    t += dur;
                }
            }
            // viento suave
            AddNoise(b, 0f, b.Length / (float)SR, 0.035f, 4404, 0.02f);
            Fade(b, 0.02f);
            Normalize(b);
            return b;
        }

        static float[] TerritoryTension()
        {
            float beat = TerritoryBeat;
            float[] b = New(TerritoryBars * 4 * beat);
            for (int bar = 0; bar < TerritoryBars; bar++)
            {
                float t0 = bar * 4 * beat;
                float root = TerritoryRoots[bar];
                // latido grave en cada pulso
                for (int i = 0; i < 4; i++)
                {
                    AddTone(b, t0 + i * beat, 0.22f, root, 0.32f, 2, 0.004f, 0.18f);
                    AddTone(b, t0 + i * beat + beat * 0.28f, 0.16f, root, 0.18f, 2, 0.004f, 0.12f);
                }
                // cascabel de víbora: ruido brillante en semicorcheas
                for (int i = 0; i < 16; i++)
                    AddNoise(b, t0 + i * beat * 0.25f, 0.05f, i % 4 == 0 ? 0.22f : 0.12f, 900 + bar * 16 + i, 0.85f);
                // trémolo agudo disonante (semitono)
                AddTone(b, t0, 4 * beat, root * 8f, 0.035f, 1, 0.3f, 0.3f);
                AddTone(b, t0, 4 * beat, root * 8f * 1.0595f, 0.03f, 1, 0.3f, 0.3f);
            }
            Fade(b, 0.02f);
            Normalize(b);
            return b;
        }

        // ---------------------------------------------------------------- Nivel 3

        const float SwampBeat = 60f / 76f;   // 76 pulsos por minuto: lento, húmedo
        const int SwampBars = 12;            // ≈ 38 s

        // Mi menor con sexta mayor (dórico): misterioso pero no triste. Mi–Do–Re–Si.
        static readonly float[] SwampRoots = { 82.41f, 82.41f, 65.41f, 65.41f, 73.42f, 73.42f, 61.74f, 61.74f, 82.41f, 65.41f, 73.42f, 61.74f };

        static float[] SwampMusic()
        {
            float beat = SwampBeat;
            float[] b = New(SwampBars * 4 * beat);
            for (int bar = 0; bar < SwampBars; bar++)
            {
                float t0 = bar * 4 * beat;
                float root = SwampRoots[bar];
                AddTone(b, t0, 4 * beat, root, 0.15f, 3, 0.6f, 0.6f);
                AddTone(b, t0, 4 * beat, root * 1.5f, 0.06f, 2, 0.8f, 0.6f);
                // gotas: arpegio lento en negras, como agua que cae
                float[] drops = { 4f, 6f, 5.04f, 6f };
                for (int i = 0; i < 4; i++)
                    AddTone(b, t0 + i * beat, beat * 0.5f, root * drops[i], 0.06f, 1, 0.004f, 0.45f);
                // croar de ranas (ruido grave muy corto) en el contratiempo
                if (bar % 2 == 1)
                    AddNoise(b, t0 + 2.5f * beat, 0.09f, 0.05f, 300 + bar, 0.15f);
            }
            float E4 = 329.63f, Fs4 = 369.99f, G4 = 392f, A4 = 440f, B4 = 493.88f, Cs5 = 554.37f, D5 = 587.33f, E5 = 659.25f;
            float[][] phrases =
            {
                new[] { B4, A4, G4, Fs4, E4 },
                new[] { G4, A4, B4, Cs5, B4 },
                new[] { D5, Cs5, B4, A4, Fs4 },
                new[] { E4, G4, A4, B4, E4 },
                new[] { E5, D5, B4, A4, B4 },
                new[] { G4, Fs4, E4, Fs4, E4 },
            };
            float[] rhythm = { 1f, 0.5f, 0.5f, 1f, 5f };
            for (int p = 0; p < phrases.Length; p++)
            {
                float t = (p * 2 + 0.25f) * 4 * beat;
                for (int n = 0; n < phrases[p].Length; n++)
                {
                    float dur = rhythm[n] * beat;
                    AddTone(b, t, dur * 0.95f, phrases[p][n], 0.07f, 2, 0.08f, Mathf.Min(0.5f, dur * 0.6f));
                    t += dur;
                }
            }
            AddNoise(b, 0f, b.Length / (float)SR, 0.03f, 3303, 0.015f);   // brisa sobre el agua
            Fade(b, 0.02f);
            Normalize(b);
            return b;
        }

        static float[] SwampTension()
        {
            float beat = SwampBeat;
            float[] b = New(SwampBars * 4 * beat);
            for (int bar = 0; bar < SwampBars; bar++)
            {
                float t0 = bar * 4 * beat;
                float root = SwampRoots[bar];
                for (int i = 0; i < 4; i++)
                {
                    AddTone(b, t0 + i * beat, 0.24f, root, 0.32f, 2, 0.004f, 0.2f);
                    AddTone(b, t0 + i * beat + beat * 0.3f, 0.16f, root, 0.16f, 2, 0.004f, 0.12f);
                }
                // burbujas que suben (ruido filtrado en tresillos)
                for (int i = 0; i < 12; i++)
                    AddNoise(b, t0 + i * beat / 3f, 0.04f, i % 3 == 0 ? 0.18f : 0.09f, 1700 + bar * 12 + i, 0.7f);
                AddTone(b, t0, 4 * beat, root * 6f, 0.035f, 1, 0.3f, 0.3f);
                AddTone(b, t0, 4 * beat, root * 6f * 1.0595f, 0.03f, 1, 0.3f, 0.3f);
            }
            Fade(b, 0.02f);
            Normalize(b);
            return b;
        }

        // ---------------------------------------------------------------- Nivel 5

        const float FinalBeat = 60f / 100f;   // 100 pulsos por minuto: más decidido
        const int FinalBars = 12;             // ≈ 29 s

        // La menor heroico: La–Fa–Do–Sol, el ascenso de Nico hacia la Gran Manzana.
        static readonly float[] FinalRoots = { 55f, 55f, 43.65f, 43.65f, 65.41f, 65.41f, 49f, 49f, 55f, 43.65f, 49f, 41.2f };

        static float[] FinalMusic()
        {
            float beat = FinalBeat;
            float[] b = New(FinalBars * 4 * beat);
            for (int bar = 0; bar < FinalBars; bar++)
            {
                float t0 = bar * 4 * beat;
                float root = FinalRoots[bar];
                AddTone(b, t0, 4 * beat, root * 2f, 0.15f, 3, 0.3f, 0.4f);
                AddTone(b, t0, 4 * beat, root * 3f, 0.06f, 2, 0.4f, 0.4f);
                // arpegio en corcheas (tercera menor/mayor según el acorde)
                float third = (bar == 4 || bar == 5 || bar == 6 || bar == 7 || bar == 2 || bar == 3 || bar == 9 || bar == 10 || bar == 11) ? 2.5198f : 2.3784f;
                float[] arp = { 2f, 3f, 4f, third * 2f, 4f, 3f, 4f, 6f };
                for (int i = 0; i < 8; i++)
                    AddTone(b, t0 + i * beat * 0.5f, beat * 0.42f, root * arp[i], i % 2 == 0 ? 0.08f : 0.055f, 3, 0.004f, 0.25f);
            }
            // melodía ascendente (flauta) cada dos compases
            float A4 = 440f, B4 = 493.88f, C5 = 523.25f, D5 = 587.33f, E5 = 659.25f, F5 = 698.46f, G5 = 783.99f, A5 = 880f;
            float[][] phrases =
            {
                new[] { A4, C5, E5, D5, C5 },
                new[] { F5, E5, D5, C5, A4 },
                new[] { C5, E5, G5, F5, E5 },
                new[] { D5, B4, D5, G5, D5 },
                new[] { A4, C5, E5, A5, E5 },
                new[] { D5, E5, F5, E5, B4 },
            };
            float[] rhythm = { 0.5f, 0.5f, 1f, 1f, 5f };
            for (int p = 0; p < phrases.Length; p++)
            {
                float t = p * 2 * 4 * beat;
                for (int n = 0; n < phrases[p].Length; n++)
                {
                    float dur = rhythm[n] * beat;
                    AddTone(b, t, dur * 0.95f, phrases[p][n], 0.075f, 2, 0.04f, Mathf.Min(0.5f, dur * 0.6f));
                    t += dur;
                }
            }
            AddNoise(b, 0f, b.Length / (float)SR, 0.03f, 5505, 0.02f);
            Fade(b, 0.02f);
            Normalize(b);
            return b;
        }

        static float[] FinalTension()
        {
            float beat = FinalBeat;
            float[] b = New(FinalBars * 4 * beat);
            for (int bar = 0; bar < FinalBars; bar++)
            {
                float t0 = bar * 4 * beat;
                float root = FinalRoots[bar];
                // tambores de carrera: bombo en cada pulso y redoble en semicorcheas
                for (int i = 0; i < 4; i++)
                {
                    AddTone(b, t0 + i * beat, 0.2f, root, 0.34f, 2, 0.003f, 0.16f);
                    AddNoise(b, t0 + i * beat + beat * 0.5f, 0.07f, 0.2f, 700 + bar * 8 + i, 0.6f);
                }
                for (int i = 0; i < 16; i++)
                    AddNoise(b, t0 + i * beat * 0.25f, 0.04f, i % 4 == 0 ? 0.2f : 0.1f, 1300 + bar * 16 + i, 0.9f);
                // cuerdas agitadas: trémolo en la raíz aguda
                for (int i = 0; i < 16; i++)
                    AddTone(b, t0 + i * beat * 0.25f, beat * 0.22f, root * 8f, 0.05f, 2, 0.003f, 0.08f);
            }
            Fade(b, 0.02f);
            Normalize(b);
            return b;
        }

        static void Write(string path, float[] samples, bool music)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            WriteWav(path, samples);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            AudioImporter ai = AssetImporter.GetAtPath(path) as AudioImporter;
            if (ai != null)
            {
                ai.forceToMono = !music;
                AudioImporterSampleSettings s = ai.defaultSampleSettings;
                s.loadType = music ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = AudioCompressionFormat.PCM;
                s.quality = 0.7f;
                ai.defaultSampleSettings = s;
                ai.SaveAndReimport();
            }
        }

        static void WriteWav(string path, float[] samples)
        {
            int channels = 1;
            int bits = 16;
            int dataSize = samples.Length * channels * bits / 8;

            using (FileStream fs = new FileStream(path, FileMode.Create))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write(Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + dataSize);
                bw.Write(Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((short)1);
                bw.Write((short)channels);
                bw.Write(SR);
                bw.Write(SR * channels * bits / 8);
                bw.Write((short)(channels * bits / 8));
                bw.Write((short)bits);
                bw.Write(Encoding.ASCII.GetBytes("data"));
                bw.Write(dataSize);

                for (int i = 0; i < samples.Length; i++)
                {
                    short v = (short)(Mathf.Clamp(samples[i], -1f, 1f) * 32767f);
                    bw.Write(v);
                }
            }
        }
    }
}
