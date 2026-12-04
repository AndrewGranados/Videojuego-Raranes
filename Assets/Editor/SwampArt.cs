using System.IO;
using UnityEditor;
using UnityEngine;

namespace Raranes.EditorTools
{
    /// <summary>
    /// Arte del Nivel 3 — El pantano (atardecer violeta con niebla). Se genera con
    /// <see cref="PixelCanvas"/> en Assets/Art/TopDown: suelo de musgo, lodo, agua turbia,
    /// nenúfares (firmes y viejos), plantas carnívoras (cerrada / abierta), juncos y el tronco hueco.
    /// </summary>
    public static class SwampArt
    {
        static readonly Color32 Outline = PixelArt.Hex("#22201e");
        static readonly Color32 Moss = PixelArt.Hex("#4f6a45");
        static readonly Color32 MossDark = PixelArt.Hex("#3d5338");
        static readonly Color32 MossLight = PixelArt.Hex("#6c8457");
        static readonly Color32 Violet = PixelArt.Hex("#6d5a7a");
        static readonly Color32 Mud = PixelArt.Hex("#5e4a36");
        static readonly Color32 MudDark = PixelArt.Hex("#47372a");
        static readonly Color32 MudLight = PixelArt.Hex("#7a624a");
        static readonly Color32 Water = PixelArt.Hex("#3e5f5c");
        static readonly Color32 WaterDark = PixelArt.Hex("#2f4a4a");
        static readonly Color32 WaterLight = PixelArt.Hex("#5f8580");
        static readonly Color32 Pad = PixelArt.Hex("#5f9a48");
        static readonly Color32 PadDark = PixelArt.Hex("#457a36");
        static readonly Color32 PadLight = PixelArt.Hex("#86bb62");
        static readonly Color32 PadOld = PixelArt.Hex("#a6a24a");
        static readonly Color32 PadOldDark = PixelArt.Hex("#7f7a36");
        static readonly Color32 Stem = PixelArt.Hex("#4c7a3a");
        static readonly Color32 Maw = PixelArt.Hex("#c8455a");
        static readonly Color32 MawDark = PixelArt.Hex("#8e2b3e");
        static readonly Color32 Tooth = PixelArt.Hex("#efe8cf");
        static readonly Color32 Reed = PixelArt.Hex("#6f8a4a");
        static readonly Color32 Cattail = PixelArt.Hex("#6b4a2e");
        static readonly Color32 Bark = PixelArt.Hex("#5b4a3c");
        static readonly Color32 BarkDark = PixelArt.Hex("#3f332a");
        static readonly Color32 BarkLight = PixelArt.Hex("#7a6654");

        public static readonly string[] Sprites =
        {
            "tile_swamp_a", "tile_swamp_b", "tile_swamp_c", "tile_mud", "tile_water",
            "fx_lilypad", "fx_lilypad_old", "prop_plant_closed", "prop_plant_open", "prop_reeds", "prop_hollowlog"
        };

        [MenuItem("Raranes/Generar arte del Nivel 3", false, 60)]
        public static void GenerateAll()
        {
            Directory.CreateDirectory(AssetFactory.TopDownDir);
            Save("tile_swamp_a", SwampTile(31, 0));
            Save("tile_swamp_b", SwampTile(32, 1));
            Save("tile_swamp_c", SwampTile(33, 2));
            Save("tile_mud", MudTile());
            Save("tile_water", WaterTile());
            Save("fx_lilypad", LilyPad(false));
            Save("fx_lilypad_old", LilyPad(true));
            Save("prop_plant_closed", Plant(false));
            Save("prop_plant_open", Plant(true));
            Save("prop_reeds", Reeds());
            Save("prop_hollowlog", HollowLog());
            Debug.Log("RARANES: arte del Nivel 3 generado.");
        }

        static void Save(string name, PixelCanvas c)
        {
            string path = $"{AssetFactory.TopDownDir}/{name}.png";
            Texture2D t = c.ToTexture();
            File.WriteAllBytes(path, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }

        static Color32 A(Color32 c, byte a) => new Color32(c.r, c.g, c.b, a);
        static float Rnd(System.Random r, float a, float b) => a + (float)r.NextDouble() * (b - a);

        static void WrapEllipse(PixelCanvas c, float x, float y, float rx, float ry, float ang, Color32 col)
        {
            for (int ox = -1; ox <= 1; ox++)
                for (int oy = -1; oy <= 1; oy++)
                {
                    float px = x + ox * c.W, py = y + oy * c.H;
                    if (px + rx + 3 < 0 || px - rx - 3 > c.W || py + ry + 3 < 0 || py - ry - 3 > c.H) continue;
                    c.FillRotatedEllipseAA(px, py, rx, ry, ang, col);
                }
        }

        static void WrapLine(PixelCanvas c, float x0, float y0, float x1, float y1, float th, Color32 col)
        {
            for (int ox = -1; ox <= 1; ox++)
                for (int oy = -1; oy <= 1; oy++)
                    c.LineAA(x0 + ox * c.W, y0 + oy * c.H, x1 + ox * c.W, y1 + oy * c.H, th, col);
        }

        // ------------------------------------------------------------------ baldosas (sin costuras)

        static PixelCanvas SwampTile(int seed, int variant)
        {
            var c = new PixelCanvas(128, 128);
            c.Clear(Moss);
            var r = new System.Random(seed);
            for (int i = 0; i < 24; i++)
                WrapEllipse(c, Rnd(r, 0, 128), Rnd(r, 0, 128), Rnd(r, 8, 22), Rnd(r, 5, 14), Rnd(r, 0, 3.14f),
                    A(r.NextDouble() < 0.5 ? MossDark : MossLight, 70));
            for (int i = 0; i < 10; i++)
                WrapEllipse(c, Rnd(r, 0, 128), Rnd(r, 0, 128), Rnd(r, 6, 14), Rnd(r, 4, 9), Rnd(r, 0, 3.14f), A(Violet, 40));
            for (int i = 0; i < 50; i++)
                WrapEllipse(c, Rnd(r, 0, 128), Rnd(r, 0, 128), 1.2f, 0.9f, 0f, A(r.NextDouble() < 0.5 ? MossDark : MossLight, 160));
            if (variant == 1)
            {
                // charquitos
                for (int i = 0; i < 3; i++)
                {
                    float x = Rnd(r, 16, 112), y = Rnd(r, 16, 112);
                    WrapEllipse(c, x, y, 9f, 5f, 0f, A(MudDark, 160));
                    WrapEllipse(c, x, y + 0.6f, 7.5f, 3.8f, 0f, A(Water, 220));
                    WrapEllipse(c, x - 2f, y + 1.4f, 3f, 1.2f, 0f, A(WaterLight, 200));
                }
            }
            else if (variant == 2)
            {
                // pasto alto del pantano
                for (int i = 0; i < 7; i++)
                {
                    float x = Rnd(r, 6, 122), y = Rnd(r, 6, 122);
                    for (int b = 0; b < 5; b++)
                        WrapLine(c, x, y, x + Rnd(r, -5, 5), y + Rnd(r, 6, 12), 1.4f, A(MossLight, 230));
                }
            }
            return c;
        }

        static PixelCanvas MudTile()
        {
            var c = new PixelCanvas(128, 128);
            c.Clear(Mud);
            var r = new System.Random(71);
            for (int i = 0; i < 26; i++)
                WrapEllipse(c, Rnd(r, 0, 128), Rnd(r, 0, 128), Rnd(r, 8, 22), Rnd(r, 5, 12), Rnd(r, 0, 3.14f),
                    A(r.NextDouble() < 0.5 ? MudDark : MudLight, 80));
            // burbujas y brillos húmedos
            for (int i = 0; i < 14; i++)
            {
                float x = Rnd(r, 0, 128), y = Rnd(r, 0, 128), s = Rnd(r, 1.6f, 3.4f);
                WrapEllipse(c, x, y, s + 0.8f, s * 0.8f + 0.8f, 0f, A(MudDark, 200));
                WrapEllipse(c, x - s * 0.3f, y + s * 0.3f, s * 0.45f, s * 0.35f, 0f, A(MudLight, 230));
            }
            for (int i = 0; i < 10; i++)
                WrapEllipse(c, Rnd(r, 0, 128), Rnd(r, 0, 128), Rnd(r, 5, 10), 1.2f, Rnd(r, -0.3f, 0.3f), A(PixelArt.Hex("#9a8466"), 110));
            return c;
        }

        static PixelCanvas WaterTile()
        {
            var c = new PixelCanvas(128, 128);
            c.Clear(Water);
            var r = new System.Random(88);
            for (int i = 0; i < 18; i++)
                WrapEllipse(c, Rnd(r, 0, 128), Rnd(r, 0, 128), Rnd(r, 12, 28), Rnd(r, 6, 12), 0f, A(WaterDark, 90));
            // ondas
            for (int i = 0; i < 12; i++)
            {
                float x = Rnd(r, 0, 128), y = Rnd(r, 0, 128), w = Rnd(r, 8, 18);
                WrapLine(c, x - w, y, x - w * 0.3f, y + 1.5f, 1.4f, A(WaterLight, 170));
                WrapLine(c, x - w * 0.3f, y + 1.5f, x + w * 0.4f, y, 1.4f, A(WaterLight, 170));
                WrapLine(c, x + w * 0.4f, y, x + w, y + 1.2f, 1.4f, A(WaterLight, 120));
            }
            // reflejo violeta del cielo
            for (int i = 0; i < 8; i++)
                WrapEllipse(c, Rnd(r, 0, 128), Rnd(r, 0, 128), Rnd(r, 10, 20), Rnd(r, 2, 4), 0f, A(Violet, 60));
            return c;
        }

        // ------------------------------------------------------------------ objetos

        static PixelCanvas LilyPad(bool old)
        {
            // Nenúfar visto desde arriba, con su muesca (120 px → 1.6 u)
            var c = new PixelCanvas(120, 120);
            Color32 body = old ? PadOld : Pad, dark = old ? PadOldDark : PadDark, light = old ? PixelArt.Hex("#c9c46a") : PadLight;
            c.FillEllipseAA(62f, 56f, 56f, 50f, A(Outline, 90), 4f);                 // sombra en el agua
            c.FillEllipseAA(60f, 60f, 56f, 52f, Outline);
            c.FillEllipseAA(60f, 60f, 53f, 49f, dark);
            c.FillEllipseAA(58f, 63f, 46f, 42f, body);
            c.FillEllipseAA(48f, 74f, 20f, 14f, A(light, 200));
            // muesca (cuña): se ve el agua
            for (int i = 0; i < 26; i++)
            {
                float t = i / 25f;
                c.LineAA(60f, 60f, 60f + 58f * Mathf.Cos(-0.35f + t * 0.5f), 60f + 54f * Mathf.Sin(-0.35f + t * 0.5f), 2.4f, Water);
            }
            // venas
            for (int i = 0; i < 7; i++)
            {
                float a = 0.5f + i * 0.78f;
                c.LineAA(60f, 60f, 60f + Mathf.Cos(a) * 42f, 60f + Mathf.Sin(a) * 38f, 1.2f, A(dark, 200));
            }
            if (old)
            {
                // grietas y manchas: este se hunde
                c.LineAA(40f, 40f, 58f, 52f, 1.6f, A(Outline, 200));
                c.LineAA(58f, 52f, 54f, 70f, 1.6f, A(Outline, 200));
                c.FillEllipseAA(80f, 78f, 8f, 6f, A(PixelArt.Hex("#6b5f2c"), 200));
                c.FillEllipseAA(36f, 62f, 6f, 5f, A(PixelArt.Hex("#6b5f2c"), 200));
            }
            else
            {
                // una florecita rosa
                c.FillEllipseAA(78f, 80f, 7f, 7f, Outline);
                c.FillEllipseAA(78f, 80f, 5.8f, 5.8f, PixelArt.Hex("#e8a3c4"));
                c.FillEllipseAA(78f, 80f, 2.2f, 2.2f, PixelArt.Hex("#f6e38a"));
            }
            return c;
        }

        static PixelCanvas Plant(bool open)
        {
            // Planta carnívora (120 × 150 px; el pie abajo al centro)
            var c = new PixelCanvas(120, 150);
            c.FillEllipseAA(60f, 10f, 30f, 8f, A(Outline, 90));
            // hojas de la base
            foreach (float s in new[] { -1f, 1f })
            {
                c.FillRotatedEllipseAA(60f + s * 22f, 20f, 24f, 9f, s * 0.35f, Outline);
                c.FillRotatedEllipseAA(60f + s * 22f, 20f, 21f, 7f, s * 0.35f, Stem);
            }
            // tallo
            c.FillCapsuleAA(60f, 14f, 60f, 70f, 7f, 6f, Outline);
            c.FillCapsuleAA(60f, 14f, 60f, 70f, 5f, 4.2f, Stem);
            if (!open)
            {
                // cabeza cerrada (como un capullo con dientes cruzados)
                c.FillEllipseAA(60f, 96f, 30f, 30f, Outline);
                c.FillEllipseAA(60f, 96f, 27f, 27f, MawDark);
                c.FillEllipseAA(56f, 102f, 20f, 18f, Maw);
                c.LineAA(36f, 96f, 84f, 96f, 2.4f, Outline);
                for (int i = 0; i < 6; i++)
                {
                    float x = 40f + i * 8f;
                    c.LineAA(x, 96f, x + 2f, i % 2 == 0 ? 101f : 91f, 2.4f, Tooth);
                }
                // manchas
                c.FillEllipseAA(48f, 110f, 3.4f, 3f, A(Tooth, 180));
                c.FillEllipseAA(70f, 108f, 2.6f, 2.4f, A(Tooth, 180));
            }
            else
            {
                // boca abierta: dos mandíbulas con dientes
                c.FillRotatedEllipseAA(60f, 118f, 34f, 16f, 0f, Outline);
                c.FillRotatedEllipseAA(60f, 118f, 31f, 13f, 0f, Maw);
                c.FillRotatedEllipseAA(60f, 80f, 34f, 16f, 0f, Outline);
                c.FillRotatedEllipseAA(60f, 80f, 31f, 13f, 0f, Maw);
                c.FillEllipseAA(60f, 99f, 24f, 14f, Outline);
                c.FillEllipseAA(60f, 99f, 21f, 11f, PixelArt.Hex("#3a1420"));
                for (int i = 0; i < 6; i++)
                {
                    float x = 38f + i * 8.8f;
                    c.LineAA(x, 110f, x + 2f, 102f, 2.6f, Tooth);
                    c.LineAA(x + 4f, 88f, x + 2f, 96f, 2.6f, Tooth);
                }
                c.FillEllipseAA(48f, 124f, 3f, 2.6f, A(Tooth, 180));
            }
            return c;
        }

        static PixelCanvas Reeds()
        {
            // Juncos con espadañas (140 × 170 px, pie abajo)
            var c = new PixelCanvas(140, 170);
            var r = new System.Random(404);
            c.FillEllipseAA(70f, 10f, 48f, 9f, A(Outline, 90));
            for (int i = 0; i < 13; i++)
            {
                float x = Rnd(r, 30, 110), h = Rnd(r, 80, 150), lean = Rnd(r, -16, 16);
                c.LineAA(x, 8f, x + lean, h, 4.4f, Outline);
                c.LineAA(x, 8f, x + lean, h, 2.8f, r.NextDouble() < 0.5 ? Reed : MossLight);
                if (i % 3 == 0)
                {
                    float cx = x + lean * 0.85f, cy = h * 0.86f;
                    c.FillCapsuleAA(cx, cy - 10f, cx + lean * 0.05f, cy + 10f, 5.2f, 5.2f, Outline);
                    c.FillCapsuleAA(cx, cy - 10f, cx + lean * 0.05f, cy + 10f, 3.8f, 3.8f, Cattail);
                }
            }
            for (int i = 0; i < 6; i++)
            {
                float x = Rnd(r, 30, 110);
                c.FillRotatedEllipseAA(x, 22f, 18f, 5f, Rnd(r, -0.6f, 0.6f), Outline);
                c.FillRotatedEllipseAA(x, 22f, 16f, 3.6f, Rnd(r, -0.6f, 0.6f), Reed);
            }
            return c;
        }

        static PixelCanvas HollowLog()
        {
            // Tronco hueco caído: la entrada al sauce hundido (260 × 150 px, pie abajo)
            var c = new PixelCanvas(260, 150);
            c.FillEllipseAA(130f, 16f, 116f, 14f, A(Outline, 100));
            c.FillCapsuleAA(40f, 62f, 210f, 62f, 50f, 50f, Outline);
            c.FillCapsuleAA(40f, 62f, 210f, 62f, 46f, 46f, Bark);
            for (int i = 0; i < 6; i++)
                c.LineAA(50f + i * 26f, 30f, 60f + i * 26f, 96f, 2f, A(BarkDark, 200));
            c.FillCapsuleAA(60f, 92f, 190f, 92f, 8f, 8f, A(BarkLight, 200));
            // boca del tronco (oscura) a la izquierda
            c.FillEllipseAA(46f, 62f, 34f, 46f, Outline);
            c.FillEllipseAA(46f, 62f, 30f, 42f, BarkLight);
            c.FillEllipseAA(46f, 62f, 22f, 34f, PixelArt.Hex("#140f10"));
            // musgo encima
            var r = new System.Random(9);
            for (int i = 0; i < 12; i++)
                c.FillEllipseAA(Rnd(r, 70, 205), Rnd(r, 98, 112), Rnd(r, 8, 16), Rnd(r, 5, 8), A(MossLight, 230));
            return c;
        }
    }
}
