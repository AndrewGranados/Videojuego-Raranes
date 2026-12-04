using System.IO;
using UnityEditor;
using UnityEngine;

namespace Raranes.EditorTools
{
    /// <summary>
    /// Arte del Nivel 4 (El territorio de Ssspencer), generado por código con el mismo estilo
    /// ilustrado del resto del arte de vista superior: formas suaves con contorno oscuro.
    /// Paleta del anochecer: tierra, gris roca y mudas de piel de víbora.
    /// Se escribe en Assets/Art/TopDown (TopDownImporter configura los sprites).
    /// </summary>
    public static class TerritoryArt
    {
        static readonly Color32 Outline = PixelArt.Hex("#2a1e18");
        static readonly Color32 Earth = PixelArt.Hex("#6e5a47");
        static readonly Color32 EarthDark = PixelArt.Hex("#574536");
        static readonly Color32 EarthLight = PixelArt.Hex("#86705a");
        static readonly Color32 Stone = PixelArt.Hex("#7f7d80");
        static readonly Color32 StoneDark = PixelArt.Hex("#5b5a60");
        static readonly Color32 StoneLight = PixelArt.Hex("#a3a1a3");
        static readonly Color32 DryGrass = PixelArt.Hex("#8c8456");
        static readonly Color32 Bark = PixelArt.Hex("#5a4a42");
        static readonly Color32 BarkDark = PixelArt.Hex("#3d322e");
        static readonly Color32 BarkLight = PixelArt.Hex("#76645a");
        static readonly Color32 Skin = PixelArt.Hex("#e6dcc0");
        static readonly Color32 SkinShade = PixelArt.Hex("#bfb393");
        static readonly Color32 Gold = PixelArt.Hex("#f2c650");
        static readonly Color32 GoldLight = PixelArt.Hex("#ffe58a");
        static readonly Color32 GoldDark = PixelArt.Hex("#c18f2c");
        static readonly Color32 AppleRed = PixelArt.Hex("#e0443a");

        public static readonly string[] Sprites =
        {
            "tile_earth_a", "tile_earth_b", "tile_earth_c", "tile_ledge", "tile_stonebridge",
            "fx_snaketrack", "fx_shedskin", "fx_ravine", "prop_deadtree", "prop_spire", "prop_cave", "prop_goldtree"
        };

        [MenuItem("Raranes/Generar arte del Nivel 4", false, 61)]
        public static void GenerateAll()
        {
            Directory.CreateDirectory(AssetFactory.TopDownDir);
            Save("tile_earth_a", EarthTile(41, 0));
            Save("tile_earth_b", EarthTile(42, 1));
            Save("tile_earth_c", EarthTile(43, 2));
            Save("tile_ledge", LedgeTile());
            Save("tile_stonebridge", StoneBridgeTile());
            Save("fx_snaketrack", SnakeTrack());
            Save("fx_shedskin", ShedSkin());
            Save("fx_ravine", Ravine());
            Save("prop_deadtree", DeadTree());
            Save("prop_spire", Spire());
            Save("prop_cave", Cave());
            Save("prop_goldtree", GoldTree());
            Debug.Log("RARANES: arte del Nivel 4 generado.");
        }

        public static readonly string[] FinalSprites = { "tile_thorns", "item_bigapple", "prop_bramble" };

        [MenuItem("Raranes/Generar arte del Nivel 5", false, 62)]
        public static void GenerateFinal()
        {
            Directory.CreateDirectory(AssetFactory.TopDownDir);
            Save("tile_thorns", ThornsTile());
            Save("item_bigapple", BigApple());
            Save("prop_bramble", Bramble());
            Debug.Log("RARANES: arte del Nivel 5 generado.");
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
        static Color32 Mix(Color32 a, Color32 b, float t) => Color32.Lerp(a, b, t);
        static float Rnd(System.Random r, float a, float b) => a + (float)r.NextDouble() * (b - a);

        // ------------------------------------------------------------------ baldosas (sin costuras)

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

        static PixelCanvas EarthTile(int seed, int variant)
        {
            var c = new PixelCanvas(128, 128);
            c.Clear(Earth);
            var r = new System.Random(seed);
            // manchas suaves de tierra
            for (int i = 0; i < 26; i++)
                WrapEllipse(c, Rnd(r, 0, 128), Rnd(r, 0, 128), Rnd(r, 8, 22), Rnd(r, 5, 14), Rnd(r, 0, 3.14f),
                    A(r.NextDouble() < 0.5 ? EarthDark : EarthLight, 60));
            // granitos
            for (int i = 0; i < 60; i++)
                WrapEllipse(c, Rnd(r, 0, 128), Rnd(r, 0, 128), 1.2f, 0.9f, 0f, A(r.NextDouble() < 0.5 ? EarthDark : EarthLight, 150));
            if (variant == 1)
            {
                // piedritas
                for (int i = 0; i < 7; i++)
                {
                    float x = Rnd(r, 8, 120), y = Rnd(r, 8, 120), s = Rnd(r, 3.5f, 6.5f);
                    WrapEllipse(c, x, y - 1.2f, s + 1.4f, s * 0.75f + 1.4f, 0f, A(Outline, 170));
                    WrapEllipse(c, x, y, s, s * 0.72f, 0f, Stone);
                    WrapEllipse(c, x - s * 0.25f, y + s * 0.25f, s * 0.5f, s * 0.3f, 0f, A(StoneLight, 200));
                }
            }
            else if (variant == 2)
            {
                // grietas de tierra seca y pasto seco
                for (int k = 0; k < 3; k++)
                {
                    float x = Rnd(r, 0, 128), y = Rnd(r, 0, 128);
                    for (int s = 0; s < 5; s++)
                    {
                        float nx = x + Rnd(r, -14, 14), ny = y + Rnd(r, -10, 10);
                        WrapLine(c, x, y, nx, ny, 1.6f, A(EarthDark, 220));
                        x = nx; y = ny;
                    }
                }
                for (int i = 0; i < 6; i++)
                {
                    float x = Rnd(r, 6, 122), y = Rnd(r, 6, 122);
                    for (int b = 0; b < 5; b++)
                        WrapLine(c, x, y, x + Rnd(r, -5, 5), y + Rnd(r, 5, 10), 1.3f, A(DryGrass, 230));
                }
            }
            return c;
        }

        static PixelCanvas LedgeTile()
        {
            var c = new PixelCanvas(128, 128);
            c.Clear(Stone);
            var r = new System.Random(77);
            for (int i = 0; i < 18; i++)
                WrapEllipse(c, Rnd(r, 0, 128), Rnd(r, 0, 128), Rnd(r, 10, 26), Rnd(r, 6, 14), Rnd(r, 0, 3.14f),
                    A(r.NextDouble() < 0.5 ? StoneDark : StoneLight, 70));
            // losas: grietas entre placas de roca
            WrapLine(c, 0, 40, 60, 46, 2f, A(Outline, 160));
            WrapLine(c, 60, 46, 128, 38, 2f, A(Outline, 160));
            WrapLine(c, 30, 46, 26, 128, 2f, A(Outline, 140));
            WrapLine(c, 92, 42, 98, 0, 2f, A(Outline, 140));
            WrapLine(c, 26, 96, 128, 104, 1.6f, A(Outline, 120));
            WrapLine(c, 0, 104, 26, 96, 1.6f, A(Outline, 120));
            for (int i = 0; i < 40; i++)
                WrapEllipse(c, Rnd(r, 0, 128), Rnd(r, 0, 128), 1.3f, 1f, 0f, A(StoneDark, 160));
            // musgo seco
            for (int i = 0; i < 5; i++)
                WrapEllipse(c, Rnd(r, 0, 128), Rnd(r, 0, 128), Rnd(r, 5, 10), Rnd(r, 3, 6), 0f, A(DryGrass, 120));
            return c;
        }

        static PixelCanvas StoneBridgeTile()
        {
            var c = new PixelCanvas(128, 128);
            c.Clear(StoneDark);
            var r = new System.Random(91);
            // adoquines en hileras (se repite hacia arriba y a los lados)
            for (int row = 0; row < 4; row++)
            {
                float y = row * 32f + 16f;
                float off = (row % 2) * 21f;
                for (int col = -1; col < 4; col++)
                {
                    float x = col * 42f + off + 21f;
                    float w = 17f + Rnd(r, -2, 2), h = 13f + Rnd(r, -1.5f, 1.5f);
                    WrapEllipse(c, x, y, w + 2f, h + 2f, 0f, A(Outline, 200));
                    WrapEllipse(c, x, y, w, h, 0f, Mix(Stone, EarthLight, Rnd(r, 0f, 0.35f)));
                    WrapEllipse(c, x - 4f, y + 4f, w * 0.6f, h * 0.45f, 0f, A(StoneLight, 150));
                }
            }
            return c;
        }

        // ------------------------------------------------------------------ marcas en el suelo

        static PixelCanvas SnakeTrack()
        {
            // Rastro ondulado que deja Ssspencer al arrastrarse (2 × 0.8 u)
            var c = new PixelCanvas(200, 80);
            for (int pass = 0; pass < 2; pass++)
            {
                Color32 col = pass == 0 ? A(EarthLight, 150) : A(PixelArt.Hex("#3a2c22"), 200);
                float th = pass == 0 ? 11f : 6f;
                float yo = pass == 0 ? 2f : 0f;
                float px = 10f, py = 40f;
                for (int i = 1; i <= 60; i++)
                {
                    float t = i / 60f;
                    float x = 10f + t * 180f;
                    float y = 40f + Mathf.Sin(t * Mathf.PI * 3f) * 22f * Mathf.Sin(t * Mathf.PI);
                    c.LineAA(px, py + yo, x, y + yo, th * (0.6f + 0.4f * Mathf.Sin(t * Mathf.PI)), col);
                    px = x; py = y;
                }
            }
            return c;
        }

        static PixelCanvas ShedSkin()
        {
            // Muda de piel de víbora: un tubo pálido, arrugado y semitransparente (1.6 × 1 u)
            var c = new PixelCanvas(160, 100);
            var r = new System.Random(13);
            var pts = new Vector2[40];
            for (int i = 0; i < pts.Length; i++)
            {
                float t = i / (float)(pts.Length - 1);
                pts[i] = new Vector2(18f + t * 120f, 50f + Mathf.Sin(t * Mathf.PI * 2.2f + 0.6f) * 26f * (1f - t * 0.3f));
            }
            for (int pass = 0; pass < 3; pass++)
            {
                for (int i = 1; i < pts.Length; i++)
                {
                    float t = i / (float)(pts.Length - 1);
                    float w = Mathf.Lerp(9f, 3f, t);
                    Color32 col = pass == 0 ? A(Outline, 120) : pass == 1 ? A(Skin, 215) : A(SkinShade, 150);
                    float ww = pass == 0 ? w + 2f : pass == 1 ? w : w * 0.35f;
                    Vector2 off = pass == 2 ? new Vector2(0f, -w * 0.35f) : Vector2.zero;
                    c.LineAA(pts[i - 1].x + off.x, pts[i - 1].y + off.y, pts[i].x + off.x, pts[i].y + off.y, ww * 2f, col);
                }
            }
            // escamas
            for (int i = 2; i < pts.Length - 2; i += 2)
            {
                float t = i / (float)(pts.Length - 1);
                float w = Mathf.Lerp(8f, 3f, t);
                c.FillRotatedEllipseAA(pts[i].x, pts[i].y + Rnd(r, -w * 0.4f, w * 0.4f), w * 0.45f, w * 0.3f, 0.6f, A(SkinShade, 170));
            }
            // la "cabeza" vacía de la muda
            c.FillEllipseAA(pts[0].x - 4f, pts[0].y, 11f, 8f, A(Outline, 120));
            c.FillEllipseAA(pts[0].x - 4f, pts[0].y, 9.5f, 6.5f, A(Skin, 220));
            c.FillEllipseAA(pts[0].x - 6f, pts[0].y + 1f, 2f, 1.6f, A(SkinShade, 220));
            return c;
        }

        static PixelCanvas Ravine()
        {
            // La grieta vista desde arriba: borde de tierra, pared de roca del otro lado iluminada
            // y oscuridad al fondo. Se repite a lo ancho sin costuras (256 × 520 px = 2.56 × 5.2 u).
            const int W = 256, H = 520;
            var c = new PixelCanvas(W, H);
            Color32 deep = PixelArt.Hex("#0b0809"), dim = PixelArt.Hex("#2b2329");
            float k = Mathf.PI * 2f / W;
            for (int x = 0; x < W; x++)
            {
                float top = 496f + 10f * Mathf.Sin(k * x * 2f) + 6f * Mathf.Sin(k * x * 5f + 1f);
                float bot = 30f + 8f * Mathf.Sin(k * x * 3f + 2f) + 5f * Mathf.Sin(k * x * 7f);
                float face = top - 150f + 18f * Mathf.Sin(k * x * 4f + 0.5f) + 8f * Mathf.Sin(k * x * 9f);
                for (int y = 0; y < H; y++)
                {
                    Color32 col;
                    if (y > top + 1.5f || y < bot - 1.5f) continue;
                    if (y > top - 4f || y < bot + 3f) col = Outline;                       // contorno
                    else if (y < bot + 12f) col = Mix(EarthDark, Outline, 0.35f);          // borde de acá
                    else if (y > face)
                    {
                        // pared de roca del otro lado, con estratos
                        float t = (top - y) / Mathf.Max(1f, top - face);
                        col = Mix(StoneLight, StoneDark, Mathf.Clamp01(t * 1.2f));
                        float strata = Mathf.Sin(y * 0.42f + Mathf.Sin(k * x * 3f) * 2f);
                        if (strata > 0.86f) col = Mix(col, Outline, 0.45f);
                        if (y > top - 12f) col = Mix(col, EarthLight, 0.6f);                // tierra del borde de allá
                    }
                    else
                    {
                        float t = Mathf.InverseLerp(bot, face, y);
                        col = Mix(deep, dim, Mathf.Pow(t, 1.6f));
                    }
                    float a = 1f;
                    if (y > top) a = 1f - (y - top) / 1.5f;
                    if (y < bot) a = 1f - (bot - y) / 1.5f;
                    c.Blend(x, y, col, a);
                }
            }
            // piedritas que cayeron y raíces secas colgando de la pared
            var r = new System.Random(66);
            for (int i = 0; i < 10; i++)
            {
                float x = Rnd(r, 0, W), y = Rnd(r, 380, 470);
                WrapEllipse(c, x, y, Rnd(r, 3, 6), Rnd(r, 2, 4), 0f, A(StoneLight, 200));
            }
            for (int i = 0; i < 5; i++)
            {
                float x = Rnd(r, 10, W - 10), y0 = 490f;
                c.LineAA(x, y0, x + Rnd(r, -8, 8), y0 - Rnd(r, 40, 90), 2f, A(BarkDark, 220));
            }
            return c;
        }

        // ------------------------------------------------------------------ props

        static void Branch(PixelCanvas c, System.Random r, float x, float y, float ang, float len, float w, int depth)
        {
            float x1 = x + Mathf.Cos(ang) * len, y1 = y + Mathf.Sin(ang) * len;
            c.FillCapsuleAA(x, y, x1, y1, w + 2.2f, w * 0.6f + 2.2f, Outline);
            c.FillCapsuleAA(x, y, x1, y1, w, w * 0.6f, Bark);
            c.FillCapsuleAA(x - w * 0.3f, y, x1 - w * 0.2f, y1, w * 0.35f, w * 0.2f, A(BarkLight, 200));
            if (depth <= 0 || w < 2.2f) return;
            int n = depth >= 2 ? 2 : (r.NextDouble() < 0.6 ? 2 : 1);
            for (int i = 0; i < n; i++)
            {
                float a = ang + (i == 0 ? Rnd(r, 0.35f, 0.75f) : -Rnd(r, 0.35f, 0.75f));
                Branch(c, r, x1, y1, a, len * Rnd(r, 0.55f, 0.75f), w * 0.62f, depth - 1);
            }
        }

        static PixelCanvas DeadTree()
        {
            // Árbol seco y retorcido del territorio (pivote abajo, 300 × 460 px, 120 px/u)
            var c = new PixelCanvas(300, 460);
            var r = new System.Random(404);
            c.FillEllipseAA(150f, 14f, 70f, 13f, new Color32(15, 12, 10, 80));
            // raíces
            c.FillCapsuleAA(150f, 30f, 96f, 10f, 13f, 4f, Outline);
            c.FillCapsuleAA(150f, 30f, 206f, 12f, 13f, 4f, Outline);
            c.FillCapsuleAA(150f, 30f, 96f, 10f, 11f, 2.5f, BarkDark);
            c.FillCapsuleAA(150f, 30f, 206f, 12f, 11f, 2.5f, BarkDark);
            // tronco con curva
            float x = 150f, y = 18f;
            float[] bend = { 0f, -10f, 6f, 14f, 4f };
            for (int i = 0; i < 4; i++)
            {
                float nx = 150f + bend[i + 1], ny = y + 62f;
                float w0 = 26f - i * 4f, w1 = 26f - (i + 1) * 4f;
                c.FillCapsuleAA(x, y, nx, ny, w0 + 3f, w1 + 3f, Outline);
                c.FillCapsuleAA(x, y, nx, ny, w0, w1, Bark);
                c.FillCapsuleAA(x - w0 * 0.35f, y, nx - w1 * 0.35f, ny, w0 * 0.3f, w1 * 0.3f, A(BarkLight, 210));
                c.FillCapsuleAA(x + w0 * 0.45f, y, nx + w1 * 0.45f, ny, w0 * 0.25f, w1 * 0.25f, A(BarkDark, 200));
                x = nx; y = ny;
            }
            // hueco en el tronco
            c.FillEllipseAA(146f, 120f, 9f, 13f, Outline);
            c.FillEllipseAA(146f, 120f, 6.5f, 10f, PixelArt.Hex("#1a1412"));
            // ramas desnudas
            Branch(c, r, x, y, Mathf.PI * 0.5f, 70f, 11f, 3);
            Branch(c, r, 158f, 200f, Mathf.PI * 0.18f, 74f, 9f, 2);
            Branch(c, r, 142f, 170f, Mathf.PI * 0.86f, 70f, 9f, 2);
            Branch(c, r, 150f, 250f, Mathf.PI * 0.7f, 56f, 7f, 2);
            return c;
        }

        static PixelCanvas Spire()
        {
            // Pilar de roca para la muralla (pivote abajo, 150 × 240 px, 100 px/u)
            var c = new PixelCanvas(150, 240);
            var r = new System.Random(808);
            c.FillEllipseAA(75f, 12f, 62f, 11f, new Color32(15, 12, 10, 90));
            Vector2[] lumps = { new Vector2(75, 60), new Vector2(60, 110), new Vector2(84, 150), new Vector2(70, 195) };
            float[] rad = { 56f, 44f, 36f, 26f };
            for (int i = 0; i < lumps.Length; i++) c.FillEllipseAA(lumps[i].x, lumps[i].y, rad[i] + 3f, rad[i] * 0.95f + 3f, Outline);
            for (int i = 0; i < lumps.Length; i++) c.FillEllipseAA(lumps[i].x, lumps[i].y, rad[i], rad[i] * 0.95f, Stone);
            for (int i = 0; i < lumps.Length; i++)
            {
                c.FillEllipseAA(lumps[i].x - rad[i] * 0.35f, lumps[i].y + rad[i] * 0.25f, rad[i] * 0.45f, rad[i] * 0.55f, A(StoneLight, 150));
                c.FillEllipseAA(lumps[i].x + rad[i] * 0.4f, lumps[i].y - rad[i] * 0.2f, rad[i] * 0.4f, rad[i] * 0.6f, A(StoneDark, 170));
            }
            for (int i = 0; i < 9; i++)
            {
                float x = Rnd(r, 30, 120), y = Rnd(r, 30, 200);
                c.LineAA(x, y, x + Rnd(r, -10, 10), y - Rnd(r, 6, 16), 1.6f, A(Outline, 150));
            }
            c.FillEllipseAA(70f, 20f, 50f, 9f, A(DryGrass, 160));
            return c;
        }

        static PixelCanvas Cave()
        {
            // Entrada de la cueva de las mudas: un montículo de roca con la boca oscura (260 × 190 px)
            var c = new PixelCanvas(260, 190);
            c.FillEllipseAA(130f, 14f, 120f, 14f, new Color32(15, 12, 10, 90));
            c.FillEllipseAA(130f, 82f, 122f, 78f, Outline);
            c.FillEllipseAA(130f, 82f, 118f, 74f, Stone);
            c.FillEllipseAA(80f, 70f, 56f, 52f, A(StoneDark, 120));
            c.FillEllipseAA(170f, 112f, 60f, 40f, A(StoneLight, 120));
            c.FillEllipseAA(120f, 140f, 40f, 16f, A(StoneLight, 90));
            // boca
            c.FillEllipseAA(130f, 46f, 50f, 46f, Outline);
            c.FillEllipseAA(130f, 46f, 46f, 42f, PixelArt.Hex("#120e10"));
            c.FillEllipseAA(130f, 70f, 34f, 16f, A(PixelArt.Hex("#2a2228"), 200));
            c.FillRect(70, 0, 120, 10, new Color32(0, 0, 0, 0));
            // piedras sueltas y mudas en la entrada
            c.FillEllipseAA(58f, 18f, 16f, 11f, Outline); c.FillEllipseAA(58f, 18f, 13f, 8.5f, Stone);
            c.FillEllipseAA(206f, 20f, 18f, 12f, Outline); c.FillEllipseAA(206f, 20f, 15f, 9.5f, Stone);
            c.FillEllipseAA(36f, 150f, 22f, 6f, A(DryGrass, 150));
            return c;
        }

        static PixelCanvas GoldTree()
        {
            // El gran árbol dorado de la Gran Manzana, visto a lo lejos (420 × 600 px)
            var c = new PixelCanvas(420, 600);
            var r = new System.Random(555);
            Color32 trunk = PixelArt.Hex("#8a5f34"), trunkL = PixelArt.Hex("#b07c45");
            c.FillCapsuleAA(210f, 10f, 200f, 300f, 44f, 26f, Outline);
            c.FillCapsuleAA(210f, 10f, 200f, 300f, 40f, 22f, trunk);
            c.FillCapsuleAA(196f, 10f, 190f, 290f, 12f, 7f, A(trunkL, 220));
            c.FillCapsuleAA(205f, 220f, 120f, 330f, 16f, 8f, trunk);
            c.FillCapsuleAA(205f, 220f, 300f, 340f, 16f, 8f, trunk);
            Vector2[] crown =
            {
                new Vector2(210, 430), new Vector2(120, 380), new Vector2(300, 385), new Vector2(150, 480),
                new Vector2(275, 485), new Vector2(210, 520), new Vector2(90, 440), new Vector2(330, 445)
            };
            foreach (var p in crown) c.FillEllipseAA(p.x, p.y, 96f, 82f, Outline);
            foreach (var p in crown) c.FillEllipseAA(p.x, p.y, 92f, 78f, GoldDark);
            foreach (var p in crown) c.FillEllipseAA(p.x - 10f, p.y + 12f, 76f, 62f, Gold);
            foreach (var p in crown) c.FillEllipseAA(p.x - 24f, p.y + 26f, 40f, 30f, A(GoldLight, 220));
            // manzanas brillantes
            for (int i = 0; i < 16; i++)
            {
                float a = Rnd(r, 0f, Mathf.PI * 2f), d = Rnd(r, 30f, 150f);
                float x = 210f + Mathf.Cos(a) * d * 1.15f, y = 450f + Mathf.Sin(a) * d * 0.62f;
                c.FillEllipseAA(x, y, 11f, 11f, Outline);
                c.FillEllipseAA(x, y, 9f, 9f, AppleRed);
                c.FillEllipseAA(x - 3f, y + 3f, 3f, 3f, A(Color.white, 200));
            }
            return c;
        }

        // ------------------------------------------------------------------ Nivel 5 — La gran manzana

        static readonly Color32 Thorn = PixelArt.Hex("#2f4a2c");
        static readonly Color32 ThornDark = PixelArt.Hex("#1e3020");
        static readonly Color32 ThornLight = PixelArt.Hex("#4f6b3a");
        static readonly Color32 Spike = PixelArt.Hex("#d9cfa8");
        static readonly Color32 Berry = PixelArt.Hex("#7a2440");

        static void ThornVine(PixelCanvas c, System.Random r, float x, float y, float ang, int segs, bool wrap)
        {
            for (int s = 0; s < segs; s++)
            {
                ang += Rnd(r, -0.6f, 0.6f);
                float nx = x + Mathf.Cos(ang) * 12f, ny = y + Mathf.Sin(ang) * 12f;
                if (wrap) { WrapLine(c, x, y - 1f, nx, ny - 1f, 4.2f, A(Outline, 200)); WrapLine(c, x, y, nx, ny, 3f, ThornLight); }
                else { c.LineAA(x, y - 1f, nx, ny - 1f, 4.2f, A(Outline, 200)); c.LineAA(x, y, nx, ny, 3f, ThornLight); }
                // espina
                float sa = ang + (s % 2 == 0 ? 1.4f : -1.4f);
                float sx = nx + Mathf.Cos(sa) * 5f, sy = ny + Mathf.Sin(sa) * 5f;
                if (wrap) WrapLine(c, nx, ny, sx, sy, 1.4f, Spike); else c.LineAA(nx, ny, sx, sy, 1.4f, Spike);
                x = nx; y = ny;
            }
        }

        static PixelCanvas ThornsTile()
        {
            // Zarzal espeso: no se puede atravesar (baldosa sin costuras)
            var c = new PixelCanvas(128, 128);
            c.Clear(ThornDark);
            var r = new System.Random(505);
            for (int i = 0; i < 22; i++)
                WrapEllipse(c, Rnd(r, 0, 128), Rnd(r, 0, 128), Rnd(r, 10, 22), Rnd(r, 8, 16), Rnd(r, 0, 3.14f),
                    A(r.NextDouble() < 0.5 ? Thorn : ThornLight, 120));
            for (int i = 0; i < 9; i++)
                ThornVine(c, r, Rnd(r, 0, 128), Rnd(r, 0, 128), Rnd(r, 0, 6.28f), 7, true);
            for (int i = 0; i < 10; i++)
            {
                float x = Rnd(r, 0, 128), y = Rnd(r, 0, 128);
                WrapEllipse(c, x, y, 3.2f, 3.2f, 0f, A(Outline, 200));
                WrapEllipse(c, x, y, 2.4f, 2.4f, 0f, Berry);
            }
            return c;
        }

        static PixelCanvas Bramble()
        {
            // Mata de zarza suelta (cierra el camino en la fase 1; 1.6 × 1.4 u)
            var c = new PixelCanvas(160, 140);
            var r = new System.Random(808);
            c.FillEllipseAA(80f, 14f, 70f, 12f, A(Outline, 90));
            Vector2[] blobs = { new Vector2(45, 50), new Vector2(110, 52), new Vector2(78, 80), new Vector2(60, 100), new Vector2(102, 96) };
            foreach (var p in blobs) c.FillEllipseAA(p.x, p.y, 40f, 34f, Outline);
            foreach (var p in blobs) c.FillEllipseAA(p.x, p.y, 37f, 31f, Thorn);
            foreach (var p in blobs) c.FillEllipseAA(p.x - 8f, p.y + 8f, 22f, 16f, A(ThornLight, 200));
            for (int i = 0; i < 6; i++) ThornVine(c, r, Rnd(r, 30, 130), Rnd(r, 30, 110), Rnd(r, 0, 6.28f), 5, false);
            for (int i = 0; i < 7; i++)
            {
                float x = Rnd(r, 30, 130), y = Rnd(r, 40, 115);
                c.FillEllipseAA(x, y, 4f, 4f, Outline);
                c.FillEllipseAA(x, y, 3f, 3f, Berry);
            }
            return c;
        }

        static PixelCanvas BigApple()
        {
            // La Gran Manzana: dorada, enorme y brillante (128 px → 1.6 u)
            var c = new PixelCanvas(128, 128);
            Color32 body = PixelArt.Hex("#f0b437"), bodyD = PixelArt.Hex("#c27a1e"), bodyL = PixelArt.Hex("#ffe17a");
            // halo
            c.FillEllipseAA(64f, 58f, 62f, 60f, A(GoldLight, 50), 8f);
            // cuerpo (dos lóbulos)
            c.FillEllipseAA(48f, 54f, 36f, 40f, Outline);
            c.FillEllipseAA(80f, 54f, 36f, 40f, Outline);
            c.FillEllipseAA(48f, 54f, 33f, 37f, bodyD);
            c.FillEllipseAA(80f, 54f, 33f, 37f, bodyD);
            c.FillEllipseAA(46f, 58f, 28f, 32f, body);
            c.FillEllipseAA(76f, 58f, 28f, 32f, body);
            c.FillEllipseAA(40f, 68f, 13f, 17f, A(bodyL, 230));
            c.FillEllipseAA(36f, 76f, 5f, 7f, A(Color.white, 230));
            // hendidura y tallo
            c.FillEllipseAA(64f, 88f, 9f, 5f, A(bodyD, 255));
            c.FillCapsuleAA(64f, 86f, 68f, 112f, 4f, 3f, Outline);
            c.FillCapsuleAA(64f, 86f, 68f, 111f, 2.6f, 1.8f, PixelArt.Hex("#6b4a2a"));
            // hoja
            c.FillRotatedEllipseAA(84f, 104f, 16f, 7f, 0.5f, Outline);
            c.FillRotatedEllipseAA(84f, 104f, 14f, 5.5f, 0.5f, PixelArt.Hex("#5da04a"));
            c.LineAA(72f, 98f, 94f, 110f, 1.2f, PixelArt.Hex("#3f7a35"));
            // destellos
            foreach (var p in new[] { new Vector2(98, 40), new Vector2(22, 34), new Vector2(104, 82) })
            {
                c.LineAA(p.x - 5f, p.y, p.x + 5f, p.y, 1.4f, A(Color.white, 220));
                c.LineAA(p.x, p.y - 5f, p.x, p.y + 5f, 1.4f, A(Color.white, 220));
            }
            return c;
        }
    }
}
