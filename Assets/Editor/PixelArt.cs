using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Raranes.EditorTools
{
    public class PixelCanvas
    {
        public readonly int W;
        public readonly int H;
        public readonly Color32[] P;

        public PixelCanvas(int w, int h)
        {
            W = w;
            H = h;
            P = new Color32[w * h];
        }

        public void Clear(Color32 c)
        {
            for (int i = 0; i < P.Length; i++) P[i] = c;
        }

        public void Set(int x, int y, Color32 c)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return;
            P[y * W + x] = c;
        }

        public Color32 Get(int x, int y)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return new Color32(0, 0, 0, 0);
            return P[y * W + x];
        }

        public void FillRect(int x, int y, int w, int h, Color32 c)
        {
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                    Set(x + i, y + j, c);
        }

        public void Rect(int x, int y, int w, int h, Color32 c)
        {
            for (int i = 0; i < w; i++) { Set(x + i, y, c); Set(x + i, y + h - 1, c); }
            for (int j = 0; j < h; j++) { Set(x, y + j, c); Set(x + w - 1, y + j, c); }
        }

        public void FillEllipse(int cx, int cy, int rx, int ry, Color32 c)
        {
            for (int y = -ry; y <= ry; y++)
                for (int x = -rx; x <= rx; x++)
                {
                    float nx = (float)x / Mathf.Max(1, rx);
                    float ny = (float)y / Mathf.Max(1, ry);
                    if (nx * nx + ny * ny <= 1f) Set(cx + x, cy + y, c);
                }
        }

        public void Line(int x0, int y0, int x1, int y1, Color32 c)
        {
            int dx = Mathf.Abs(x1 - x0);
            int sx = x0 < x1 ? 1 : -1;
            int dy = -Mathf.Abs(y1 - y0);
            int sy = y0 < y1 ? 1 : -1;
            int err = dx + dy;

            while (true)
            {
                Set(x0, y0, c);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x0 += sx; }
                if (e2 <= dx) { err += dx; y0 += sy; }
            }
        }

        public void Blit(PixelCanvas src, int ox, int oy)
        {
            for (int y = 0; y < src.H; y++)
                for (int x = 0; x < src.W; x++)
                {
                    Color32 c = src.Get(x, y);
                    if (c.a > 0) Set(ox + x, oy + y, c);
                }
        }

        // ---------------- Dibujo suave para arte ilustrado HD ----------------

        public void Blend(int x, int y, Color32 c, float alpha = 1f)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return;
            float sa = (c.a / 255f) * Mathf.Clamp01(alpha);
            if (sa <= 0.0001f) return;

            Color32 d = P[y * W + x];
            float da = d.a / 255f;
            float oa = sa + da * (1f - sa);
            if (oa <= 0.0001f) { P[y * W + x] = new Color32(0, 0, 0, 0); return; }

            float r = (c.r * sa + d.r * da * (1f - sa)) / oa;
            float g = (c.g * sa + d.g * da * (1f - sa)) / oa;
            float b = (c.b * sa + d.b * da * (1f - sa)) / oa;
            P[y * W + x] = new Color32(
                (byte)Mathf.Clamp(Mathf.RoundToInt(r), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(g), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(b), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(oa * 255f), 0, 255));
        }

        public void FillEllipseAA(float cx, float cy, float rx, float ry, Color32 c, float feather = 1f)
        {
            FillRotatedEllipseAA(cx, cy, rx, ry, 0f, c, feather);
        }

        public void FillRotatedEllipseAA(float cx, float cy, float rx, float ry, float angle, Color32 c, float feather = 1f)
        {
            if (rx <= 0f || ry <= 0f) return;

            float ca = Mathf.Cos(angle);
            float sa = Mathf.Sin(angle);
            float reach = Mathf.Max(rx, ry) + feather + 2f;
            int x0 = Mathf.FloorToInt(cx - reach);
            int x1 = Mathf.CeilToInt(cx + reach);
            int y0 = Mathf.FloorToInt(cy - reach);
            int y1 = Mathf.CeilToInt(cy + reach);
            float minR = Mathf.Max(0.75f, Mathf.Min(rx, ry));

            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - cx;
                    float dy = y + 0.5f - cy;
                    float u = dx * ca + dy * sa;
                    float v = -dx * sa + dy * ca;
                    float f = (u * u) / (rx * rx) + (v * v) / (ry * ry);
                    float edge = (1f - f) * minR;
                    float a = Mathf.Clamp01(edge / Mathf.Max(0.01f, feather) + 0.5f);
                    if (a > 0f) Blend(x, y, c, a);
                }
        }

        public void FillCapsuleAA(float x0, float y0, float x1, float y1, float r0, float r1, Color32 c, float feather = 1f)
        {
            float dx = x1 - x0;
            float dy = y1 - y0;
            float len2 = dx * dx + dy * dy;
            float maxR = Mathf.Max(r0, r1) + feather + 2f;

            int bx0 = Mathf.FloorToInt(Mathf.Min(x0, x1) - maxR);
            int bx1 = Mathf.CeilToInt(Mathf.Max(x0, x1) + maxR);
            int by0 = Mathf.FloorToInt(Mathf.Min(y0, y1) - maxR);
            int by1 = Mathf.CeilToInt(Mathf.Max(y0, y1) + maxR);

            for (int y = by0; y <= by1; y++)
                for (int x = bx0; x <= bx1; x++)
                {
                    float px = x + 0.5f;
                    float py = y + 0.5f;
                    float t = len2 > 0.0001f ? ((px - x0) * dx + (py - y0) * dy) / len2 : 0f;
                    t = Mathf.Clamp01(t);
                    float cx = x0 + dx * t;
                    float cy = y0 + dy * t;
                    float r = Mathf.Lerp(r0, r1, t);
                    float d = Mathf.Sqrt((px - cx) * (px - cx) + (py - cy) * (py - cy));
                    float a = Mathf.Clamp01((r - d) / Mathf.Max(0.01f, feather) + 0.5f);
                    if (a > 0f) Blend(x, y, c, a);
                }
        }

        public void LineAA(float x0, float y0, float x1, float y1, float thickness, Color32 c)
        {
            FillCapsuleAA(x0, y0, x1, y1, thickness * 0.5f, thickness * 0.5f, c);
        }

        public Texture2D ToTexture()
        {
            Texture2D t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            t.SetPixels32(P);
            t.Apply();
            t.filterMode = FilterMode.Point;
            t.wrapMode = TextureWrapMode.Clamp;
            return t;
        }
    }

    /// <summary>
    /// Genera todo el arte del proyecto de forma reproducible (sin recursos externos).
    /// Personajes: spritesheets con rejilla documentada. Escenario/UI: sprites individuales.
    /// </summary>
    public static class PixelArt
    {
        public const int PPU = 16;
        public const float HD = 64f;

        public static Color32 Hex(string hex)
        {
            hex = hex.TrimStart('#');
            byte r = Convert.ToByte(hex.Substring(0, 2), 16);
            byte g = Convert.ToByte(hex.Substring(2, 2), 16);
            byte b = Convert.ToByte(hex.Substring(4, 2), 16);
            byte a = hex.Length >= 8 ? Convert.ToByte(hex.Substring(6, 2), 16) : (byte)255;
            return new Color32(r, g, b, a);
        }

        public static void GenerateAll()
        {
            EnsureDirs();

            PixelArtHD.GenerateAll();

            CreateSprite("Assets/Art/UI/Panel.png", Panel(Hex("#3a2a1e"), Hex("#c9a26b")), new Vector2(0.5f, 0.5f), true, new Vector4(8, 8, 8, 8));
            CreateSprite("Assets/Art/UI/Button.png", Panel(Hex("#5a4230"), Hex("#e0b878")), new Vector2(0.5f, 0.5f), true, new Vector4(8, 8, 8, 8));

            var white = new PixelCanvas(1, 1);
            white.Clear(new Color32(255, 255, 255, 255));
            CreateSprite("Assets/Art/UI/White.png", white, new Vector2(0.5f, 0.5f), false);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("RARANES: arte ilustrado HD generado.");
        }

        static void EnsureDirs()
        {
            Directory.CreateDirectory("Assets/Art/Characters");
            Directory.CreateDirectory("Assets/Art/Items");
            Directory.CreateDirectory("Assets/Art/Environment");
            Directory.CreateDirectory("Assets/Art/Backgrounds");
            Directory.CreateDirectory("Assets/Art/UI");
        }

        static void WritePng(string path, PixelCanvas canvas)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            Texture2D tex = canvas.ToTexture();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }

        public static Sprite[] CreateSpritesheet(string path, List<PixelCanvas> frames, int frameW, int frameH,
            string[] names, Vector2 pivot, int columns)
        {
            return CreateSpritesheet(path, frames, frameW, frameH, names, pivot, columns, PPU, FilterMode.Point);
        }

        public static Sprite[] CreateSpritesheet(string path, List<PixelCanvas> frames, int frameW, int frameH,
            string[] names, Vector2 pivot, int columns, float ppu, FilterMode filter)
        {
            int rows = Mathf.CeilToInt(frames.Count / (float)columns);
            PixelCanvas sheet = new PixelCanvas(frameW * columns, frameH * rows);
            sheet.Clear(new Color32(0, 0, 0, 0));

            for (int i = 0; i < frames.Count; i++)
            {
                int col = i % columns;
                int row = i / columns;
                sheet.Blit(frames[i], col * frameW, (rows - 1 - row) * frameH);
            }

            WritePng(path, sheet);

            TextureImporter ti = (TextureImporter)AssetImporter.GetAtPath(path);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Multiple;
            ti.spritePixelsPerUnit = ppu;
            ti.filterMode = filter;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.maxTextureSize = 4096;
            ti.isReadable = false;

            SpriteMetaData[] metas = new SpriteMetaData[frames.Count];
            for (int i = 0; i < frames.Count; i++)
            {
                int col = i % columns;
                int row = i / columns;
                metas[i] = new SpriteMetaData
                {
                    name = names[i],
                    rect = new Rect(col * frameW, (rows - 1 - row) * frameH, frameW, frameH),
                    alignment = (int)SpriteAlignment.Custom,
                    pivot = pivot
                };
            }

            ti.spritesheet = metas;
            ti.SaveAndReimport();
            AssetDatabase.Refresh();

            var all = AssetDatabase.LoadAllAssetsAtPath(path);
            var dict = new Dictionary<string, Sprite>();
            foreach (UnityEngine.Object o in all)
            {
                Sprite s = o as Sprite;
                if (s != null) dict[s.name] = s;
            }

            Sprite[] result = new Sprite[frames.Count];
            for (int i = 0; i < frames.Count; i++)
            {
                if (!dict.TryGetValue(names[i], out result[i]))
                    Debug.LogError($"RARANES: no se encontro el sprite '{names[i]}' en {path}");
            }

            return result;
        }

        public static Sprite CreateSprite(string path, PixelCanvas canvas, Vector2 pivot, bool fullRect, Vector4 border = default)
        {
            return CreateSprite(path, canvas, pivot, fullRect, PPU, FilterMode.Point, border);
        }

        public static Sprite CreateSprite(string path, PixelCanvas canvas, Vector2 pivot, bool fullRect,
            float ppu, FilterMode filter, Vector4 border = default)
        {
            WritePng(path, canvas);

            TextureImporter ti = (TextureImporter)AssetImporter.GetAtPath(path);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = ppu;
            ti.filterMode = filter;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.maxTextureSize = 4096;
            ti.isReadable = false;

            TextureImporterSettings ts = new TextureImporterSettings();
            ti.ReadTextureSettings(ts);
            ts.spriteAlignment = (int)SpriteAlignment.Custom;
            ts.spritePivot = pivot;
            ts.spriteMeshType = fullRect ? SpriteMeshType.FullRect : SpriteMeshType.Tight;
            ts.spriteBorder = border;
            ti.SetTextureSettings(ts);
            ti.SaveAndReimport();
            AssetDatabase.Refresh();

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // ---------------- Personajes ----------------

        static PixelCanvas NicoFrame(int bodyBob, int headBob, int footPhase, bool hurt, bool hide = false)
        {
            PixelCanvas c = new PixelCanvas(20, 24);
            Color32 outl = Hex("#2b1d16");
            Color32 fur = Hex("#f4e4c1");
            Color32 shade = Hex("#d9c39a");
            Color32 pink = Hex("#e89a9a");
            Color32 eye = Hex("#1c1c1c");
            Color32 nose = Hex("#c96a6a");

            int bodyY = 4 + bodyBob;
            int headY = 13 + headBob;

            c.FillEllipse(3, bodyY + 4, 2, 2, outl);
            c.FillEllipse(3, bodyY + 4, 1, 1, fur);

            c.FillEllipse(6 + footPhase, 2, 3, 2, outl);
            c.FillEllipse(6 + footPhase, 2, 2, 1, fur);
            c.FillEllipse(13 - footPhase, 2, 3, 2, outl);
            c.FillEllipse(13 - footPhase, 2, 2, 1, fur);

            c.FillEllipse(10, bodyY + 5, 7, 8, outl);
            c.FillEllipse(10, bodyY + 5, 6, 7, fur);
            c.FillEllipse(10, bodyY + 3, 4, 4, shade);

            c.FillEllipse(11, headY, 7, 6, outl);
            c.FillEllipse(11, headY, 6, 5, fur);

            if (!hide)
            {
                c.FillEllipse(6, headY + 6, 2, 3, outl);
                c.FillEllipse(6, headY + 6, 1, 2, fur);
                c.FillEllipse(6, headY + 6, 1, 1, pink);

                c.FillEllipse(14, headY + 6, 2, 3, outl);
                c.FillEllipse(14, headY + 6, 1, 2, fur);
                c.FillEllipse(14, headY + 6, 1, 1, pink);
            }
            else
            {
                c.FillEllipse(6, headY + 3, 2, 2, outl);
                c.FillEllipse(6, headY + 3, 1, 1, fur);
                c.FillEllipse(14, headY + 3, 2, 2, outl);
                c.FillEllipse(14, headY + 3, 1, 1, fur);
            }

            if (hurt)
            {
                c.Line(14, headY - 1, 16, headY + 1, eye);
                c.Line(16, headY - 1, 14, headY + 1, eye);
            }
            else
            {
                c.FillRect(14, headY, 2, 2, eye);
                c.Set(14, headY + 1, Hex("#ffffff"));
            }

            c.Set(17, headY - 2, nose);
            c.Set(16, headY - 2, nose);
            c.Set(16, headY - 3, outl);

            return c;
        }

        static PixelCanvas SnakeFrame(float phase, int headLift, bool mouthOpen)
        {
            PixelCanvas c = new PixelCanvas(32, 24);
            Color32 outl = Hex("#22301b");
            Color32 body = Hex("#4e8b3a");
            Color32 body2 = Hex("#6fb24d");
            Color32 belly = Hex("#d7c46a");
            Color32 eye = Hex("#f2d14a");
            Color32 pupil = Hex("#1c1c1c");
            Color32 tongue = Hex("#d64b4b");
            Color32 spot = Hex("#3a6b2a");

            for (int x = 2; x <= 24; x++)
            {
                int y = 5 + Mathf.RoundToInt(Mathf.Sin(x * 0.5f + phase) * 1.5f);
                c.FillEllipse(x, y, 2, 2, outl);
            }

            for (int x = 3; x <= 23; x++)
            {
                int y = 5 + Mathf.RoundToInt(Mathf.Sin(x * 0.5f + phase) * 1.5f);
                c.FillEllipse(x, y, 1, 1, body);
            }

            for (int x = 3; x <= 23; x += 2)
            {
                int y = 5 + Mathf.RoundToInt(Mathf.Sin(x * 0.5f + phase) * 1.5f) - 1;
                c.Set(x, y, belly);
            }

            for (int x = 6; x <= 20; x += 5)
            {
                int y = 5 + Mathf.RoundToInt(Mathf.Sin(x * 0.5f + phase) * 1.5f) + 1;
                c.Set(x, y, spot);
                c.Set(x + 1, y, spot);
            }

            c.FillEllipse(1, 5, 1, 1, outl);

            int hx = 25;
            int hy = 8 + headLift;
            c.FillEllipse(23, 6 + headLift / 2, 2, 3, outl);
            c.FillEllipse(23, 6 + headLift / 2, 1, 2, body);

            c.FillEllipse(hx, hy, 5, 4, outl);
            c.FillEllipse(hx, hy, 4, 3, body);
            c.FillEllipse(hx + 1, hy - 1, 3, 2, body2);

            c.FillEllipse(hx + 1, hy + 1, 2, 2, eye);
            c.Set(hx + 1, hy + 1, pupil);
            c.Set(hx + 2, hy + 1, pupil);

            if (mouthOpen)
            {
                c.Line(hx + 3, hy - 2, hx + 6, hy - 1, outl);
                c.Line(hx + 3, hy - 3, hx + 6, hy - 2, outl);
                c.Set(hx + 7, hy - 2, tongue);
                c.Set(hx + 8, hy - 2, tongue);
            }
            else
            {
                c.Line(hx + 3, hy - 2, hx + 5, hy - 2, outl);
            }

            c.Set(hx + 3, hy + 2, outl);
            return c;
        }

        static PixelCanvas FrogFrame(bool blink, bool recover)
        {
            PixelCanvas c = new PixelCanvas(16, 16);
            Color32 outl = Hex("#24401f");
            Color32 body = Hex("#7bbf4a");
            Color32 body2 = Hex("#5a9e34");
            Color32 belly = Hex("#cfe8a8");
            Color32 eyeW = Hex("#f4f4e8");
            Color32 pupil = Hex("#1c1c1c");
            Color32 mouth = Hex("#3a5a2a");

            c.FillEllipse(3, 2, 2, 2, outl);
            c.FillEllipse(3, 2, 1, 1, body2);
            c.FillEllipse(12, 2, 2, 2, outl);
            c.FillEllipse(12, 2, 1, 1, body2);

            c.FillEllipse(8, 5, 6, 4, outl);
            c.FillEllipse(8, 5, 5, 3, body);
            c.FillEllipse(8, 4, 3, 2, belly);

            c.FillEllipse(8, 9, 6, 4, outl);
            c.FillEllipse(8, 9, 5, 3, body);

            c.FillEllipse(5, 11, 2, 2, outl);
            c.FillEllipse(5, 11, 1, 1, eyeW);
            c.FillEllipse(11, 11, 2, 2, outl);
            c.FillEllipse(11, 11, 1, 1, eyeW);

            if (!blink)
            {
                c.Set(5, 11, pupil);
                c.Set(11, 11, pupil);
            }
            else
            {
                c.Line(4, 11, 6, 11, outl);
                c.Line(10, 11, 12, 11, outl);
            }

            if (recover) c.Line(6, 7, 10, 7, mouth);
            else c.Line(7, 7, 9, 7, mouth);

            c.Set(4, 8, body2);
            c.Set(12, 8, body2);
            return c;
        }

        // ---------------- Escenario ----------------

        static PixelCanvas GroundTile()
        {
            PixelCanvas c = new PixelCanvas(16, 16);
            Color32 dirt = Hex("#6b4a2f");
            Color32 dirtDark = Hex("#4e3522");
            Color32 grass = Hex("#4f9e3a");
            Color32 grassLight = Hex("#6fbf4a");
            Color32 grassDark = Hex("#3c7a2c");

            c.Clear(dirt);
            int[] xs = { 2, 6, 10, 13, 4, 8, 12, 1, 7, 14 };
            int[] ys = { 2, 5, 1, 4, 7, 3, 6, 8, 0, 9 };
            for (int i = 0; i < xs.Length; i++) c.Set(xs[i], ys[i], dirtDark);

            c.FillRect(0, 11, 16, 5, grass);
            c.FillRect(0, 14, 16, 2, grassLight);
            for (int x = 0; x < 16; x += 3)
            {
                c.Set(x, 10, grassLight);
                c.Set(x + 1, 11, grassDark);
            }

            return c;
        }

        static PixelCanvas PlatformTile()
        {
            PixelCanvas c = new PixelCanvas(16, 8);
            Color32 dirt = Hex("#6b4a2f");
            Color32 dirtDark = Hex("#4e3522");
            Color32 grass = Hex("#4f9e3a");
            Color32 grassLight = Hex("#6fbf4a");

            c.Clear(dirt);
            c.Set(3, 2, dirtDark);
            c.Set(9, 1, dirtDark);
            c.Set(12, 3, dirtDark);
            c.FillRect(0, 5, 16, 3, grass);
            c.FillRect(0, 7, 16, 1, grassLight);
            c.Set(2, 4, grassLight);
            c.Set(7, 4, grassLight);
            c.Set(12, 4, grassLight);
            return c;
        }

        static PixelCanvas Tree()
        {
            PixelCanvas c = new PixelCanvas(48, 64);
            Color32 trunk = Hex("#7a5230");
            Color32 trunkDark = Hex("#5a3a22");
            Color32 leafDark = Hex("#2f6b33");
            Color32 leaf = Hex("#3f8a3f");
            Color32 leafLight = Hex("#5aa84f");

            c.FillRect(21, 0, 6, 32, trunk);
            c.FillRect(24, 0, 3, 32, trunkDark);
            c.FillRect(18, 0, 4, 4, trunkDark);
            c.FillRect(27, 0, 4, 4, trunkDark);

            c.FillEllipse(24, 42, 18, 16, leafDark);
            c.FillEllipse(12, 36, 12, 12, leafDark);
            c.FillEllipse(36, 36, 12, 12, leafDark);
            c.FillEllipse(24, 52, 12, 11, leafDark);

            c.FillEllipse(24, 43, 16, 14, leaf);
            c.FillEllipse(12, 37, 10, 10, leaf);
            c.FillEllipse(36, 37, 10, 10, leaf);
            c.FillEllipse(24, 53, 10, 9, leaf);

            c.FillEllipse(19, 47, 6, 5, leafLight);
            c.FillEllipse(32, 40, 5, 4, leafLight);
            c.FillEllipse(14, 34, 4, 3, leafLight);

            return c;
        }

        static PixelCanvas Bush(bool hide)
        {
            PixelCanvas c = new PixelCanvas(40, 24);
            Color32 outl = Hex("#24401f");
            Color32 leaf = Hex("#3f8a3f");
            Color32 leafLight = Hex("#5aa84f");
            Color32 berry = Hex("#d64b4b");
            Color32 dark = Hex("#2b1d16");

            c.FillEllipse(10, 8, 10, 8, outl);
            c.FillEllipse(20, 10, 11, 9, outl);
            c.FillEllipse(30, 8, 10, 8, outl);

            c.FillEllipse(10, 8, 8, 6, leaf);
            c.FillEllipse(20, 10, 9, 7, leaf);
            c.FillEllipse(30, 8, 8, 6, leaf);

            c.FillEllipse(9, 10, 4, 3, leafLight);
            c.FillEllipse(21, 12, 5, 3, leafLight);
            c.FillEllipse(31, 9, 4, 3, leafLight);

            c.Set(7, 7, berry);
            c.Set(24, 8, berry);
            c.Set(33, 6, berry);

            if (hide)
            {
                c.FillEllipse(20, 5, 7, 5, dark);
                c.FillRect(14, 0, 12, 5, dark);
                c.Set(11, 6, leafLight);
                c.Set(29, 6, leafLight);
            }

            return c;
        }

        static PixelCanvas Rock()
        {
            PixelCanvas c = new PixelCanvas(20, 14);
            Color32 outl = Hex("#4a4f58");
            Color32 rock = Hex("#8a8f99");
            Color32 light = Hex("#aeb3bd");
            Color32 dark = Hex("#5f6570");

            c.FillEllipse(10, 6, 9, 6, outl);
            c.FillEllipse(10, 7, 8, 5, rock);
            c.FillEllipse(8, 9, 4, 2, light);
            c.FillRect(5, 1, 11, 2, dark);
            c.Set(14, 5, dark);
            c.Set(6, 6, dark);
            return c;
        }

        static PixelCanvas Log()
        {
            PixelCanvas c = new PixelCanvas(40, 14);
            Color32 outl = Hex("#3a2416");
            Color32 wood = Hex("#7a5230");
            Color32 woodDark = Hex("#5a3a22");
            Color32 ring = Hex("#9a6a40");

            c.FillEllipse(5, 6, 5, 5, outl);
            c.FillEllipse(5, 6, 4, 4, woodDark);
            c.FillRect(5, 2, 30, 9, outl);
            c.FillRect(6, 3, 28, 7, wood);
            c.FillRect(6, 3, 28, 2, ring);
            c.FillRect(6, 8, 28, 2, woodDark);
            c.FillEllipse(35, 6, 4, 4, outl);
            c.FillEllipse(35, 6, 3, 3, woodDark);
            c.Set(4, 6, ring);
            c.Set(35, 6, ring);
            return c;
        }

        static PixelCanvas Shelter()
        {
            PixelCanvas c = new PixelCanvas(56, 40);
            Color32 outl = Hex("#24401f");
            Color32 mound = Hex("#4f7a3a");
            Color32 moundLight = Hex("#6a9a4a");
            Color32 dark = Hex("#241a12");
            Color32 wood = Hex("#7a5230");
            Color32 stone = Hex("#8a8f99");
            Color32 stoneDark = Hex("#5f6570");
            Color32 apple = Hex("#d63b3b");

            c.FillEllipse(28, 14, 27, 16, outl);
            c.FillEllipse(28, 15, 26, 15, mound);
            c.FillEllipse(22, 20, 14, 10, moundLight);

            c.FillEllipse(28, 10, 13, 11, dark);
            c.FillRect(15, 0, 26, 11, dark);

            c.FillEllipse(12, 5, 4, 3, outl);
            c.FillEllipse(12, 5, 3, 2, stone);
            c.FillEllipse(44, 5, 4, 3, outl);
            c.FillEllipse(44, 5, 3, 2, stone);
            c.Set(12, 4, stoneDark);
            c.Set(44, 4, stoneDark);

            c.FillRect(40, 24, 12, 8, outl);
            c.FillRect(41, 25, 10, 6, wood);
            c.FillRect(44, 22, 2, 3, wood);
            c.FillEllipse(46, 28, 2, 2, apple);
            c.Set(46, 30, Hex("#4e9e3a"));

            return c;
        }

        static PixelCanvas Apple()
        {
            PixelCanvas c = new PixelCanvas(14, 14);
            Color32 outl = Hex("#7a1f1f");
            Color32 red = Hex("#d63b3b");
            Color32 light = Hex("#f27a7a");
            Color32 stem = Hex("#6b4a2a");
            Color32 leaf = Hex("#4e9e3a");

            c.FillEllipse(7, 6, 6, 6, outl);
            c.FillEllipse(7, 6, 5, 5, red);
            c.FillEllipse(5, 8, 2, 2, light);
            c.FillRect(7, 10, 1, 3, stem);
            c.FillEllipse(9, 11, 2, 1, leaf);
            c.Set(7, 12, leaf);
            return c;
        }

        static PixelCanvas Heart()
        {
            PixelCanvas c = new PixelCanvas(14, 12);
            Color32 red = Hex("#d63b3b");
            Color32 light = Hex("#f27a7a");
            Color32 dark = Hex("#8f2222");

            c.FillEllipse(4, 8, 3, 3, red);
            c.FillEllipse(10, 8, 3, 3, red);
            for (int y = 0; y <= 7; y++)
            {
                int half = Mathf.RoundToInt(y * 0.8f);
                c.FillRect(7 - half, y, half * 2 + 1, 1, red);
            }
            c.Set(4, 9, light);
            c.Set(3, 8, light);
            c.Set(6, 3, dark);
            c.Set(8, 2, dark);
            return c;
        }

        static PixelCanvas Panel(Color32 fill, Color32 border)
        {
            PixelCanvas c = new PixelCanvas(32, 32);
            Color32 inner = new Color32(
                (byte)Mathf.Clamp(fill.r + 18, 0, 255),
                (byte)Mathf.Clamp(fill.g + 18, 0, 255),
                (byte)Mathf.Clamp(fill.b + 18, 0, 255),
                255);

            c.Clear(fill);
            c.FillRect(3, 3, 26, 26, inner);
            c.Rect(0, 0, 32, 32, border);
            c.Rect(2, 2, 28, 28, new Color32(0, 0, 0, 120));
            c.Set(0, 0, new Color32(0, 0, 0, 0));
            c.Set(31, 0, new Color32(0, 0, 0, 0));
            c.Set(0, 31, new Color32(0, 0, 0, 0));
            c.Set(31, 31, new Color32(0, 0, 0, 0));
            return c;
        }

        static PixelCanvas Sky()
        {
            PixelCanvas c = new PixelCanvas(768, 288);
            Color32 top = Hex("#6ea8d8");
            Color32 mid = Hex("#9fd4e8");
            Color32 horizon = Hex("#ffe3a8");

            for (int y = 0; y < c.H; y++)
            {
                float t = y / (float)(c.H - 1);
                Color32 col = t > 0.5f
                    ? Lerp(horizon, mid, (t - 0.5f) * 2f)
                    : Lerp(mid, top, t * 2f);
                c.FillRect(0, y, c.W, 1, col);
            }

            c.FillEllipse(620, 175, 36, 36, Hex("#fff2c0"));
            c.FillEllipse(620, 175, 27, 27, Hex("#ffe08a"));

            DrawCloud(c, 120, 220, 1f);
            DrawCloud(c, 360, 250, 1.3f);
            DrawCloud(c, 540, 205, 0.8f);

            return c;
        }

        static void DrawCloud(PixelCanvas c, int x, int y, float scale)
        {
            Color32 white = Hex("#f7fbff");
            Color32 shade = Hex("#dbe9f2");
            int rx = Mathf.RoundToInt(22 * scale);
            int ry = Mathf.RoundToInt(8 * scale);

            c.FillEllipse(x, y, rx, ry, shade);
            c.FillEllipse(x - rx / 2, y + ry / 2, rx / 2, ry, white);
            c.FillEllipse(x + rx / 2, y + ry / 2, rx / 2, ry, white);
            c.FillEllipse(x, y + ry, rx / 2, ry, white);
        }

        static PixelCanvas ForestStrip(int variant)
        {
            int w = variant == 1 ? 1024 : 1280;
            PixelCanvas c = new PixelCanvas(w, 180);
            c.Clear(new Color32(0, 0, 0, 0));

            Color32 hill = variant == 1 ? Hex("#2f5d4a") : Hex("#274c3c");
            Color32 tree = variant == 1 ? Hex("#2a5a42") : Hex("#234a35");
            Color32 treeLight = variant == 1 ? Hex("#356b4e") : Hex("#2c5a40");
            Color32 trunk = variant == 1 ? Hex("#244a38") : Hex("#1d3d2d");

            for (int x = 0; x < w; x++)
            {
                int h = 30 + Mathf.RoundToInt(14 * Mathf.Sin(x * 0.011f) + 8 * Mathf.Sin(x * 0.031f + 1.7f));
                c.FillRect(x, 0, 1, Mathf.Max(6, h), hill);
            }

            System.Random rng = new System.Random(variant == 1 ? 1337 : 4242);
            int count = variant == 1 ? 42 : 30;
            for (int i = 0; i < count; i++)
            {
                int x = rng.Next(0, w);
                int baseY = rng.Next(20, 55);
                int height = rng.Next(variant == 1 ? 40 : 70, variant == 1 ? 90 : 135);
                int half = variant == 1 ? rng.Next(10, 18) : rng.Next(16, 28);

                c.FillRect(x - 2, baseY, 4, height / 3, trunk);
                c.FillEllipse(x, baseY + height - half, half, half, tree);
                c.FillEllipse(x - half / 2, baseY + height - half * 2, half * 2 / 3, half * 2 / 3, tree);
                c.FillEllipse(x + half / 2, baseY + height - half * 2, half * 2 / 3, half * 2 / 3, treeLight);
            }

            return c;
        }

        static Color32 Lerp(Color32 a, Color32 b, float t)
        {
            t = Mathf.Clamp01(t);
            return new Color32(
                (byte)Mathf.RoundToInt(Mathf.Lerp(a.r, b.r, t)),
                (byte)Mathf.RoundToInt(Mathf.Lerp(a.g, b.g, t)),
                (byte)Mathf.RoundToInt(Mathf.Lerp(a.b, b.b, t)),
                (byte)Mathf.RoundToInt(Mathf.Lerp(a.a, b.a, t)));
        }
    }
}
