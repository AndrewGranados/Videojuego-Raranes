using System;
using System.Collections.Generic;
using UnityEngine;

namespace Raranes.EditorTools
{
    /// <summary>
    /// Arte ilustrado de alta resolucion generado por codigo (64 px = 1 unidad de mundo).
    /// Mantiene los tamanos de mundo del prototipo y sustituye el look pixel-art duro por
    /// formas suaves, volumen, textura y paletas coherentes.
    /// </summary>
    public static class PixelArtHD
    {
        const float PPU = PixelArt.HD;

        static readonly Color32 NicoOutline = PixelArt.Hex("#2a1e18");
        static readonly Color32 NutOutline = PixelArt.Hex("#2a1e18");
        static readonly Color32 Fur = PixelArt.Hex("#f1dfb8");
        static readonly Color32 FurLight = PixelArt.Hex("#fff0cf");
        static readonly Color32 FurShade = PixelArt.Hex("#d8bd90");
        static readonly Color32 FurDark = PixelArt.Hex("#bfa078");
        static readonly Color32 Pink = PixelArt.Hex("#e69a9a");
        static readonly Color32 PinkDark = PixelArt.Hex("#c97777");
        static readonly Color32 EyeWhite = PixelArt.Hex("#fffaf0");
        static readonly Color32 Iris = PixelArt.Hex("#7a4a2a");
        static readonly Color32 Pupil = PixelArt.Hex("#1a1412");
        static readonly Color32 Nose = PixelArt.Hex("#c26666");
        static readonly Color32 Claw = PixelArt.Hex("#f6e7c8");
        static readonly Color32 Mouth = PixelArt.Hex("#6b3434");

        static readonly Color32 SnakeOutline = PixelArt.Hex("#1c2a17");
        static readonly Color32 SnakeBody = PixelArt.Hex("#3f7a35");
        static readonly Color32 SnakeLight = PixelArt.Hex("#64a84d");
        static readonly Color32 SnakeDark = PixelArt.Hex("#2b5626");
        static readonly Color32 SnakeBelly = PixelArt.Hex("#d6c36a");
        static readonly Color32 SnakeHood = PixelArt.Hex("#477f3b");
        static readonly Color32 SnakeHoodDark = PixelArt.Hex("#2e5a29");
        static readonly Color32 SnakeHoodLight = PixelArt.Hex("#6ca451");
        static readonly Color32 SnakePattern = PixelArt.Hex("#244a20");
        static readonly Color32 SnakeEye = PixelArt.Hex("#f4d34a");
        static readonly Color32 SnakePupil = PixelArt.Hex("#181812");
        static readonly Color32 SnakeTongue = PixelArt.Hex("#c94b4b");
        static readonly Color32 Fang = PixelArt.Hex("#f7efd8");

        static readonly Color32 FrogOutline = PixelArt.Hex("#203a1c");
        static readonly Color32 FrogBody = PixelArt.Hex("#6cb84d");
        static readonly Color32 FrogLight = PixelArt.Hex("#8fd86a");
        static readonly Color32 FrogBelly = PixelArt.Hex("#e9d77d");
        static readonly Color32 FrogEye = PixelArt.Hex("#f5d25a");
        static readonly Color32 FrogPink = PixelArt.Hex("#e99a9a");
        static readonly Color32 FrogMouth = PixelArt.Hex("#4b2a24");

        static readonly Color32 Dirt = PixelArt.Hex("#7a5638");
        static readonly Color32 DirtDark = PixelArt.Hex("#513724");
        static readonly Color32 DirtLight = PixelArt.Hex("#956b47");
        static readonly Color32 Grass = PixelArt.Hex("#4f9e3a");
        static readonly Color32 GrassLight = PixelArt.Hex("#82cf5a");
        static readonly Color32 GrassDark = PixelArt.Hex("#356d2a");
        static readonly Color32 Trunk = PixelArt.Hex("#7a5234");
        static readonly Color32 TrunkDark = PixelArt.Hex("#52351f");
        static readonly Color32 TrunkLight = PixelArt.Hex("#986844");
        static readonly Color32 Leaf = PixelArt.Hex("#3f8a3f");
        static readonly Color32 LeafLight = PixelArt.Hex("#65b85a");
        static readonly Color32 LeafDark = PixelArt.Hex("#2b5f2e");
        static readonly Color32 Rock = PixelArt.Hex("#8a8f99");
        static readonly Color32 RockLight = PixelArt.Hex("#b5bac3");
        static readonly Color32 RockDark = PixelArt.Hex("#565d67");
        static readonly Color32 Moss = PixelArt.Hex("#5f8a45");

        public static void GenerateAll()
        {
            PixelArt.CreateSpritesheet("Assets/Art/Characters/Nico.png",
                new List<PixelCanvas>
                {
                    NicoFrame(0f, 0f, 0f, 0f, false, false, 0f, 1),
                    NicoFrame(0f, 0.9f, 0f, 0f, true, false, 0f, 2),
                    NicoFrame(0.9f, 0.3f, 1f, 0.9f, false, false, 0f, 3),
                    NicoFrame(0f, 0.6f, 0f, 0f, false, false, 0f, 4),
                    NicoFrame(0.9f, 0.3f, -1f, -0.9f, false, false, 0f, 5),
                    NicoFrame(0f, 0.6f, 0f, 0f, false, false, 0f, 6),
                    NicoFrame(2.8f, 1.6f, 0.6f, -1.8f, false, false, 11f, 7),
                    NicoFrame(1f, -0.8f, -0.6f, 1.8f, false, false, 5f, 8),
                    NicoFrame(-1f, -2f, 0f, -1.4f, false, true, 0f, 9),
                    NicoHide(),
                    NicoDeath()
                },
                80, 96,
                new[] { "Idle0", "Idle1", "Walk0", "Walk1", "Walk2", "Walk3", "Jump", "Fall", "Hurt", "Hide", "Death" },
                new Vector2(0.5f, 0f), 6, PPU, FilterMode.Bilinear);

            PixelArt.CreateSpritesheet("Assets/Art/Characters/Ssspencer.png",
                new List<PixelCanvas>
                {
                    SnakeFrame(SnakePose.Patrol, 0f, false, 0),
                    SnakeFrame(SnakePose.Patrol, 2.1f, false, 1),
                    SnakeFrame(SnakePose.Alert, 0.5f, false, 0),
                    SnakeFrame(SnakePose.Chase, 1.4f, true, 0),
                    SnakeFrame(SnakePose.Chase, 3.4f, true, 1),
                    SnakeFrame(SnakePose.Capture, 0.8f, true, 0)
                },
                192, 192,
                new[] { "Patrol0", "Patrol1", "Alert", "Chase0", "Chase1", "Capture" },
                new Vector2(0.5f, 0f), 6, PPU, FilterMode.Bilinear);

            PixelArt.CreateSpritesheet("Assets/Art/Characters/Raranes.png",
                new List<PixelCanvas>
                {
                    FrogFrame(false, false),
                    FrogFrame(true, false),
                    FrogFrame(false, true)
                },
                64, 64,
                new[] { "Idle0", "Idle1", "Recover" },
                new Vector2(0.5f, 0f), 3, PPU, FilterMode.Bilinear);

            PixelArt.CreateSprite("Assets/Art/Items/Apple.png", Apple(), new Vector2(0.5f, 0.5f), false, PPU, FilterMode.Bilinear);
            PixelArt.CreateSprite("Assets/Art/Items/Heart.png", Heart(), new Vector2(0.5f, 0.5f), false, PPU, FilterMode.Bilinear);

            PixelArt.CreateSprite("Assets/Art/Environment/GroundTile.png", GroundTile(), new Vector2(0.5f, 0.5f), true, PPU, FilterMode.Bilinear);
            PixelArt.CreateSprite("Assets/Art/Environment/PlatformTile.png", PlatformTile(), new Vector2(0.5f, 0.5f), true, PPU, FilterMode.Bilinear);
            PixelArt.CreateSprite("Assets/Art/Environment/Tree.png", Tree(), new Vector2(0.5f, 0f), false, PPU, FilterMode.Bilinear);
            PixelArt.CreateSprite("Assets/Art/Environment/Bush.png", Bush(false), new Vector2(0.5f, 0f), false, PPU, FilterMode.Bilinear);
            PixelArt.CreateSprite("Assets/Art/Environment/HideBush.png", Bush(true), new Vector2(0.5f, 0f), false, PPU, FilterMode.Bilinear);
            PixelArt.CreateSprite("Assets/Art/Environment/Rock.png", RockSprite(), new Vector2(0.5f, 0f), false, PPU, FilterMode.Bilinear);
            PixelArt.CreateSprite("Assets/Art/Environment/Log.png", Log(), new Vector2(0.5f, 0f), false, PPU, FilterMode.Bilinear);
            PixelArt.CreateSprite("Assets/Art/Environment/Shelter.png", Shelter(), new Vector2(0.5f, 0f), false, PPU, FilterMode.Bilinear);
            PixelArt.CreateSprite("Assets/Art/Environment/Ravine.png", Ravine(), new Vector2(0.5f, 1f), false, PPU, FilterMode.Bilinear);

            PixelArt.CreateSprite("Assets/Art/Backgrounds/Sky.png", Sky(2048, 1152, false), new Vector2(0.5f, 0.5f), false, PPU, FilterMode.Bilinear);
            PixelArt.CreateSprite("Assets/Art/Backgrounds/SkyLevel.png", Sky(4096, 832, true), new Vector2(0.5f, 0.5f), false, PPU, FilterMode.Bilinear);
            PixelArt.CreateSprite("Assets/Art/Backgrounds/ForestFar.png", ForestStrip(4096, 512, 1), new Vector2(0.5f, 0.5f), false, PPU, FilterMode.Bilinear);
            PixelArt.CreateSprite("Assets/Art/Backgrounds/ForestMid.png", ForestStrip(4096, 512, 2), new Vector2(0.5f, 0.5f), false, PPU, FilterMode.Bilinear);

            Debug.Log("RARANES: sprites ilustrados HD regenerados.");
        }

        static Color32 A(Color32 c, byte a)
        {
            return new Color32(c.r, c.g, c.b, a);
        }

        static Color32 Mix(Color32 a, Color32 b, float t)
        {
            t = Mathf.Clamp01(t);
            return new Color32(
                (byte)Mathf.RoundToInt(Mathf.Lerp(a.r, b.r, t)),
                (byte)Mathf.RoundToInt(Mathf.Lerp(a.g, b.g, t)),
                (byte)Mathf.RoundToInt(Mathf.Lerp(a.b, b.b, t)),
                (byte)Mathf.RoundToInt(Mathf.Lerp(a.a, b.a, t)));
        }

        // ------------------------------------------------------------------ Nico

        static PixelCanvas NicoFrame(float bodyBob, float headBob, float legPhase, float earSwing,
            bool blink, bool hurt, float footLift, int seed)
        {
            PixelCanvas c = new PixelCanvas(80, 96);
            float bodyX = 40f;
            float bodyY = 32f + bodyBob;
            float headX = 48f;
            float headY = 62f + headBob;
            float footY = 5f + footLift;

            c.FillEllipseAA(40f, 3f, 24f, 3f, new Color32(20, 16, 10, 55));
            c.FillEllipseAA(40f, 3f, 14f, 1.6f, new Color32(20, 16, 10, 50));

            c.FillCapsuleAA(bodyX - 15f, bodyY - 1f, bodyX - 29f, bodyY + 5f, 7f, 3.5f, NicoOutline);
            c.FillCapsuleAA(bodyX - 14.5f, bodyY - 0.5f, bodyX - 28f, bodyY + 5.5f, 5.6f, 2.5f, FurShade);
            c.FillCapsuleAA(bodyX - 26f, bodyY + 5.5f, bodyX - 29f, bodyY + 7f, 1.4f, 0.7f, FurLight);

            float backX = bodyX - 9f - legPhase * 3.5f;
            float frontX = bodyX + 14f + legPhase * 3.5f;
            NicoLeg(c, bodyX - 3f, bodyY - 4f, backX, footY, 7.2f, 4.8f, -1f);
            NicoLeg(c, bodyX + 10f, bodyY - 4f, frontX, footY, 6.7f, 4.4f, 1f);

            float brx = 20f;
            float bry = 21f;
            float angle = -0.12f + legPhase * 0.02f;
            c.FillRotatedEllipseAA(bodyX, bodyY, brx + 1.8f, bry + 1.8f, angle, NicoOutline);
            c.FillRotatedEllipseAA(bodyX, bodyY, brx, bry, angle, Fur);
            c.FillRotatedEllipseAA(bodyX + 4.5f, bodyY - 5.5f, 15f, 11f, angle, A(FurShade, 200));
            c.FillRotatedEllipseAA(bodyX - 5f, bodyY + 7f, 11.5f, 9f, -0.3f, A(FurLight, 180));
            c.FillEllipseAA(bodyX + 8f, bodyY - 3f, 9.5f, 12f, A(FurLight, 105));
            c.FillCapsuleAA(bodyX + 4f, bodyY + 9f, bodyX + 14f, bodyY + 1f, 2.2f, 1.2f, A(FurDark, 80));

            // Pata delantera por delante del cuerpo.
            NicoLeg(c, bodyX + 11f, bodyY - 3f, frontX, footY, 6.7f, 4.4f, 1f);

            NicoEar(c, headX - 13f, headY + 10f, 6.4f, 15f, -0.38f + earSwing * 0.025f, 0.55f);
            NicoEar(c, headX + 7f, headY + 14f, 7.2f, 17f, 0.16f + earSwing * 0.035f, 0.58f);

            c.FillRotatedEllipseAA(headX, headY, 21f, 18.5f, -0.05f, NicoOutline);
            c.FillRotatedEllipseAA(headX, headY, 19.2f, 16.7f, -0.05f, Fur);
            c.FillEllipseAA(headX + 3f, headY - 6f, 14.5f, 8.2f, A(FurShade, 130));
            c.FillEllipseAA(headX - 4f, headY + 7f, 11.5f, 7.5f, A(FurLight, 150));

            c.FillEllipseAA(headX + 6f, headY + 3f, 4.9f, 6.1f, NicoOutline);
            c.FillEllipseAA(headX + 6f, headY + 3f, 3.9f, 5.0f, EyeWhite);
            c.FillEllipseAA(headX + 7.1f, headY + 3.2f, 2.9f, 3.9f, Iris);
            c.FillEllipseAA(headX + 7.8f, headY + 3.2f, 1.55f, 3.2f, Pupil);
            c.FillEllipseAA(headX + 6.7f, headY + 4.7f, 1.2f, 1.5f, A(Color.white, 220));

            c.FillEllipseAA(headX - 4.5f, headY + 3.2f, 4.4f, 5.4f, NicoOutline);
            c.FillEllipseAA(headX - 4.5f, headY + 3.2f, 3.4f, 4.3f, EyeWhite);
            c.FillEllipseAA(headX - 3.4f, headY + 3.3f, 2.5f, 3.4f, Iris);
            c.FillEllipseAA(headX - 2.9f, headY + 3.3f, 1.3f, 2.9f, Pupil);

            if (blink || hurt)
            {
                c.FillEllipseAA(headX + 6f, headY + 3f, 5.2f, 5.8f, Fur);
                c.FillCapsuleAA(headX + 1.6f, headY + 3f, headX + 10.5f, headY + 3.4f, 1.0f, 1.0f, NicoOutline);
                c.FillEllipseAA(headX - 4.5f, headY + 3.2f, 4.6f, 5.2f, Fur);
                c.FillCapsuleAA(headX - 9f, headY + 3.2f, headX - 0.5f, headY + 3.5f, 0.95f, 0.95f, NicoOutline);
            }

            if (hurt)
            {
                c.LineAA(headX + 1.5f, headY + 0.5f, headX + 10.5f, headY + 6.5f, 1.1f, Mouth);
                c.LineAA(headX + 10.5f, headY + 0.5f, headX + 1.5f, headY + 6.5f, 1.1f, Mouth);
            }

            c.FillEllipseAA(headX + 13f, headY - 3f, 9.3f, 6.3f, FurLight);
            c.FillEllipseAA(headX + 14f, headY - 4.5f, 7.2f, 4.2f, A(Color.white, 80));
            c.FillEllipseAA(headX + 20f, headY - 1.5f, 3.1f, 2.6f, NicoOutline);
            c.FillEllipseAA(headX + 20f, headY - 1.5f, 2.4f, 1.9f, Nose);
            c.FillEllipseAA(headX + 19.5f, headY - 0.8f, 0.8f, 0.7f, A(Color.white, 160));
            c.FillCapsuleAA(headX + 18f, headY - 3.6f, headX + 11f, headY - 6.4f, 0.85f, 0.7f, Mouth);
            c.FillCapsuleAA(headX + 11f, headY - 6.4f, headX + 8f, headY - 5f, 0.7f, 0.55f, Mouth);

            if (hurt)
            {
                c.FillEllipseAA(headX + 13f, headY - 8f, 3.6f, 2.8f, Mouth);
                c.FillEllipseAA(headX + 13f, headY - 8.5f, 2.3f, 1.3f, PinkDark);
            }

            c.LineAA(headX + 18f, headY + 1f, headX + 28f, headY + 3.5f, 0.7f, A(NicoOutline, 130));
            c.LineAA(headX + 18f, headY - 0.3f, headX + 27f, headY - 2f, 0.7f, A(NicoOutline, 120));
            c.LineAA(headX + 17f, headY - 1.4f, headX + 25f, headY - 6f, 0.6f, A(NicoOutline, 105));

            c.FillCapsuleAA(headX - 17f, headY - 4f, headX - 9f, headY - 13f, 2.2f, 0.8f, A(FurShade, 210));
            c.FillCapsuleAA(headX - 15f, headY - 7f, headX - 11f, headY - 12f, 1.4f, 0.5f, A(FurLight, 160));

            FurTexture(c, new System.Random(seed * 7919 + 13), bodyX, bodyY, headX, headY);

            return c;
        }

        static void NicoLeg(PixelCanvas c, float hipX, float hipY, float footX, float footY,
            float r0, float r1, float side)
        {
            c.FillCapsuleAA(hipX, hipY, footX, footY + 4.2f, r0 + 1.9f, r1 + 1.9f, NicoOutline);
            c.FillCapsuleAA(hipX, hipY, footX, footY + 4.2f, r0, r1, FurShade);
            c.FillCapsuleAA(hipX + side * 1.5f, hipY + 1.5f, footX - side * 0.5f, footY + 4.5f,
                r0 * 0.54f, r1 * 0.5f, A(FurLight, 120));

            c.FillEllipseAA(footX, footY, r1 + 2.2f, 4.2f, NicoOutline);
            c.FillEllipseAA(footX, footY, r1 + 0.6f, 2.9f, Fur);
            c.FillEllipseAA(footX + 1.2f, footY + 0.7f, r1 - 0.8f, 1.5f, A(FurLight, 170));

            for (int i = -1; i <= 1; i++)
                c.FillCapsuleAA(footX + r1 - 1.5f + i * 2.7f, footY - 0.8f,
                    footX + r1 + 1.5f + i * 2.7f, footY - 1.4f, 0.85f, 0.55f, Claw);
        }

        static void NicoEar(PixelCanvas c, float x, float y, float rx, float ry, float angle, float innerScale)
        {
            c.FillRotatedEllipseAA(x, y, rx + 1.5f, ry + 1.5f, angle, NicoOutline);
            c.FillRotatedEllipseAA(x, y, rx, ry, angle, Fur);
            c.FillRotatedEllipseAA(x - 1f, y - 1f, rx * innerScale, ry * innerScale, angle, A(Pink, 220));
            c.FillRotatedEllipseAA(x - 1.3f, y - 1.8f, rx * innerScale * 0.55f, ry * innerScale * 0.55f, angle, A(PinkDark, 170));
            c.FillRotatedEllipseAA(x + 1f, y + ry * 0.55f, rx * 0.7f, ry * 0.28f, angle, A(FurShade, 150));
        }

        static void FurTexture(PixelCanvas c, System.Random rng, float bodyX, float bodyY, float headX, float headY)
        {
            for (int i = 0; i < 34; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f;
                float r = 5f + (float)rng.NextDouble() * 14f;
                float x = bodyX + Mathf.Cos(a) * r;
                float y = bodyY + Mathf.Sin(a) * r * 1.05f;
                float len = 2f + (float)rng.NextDouble() * 5f;
                c.LineAA(x, y, x + Mathf.Cos(a + 1.1f) * len, y + Mathf.Sin(a + 1.1f) * len,
                    0.8f, A(rng.NextDouble() < 0.5 ? FurShade : FurLight, (byte)(35 + rng.Next(35))));
            }

            for (int i = 0; i < 25; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f;
                float r = 4f + (float)rng.NextDouble() * 13f;
                float x = headX + Mathf.Cos(a) * r;
                float y = headY + Mathf.Sin(a) * r * 0.9f;
                float len = 1.8f + (float)rng.NextDouble() * 4f;
                c.LineAA(x, y, x + Mathf.Cos(a) * len, y + Mathf.Sin(a) * len,
                    0.7f, A(rng.NextDouble() < 0.5 ? FurShade : FurLight, (byte)(30 + rng.Next(30))));
            }
        }

        static PixelCanvas NicoHide()
        {
            PixelCanvas c = new PixelCanvas(80, 96);
            c.FillEllipseAA(40f, 3f, 25f, 3f, new Color32(20, 16, 10, 55));

            c.FillCapsuleAA(23f, 21f, 12f, 24f, 6f, 3f, NicoOutline);
            c.FillCapsuleAA(23f, 21f, 13f, 24f, 4.4f, 2.1f, FurShade);

            c.FillRotatedEllipseAA(41f, 22f, 23f, 14.5f, 0.04f, NicoOutline);
            c.FillRotatedEllipseAA(41f, 22f, 21.2f, 12.8f, 0.04f, Fur);
            c.FillRotatedEllipseAA(43f, 18f, 15f, 7.5f, 0.04f, A(FurShade, 170));
            c.FillRotatedEllipseAA(37f, 25f, 12f, 5.5f, 0.04f, A(FurLight, 150));

            NicoEar(c, 35f, 44f, 7.5f, 10.5f, -1.18f, 0.55f);
            NicoEar(c, 57f, 44f, 7.5f, 10.5f, 1.18f, 0.55f);

            float hx = 52f;
            float hy = 41f;
            c.FillRotatedEllipseAA(hx, hy, 19.5f, 16.5f, 0.02f, NicoOutline);
            c.FillRotatedEllipseAA(hx, hy, 17.8f, 14.8f, 0.02f, Fur);
            c.FillEllipseAA(hx + 4f, hy - 5f, 12f, 7f, A(FurShade, 120));
            c.FillEllipseAA(hx - 4f, hy + 6f, 10f, 6.5f, A(FurLight, 150));

            c.FillEllipseAA(hx + 6f, hy + 2.5f, 4.5f, 5.4f, NicoOutline);
            c.FillEllipseAA(hx + 6f, hy + 2.5f, 3.6f, 4.4f, EyeWhite);
            c.FillEllipseAA(hx + 7f, hy + 2.7f, 2.6f, 3.4f, Iris);
            c.FillEllipseAA(hx + 7.7f, hy + 2.7f, 1.4f, 2.8f, Pupil);
            c.FillEllipseAA(hx + 6.6f, hy + 4.1f, 1.1f, 1.3f, A(Color.white, 210));

            c.FillEllipseAA(hx - 5f, hy + 2.7f, 4f, 4.8f, NicoOutline);
            c.FillEllipseAA(hx - 5f, hy + 2.7f, 3.1f, 3.8f, EyeWhite);
            c.FillEllipseAA(hx - 4.2f, hy + 2.9f, 2.2f, 2.9f, Iris);
            c.FillEllipseAA(hx - 3.8f, hy + 2.9f, 1.2f, 2.5f, Pupil);

            c.FillEllipseAA(hx + 13f, hy - 3f, 8.7f, 5.7f, FurLight);
            c.FillEllipseAA(hx + 19f, hy - 1.5f, 2.7f, 2.2f, NicoOutline);
            c.FillEllipseAA(hx + 19f, hy - 1.5f, 2f, 1.6f, Nose);
            c.FillCapsuleAA(hx + 17f, hy - 3.4f, hx + 11f, hy - 5.5f, 0.75f, 0.6f, Mouth);

            return c;
        }

        static PixelCanvas NicoDeath()
        {
            PixelCanvas c = new PixelCanvas(80, 96);
            c.FillEllipseAA(40f, 3f, 29f, 3.5f, new Color32(20, 16, 10, 60));

            c.FillCapsuleAA(28f, 20f, 12f, 25f, 6f, 3f, NicoOutline);
            c.FillCapsuleAA(28f, 20f, 13f, 25f, 4.4f, 2.1f, FurShade);

            c.FillRotatedEllipseAA(39f, 15f, 28f, 12f, 0.05f, NicoOutline);
            c.FillRotatedEllipseAA(39f, 15f, 26f, 10.3f, 0.05f, Fur);
            c.FillEllipseAA(41f, 11f, 18f, 5f, A(FurShade, 150));
            c.FillEllipseAA(34f, 18f, 14f, 6f, A(FurLight, 130));

            c.FillCapsuleAA(20f, 18f, 8f, 8f, 4f, 3f, NicoOutline);
            c.FillCapsuleAA(20f, 18f, 9f, 9f, 2.8f, 2f, FurShade);
            c.FillCapsuleAA(53f, 12f, 66f, 6f, 5f, 3.5f, NicoOutline);
            c.FillCapsuleAA(53f, 12f, 65f, 7f, 3.6f, 2.4f, FurShade);

            c.FillRotatedEllipseAA(61f, 18f, 18.5f, 16f, 0.15f, NicoOutline);
            c.FillRotatedEllipseAA(61f, 18f, 16.8f, 14.2f, 0.15f, Fur);
            c.FillEllipseAA(62f, 13f, 12f, 6f, A(FurShade, 130));

            NicoEar(c, 48f, 29f, 6f, 12f, -1.25f, 0.55f);
            NicoEar(c, 70f, 28f, 5.5f, 11f, 1.2f, 0.55f);

            c.FillEllipseAA(56f, 20f, 4.2f, 5f, NicoOutline);
            c.FillEllipseAA(56f, 20f, 3.4f, 4.1f, EyeWhite);
            c.LineAA(53.5f, 17.5f, 58.5f, 22.5f, 1.2f, Pupil);
            c.LineAA(58.5f, 17.5f, 53.5f, 22.5f, 1.2f, Pupil);

            c.FillEllipseAA(67f, 19f, 3.6f, 4.2f, NicoOutline);
            c.FillEllipseAA(67f, 19f, 2.9f, 3.4f, EyeWhite);
            c.LineAA(64.8f, 16.8f, 69.2f, 21.2f, 1.1f, Pupil);
            c.LineAA(69.2f, 16.8f, 64.8f, 21.2f, 1.1f, Pupil);

            c.FillEllipseAA(72f, 12f, 7.7f, 5f, FurLight);
            c.FillEllipseAA(77f, 13f, 2.4f, 1.8f, Nose);
            c.FillCapsuleAA(77f, 11f, 73f, 9.5f, 0.7f, 0.55f, Mouth);
            return c;
        }

        // --------------------------------------------------------------- Ssspencer

        enum SnakePose { Patrol, Alert, Chase, Capture }

        static PixelCanvas SnakeFrame(SnakePose pose, float phase, bool mouthOpen, int variant)
        {
            PixelCanvas c = new PixelCanvas(192, 192);
            c.FillEllipseAA(96f, 4f, 58f, 5f, new Color32(12, 18, 8, 80));
            c.FillEllipseAA(96f, 4f, 34f, 2.6f, new Color32(8, 12, 6, 90));

            bool raised = pose == SnakePose.Alert || pose == SnakePose.Chase;
            bool strike = pose == SnakePose.Capture;

            // Espiral de cuerpo: da masa y evita que la serpiente parezca un gusano.
            float coilY = strike ? 24f : (raised ? 25f : 27f);
            c.FillEllipseAA(86f, coilY, 49f, 22f, SnakeOutline);
            c.FillEllipseAA(86f, coilY, 46f, 19f, SnakeBody);
            c.FillEllipseAA(86f, coilY - 6f, 37f, 9f, A(SnakeLight, 120));
            c.FillEllipseAA(86f, coilY + 5f, 35f, 7f, A(SnakeBelly, 130));
            for (int i = 0; i < 7; i++)
            {
                float x = 48f + i * 12f;
                c.FillEllipseAA(x, coilY + 3f, 4.4f, 2.1f, A(SnakeDark, 120));
            }

            Vector2[] spine;
            float[] radii;
            if (strike)
            {
                spine = new[]
                {
                    new Vector2(16f, 21f), new Vector2(40f, 17f), new Vector2(64f, 23f),
                    new Vector2(88f, 28f), new Vector2(110f, 32f), new Vector2(130f, 35f),
                    new Vector2(148f, 48f), new Vector2(161f, 61f), new Vector2(169f, 68f)
                };
                radii = new[] { 5f, 8.5f, 11f, 12f, 12f, 11f, 9.5f, 9f, 8f };
            }
            else if (raised)
            {
                spine = new[]
                {
                    new Vector2(18f, 24f), new Vector2(42f, 20f), new Vector2(66f, 26f),
                    new Vector2(90f, 30f), new Vector2(112f, 36f), new Vector2(128f, 54f),
                    new Vector2(136f, 82f), new Vector2(142f, 106f), new Vector2(146f, 121f)
                };
                radii = new[] { 5f, 8.5f, 11f, 12.5f, 12f, 11f, 10f, 9.5f, 9f };
            }
            else
            {
                float wave = Mathf.Sin(phase) * 3.2f;
                spine = new[]
                {
                    new Vector2(18f, 24f), new Vector2(42f, 19f + wave * 0.35f),
                    new Vector2(66f, 25f - wave), new Vector2(90f, 29f + wave),
                    new Vector2(112f, 33f - wave * 0.4f), new Vector2(128f, 39f),
                    new Vector2(138f, 46f), new Vector2(146f, 51f)
                };
                radii = new[] { 5f, 8.6f, 11f, 12.2f, 12f, 10.8f, 9.4f, 8.6f };
            }

            // Cuerpo: contorno exterior y relleno en dos pasadas.
            for (int i = 0; i < spine.Length - 1; i++)
                c.FillCapsuleAA(spine[i].x, spine[i].y, spine[i + 1].x, spine[i + 1].y,
                    radii[i] + 2.2f, radii[i + 1] + 2.2f, SnakeOutline);
            for (int i = 0; i < spine.Length - 1; i++)
                c.FillCapsuleAA(spine[i].x, spine[i].y, spine[i + 1].x, spine[i + 1].y,
                    radii[i], radii[i + 1], SnakeBody);

            // Volumen: dorso iluminado y vientre.
            for (int i = 0; i < spine.Length - 1; i++)
                c.FillCapsuleAA(spine[i].x, spine[i].y + radii[i] * 0.34f,
                    spine[i + 1].x, spine[i + 1].y + radii[i + 1] * 0.34f,
                    radii[i] * 0.46f, radii[i + 1] * 0.46f, A(SnakeLight, 190));
            for (int i = 0; i < spine.Length - 1; i++)
                c.FillCapsuleAA(spine[i].x, spine[i].y - radii[i] * 0.42f,
                    spine[i + 1].x, spine[i + 1].y - radii[i + 1] * 0.42f,
                    radii[i] * 0.44f, radii[i + 1] * 0.44f, A(SnakeBelly, 215));

            // Escamas y marcas dorsales.
            for (int i = 1; i < spine.Length - 1; i++)
            {
                float scale = radii[i] * 0.52f;
                c.FillEllipseAA(spine[i].x, spine[i].y + radii[i] * 0.18f, scale, scale * 0.72f,
                    A(SnakeDark, 150));
                c.FillEllipseAA(spine[i].x + 0.8f, spine[i].y + radii[i] * 0.2f, scale * 0.6f, scale * 0.44f,
                    A(SnakeLight, 120));
            }
            for (int i = 1; i < spine.Length; i += 2)
                c.FillEllipseAA(spine[i].x, spine[i].y - radii[i] * 0.28f, radii[i] * 0.34f, radii[i] * 0.18f,
                    A(SnakeBelly, 190));

            // Capucha.
            float hoodX = strike ? 148f : 142f;
            float hoodY = strike ? 67f : (raised ? 112f : 51f);
            float hoodRx = strike ? 34f : (raised ? 40f : 20f);
            float hoodRy = strike ? 30f : (raised ? 42f : 13f);
            float hoodAngle = strike ? -0.35f : (raised ? -0.08f : -0.2f);

            if (raised || strike)
            {
                c.FillRotatedEllipseAA(hoodX, hoodY, hoodRx + 2.5f, hoodRy + 2.5f, hoodAngle, SnakeOutline);
                c.FillRotatedEllipseAA(hoodX, hoodY, hoodRx, hoodRy, hoodAngle, SnakeHood);
                c.FillRotatedEllipseAA(hoodX - 4f, hoodY + 5f, hoodRx * 0.78f, hoodRy * 0.82f, hoodAngle, A(SnakeHoodLight, 175));
                c.FillRotatedEllipseAA(hoodX + 5f, hoodY - 7f, hoodRx * 0.72f, hoodRy * 0.76f, hoodAngle, A(SnakeHoodDark, 180));

                // Patron de capucha: cheurones y ojos falsos.
                c.FillRotatedEllipseAA(hoodX - 2f, hoodY, hoodRx * 0.34f, hoodRy * 0.6f, hoodAngle, A(SnakePattern, 225));
                c.FillEllipseAA(hoodX - 15f, hoodY + 13f, 6.5f, 8f, A(SnakePattern, 210));
                c.FillEllipseAA(hoodX + 12f, hoodY + 11f, 6.5f, 8f, A(SnakePattern, 210));
                c.FillEllipseAA(hoodX - 15f, hoodY + 13f, 3.1f, 4.2f, A(SnakeBelly, 190));
                c.FillEllipseAA(hoodX + 12f, hoodY + 11f, 3.1f, 4.2f, A(SnakeBelly, 190));

                for (int i = -2; i <= 2; i++)
                    c.LineAA(hoodX + i * 10f, hoodY - hoodRy * 0.7f, hoodX + i * 13f, hoodY + hoodRy * 0.52f,
                        0.9f, A(SnakeHoodDark, 95));
            }
            else
            {
                c.FillRotatedEllipseAA(hoodX, hoodY, hoodRx + 1.8f, hoodRy + 1.8f, hoodAngle, SnakeOutline);
                c.FillRotatedEllipseAA(hoodX, hoodY, hoodRx, hoodRy, hoodAngle, SnakeHood);
                c.FillRotatedEllipseAA(hoodX - 3f, hoodY + 3f, hoodRx * 0.7f, hoodRy * 0.65f, hoodAngle, A(SnakeHoodLight, 150));
                c.FillEllipseAA(hoodX - 6f, hoodY + 3f, 4.5f, 4f, A(SnakePattern, 130));
            }

            // Cabeza.
            float hx = strike ? 172f : (raised ? 155f : 153f);
            float hy = strike ? 66f : (raised ? 127f : 55f);
            float headRx = strike ? 17f : 20f;
            float headRy = strike ? 13f : 15f;
            float headAngle = strike ? -0.22f : (raised ? -0.05f : -0.03f);

            c.FillCapsuleAA(spine[spine.Length - 1].x, spine[spine.Length - 1].y, hx - 4f, hy - 2f,
                7.4f, 7.8f, SnakeOutline);
            c.FillCapsuleAA(spine[spine.Length - 1].x, spine[spine.Length - 1].y, hx - 4f, hy - 2f,
                5.8f, 6.2f, SnakeBody);

            c.FillRotatedEllipseAA(hx, hy, headRx + 2f, headRy + 2f, headAngle, SnakeOutline);
            c.FillRotatedEllipseAA(hx, hy, headRx, headRy, headAngle, SnakeBody);
            c.FillRotatedEllipseAA(hx + 1f, hy + 2.5f, headRx * 0.78f, headRy * 0.58f, headAngle, A(SnakeLight, 180));
            c.FillRotatedEllipseAA(hx + 7f, hy - 1.5f, 10f, 6.4f, headAngle, SnakeBody);
            c.FillRotatedEllipseAA(hx + 8.5f, hy - 2.5f, 7.5f, 3.7f, headAngle, A(SnakeLight, 160));

            c.FillEllipseAA(hx + 18f, hy + 0.5f, 5.2f, 3.2f, SnakeOutline);
            c.FillEllipseAA(hx + 18f, hy + 0.5f, 4.2f, 2.3f, SnakeBody);
            c.FillEllipseAA(hx + 21.5f, hy + 1f, 1.1f, 0.8f, SnakePupil);

            c.FillEllipseAA(hx + 4f, hy + 4.5f, 4.8f, 4.9f, SnakeEye);
            c.FillEllipseAA(hx + 5.2f, hy + 4.5f, 1.4f, 3.7f, SnakePupil);
            c.FillEllipseAA(hx + 4.2f, hy + 5.8f, 1.2f, 1.2f, A(Color.white, 220));
            c.FillEllipseAA(hx - 6.5f, hy + 4f, 3.6f, 3.9f, SnakeEye);
            c.FillEllipseAA(hx - 5.7f, hy + 4f, 1.1f, 3f, SnakePupil);

            c.FillCapsuleAA(hx - 5f, hy + 8.5f, hx + 8f, hy + 7.6f, 0.9f, 0.8f, A(SnakeOutline, 180));

            if (mouthOpen)
            {
                c.FillEllipseAA(hx + 10f, hy - 5.5f, 7.8f, 3.2f, SnakeOutline);
                c.FillEllipseAA(hx + 10.5f, hy - 5.5f, 6.5f, 2.2f, SnakeTongue);
                c.FillCapsuleAA(hx + 17f, hy - 3.4f, hx + 22f, hy - 1.7f, 2.1f, 1.4f, SnakeOutline);
                c.FillCapsuleAA(hx + 17f, hy - 3.4f, hx + 22f, hy - 1.7f, 1.3f, 0.8f, Fang);
                c.FillCapsuleAA(hx + 14f, hy - 3.3f, hx + 18f, hy - 2f, 1.5f, 0.9f, Fang);
                c.FillCapsuleAA(hx + 21f, hy - 2.5f, hx + 31f, hy - 0.5f, 1.2f, 0.5f, SnakeTongue);
                c.FillCapsuleAA(hx + 26f, hy - 1.5f, hx + 31f, hy - 4f, 0.8f, 0.4f, SnakeTongue);
                c.FillCapsuleAA(hx + 26f, hy - 1.5f, hx + 31f, hy + 2f, 0.8f, 0.4f, SnakeTongue);
            }
            else if (variant == 1 || pose == SnakePose.Alert)
            {
                c.FillCapsuleAA(hx + 20f, hy - 2.5f, hx + 27f, hy + 0.5f, 0.8f, 0.4f, SnakeTongue);
                c.FillCapsuleAA(hx + 25f, hy - 0.5f, hx + 29f, hy - 3f, 0.6f, 0.3f, SnakeTongue);
                c.FillCapsuleAA(hx + 25f, hy - 0.5f, hx + 29f, hy + 2.5f, 0.6f, 0.3f, SnakeTongue);
            }
            else
            {
                c.FillCapsuleAA(hx + 12f, hy - 5f, hx + 17f, hy - 2.5f, 0.8f, 0.5f, A(SnakeOutline, 170));
            }

            // Brillo de escamas y textura.
            for (int i = 0; i < 18; i++)
            {
                float t = (i + 0.5f) / 18f;
                Vector2 p = spine[Mathf.Min(spine.Length - 1, Mathf.FloorToInt(t * spine.Length))];
                c.FillEllipseAA(p.x + (i % 3) * 2f, p.y + 3f, 1.2f, 0.8f, A(SnakeHoodLight, 80));
            }

            return c;
        }

        // ---------------------------------------------------------------- Raranes

        static PixelCanvas FrogFrame(bool blink, bool recover)
        {
            PixelCanvas c = new PixelCanvas(64, 64);
            c.FillEllipseAA(32f, 4f, 20f, 3f, new Color32(18, 30, 14, 70));

            c.FillCapsuleAA(20f, 17f, 12f, 8f, 5.5f, 4f, FrogOutline);
            c.FillCapsuleAA(20f, 17f, 13f, 9f, 3.7f, 2.6f, FrogBody);
            c.FillCapsuleAA(44f, 17f, 52f, 8f, 5.5f, 4f, FrogOutline);
            c.FillCapsuleAA(44f, 17f, 51f, 9f, 3.7f, 2.6f, FrogBody);
            c.FillEllipseAA(12f, 7f, 4.5f, 2.2f, FrogOutline);
            c.FillEllipseAA(12f, 7f, 3.3f, 1.4f, FrogBody);
            c.FillEllipseAA(52f, 7f, 4.5f, 2.2f, FrogOutline);
            c.FillEllipseAA(52f, 7f, 3.3f, 1.4f, FrogBody);

            c.FillRotatedEllipseAA(32f, 19f, 21f, 15f, 0f, FrogOutline);
            c.FillRotatedEllipseAA(32f, 19f, 19.2f, 13.2f, 0f, FrogBody);
            c.FillEllipseAA(33f, 15.5f, 13.5f, 8.5f, FrogBelly);
            c.FillEllipseAA(27f, 24f, 10f, 5f, A(FrogLight, 130));

            c.FillRotatedEllipseAA(36f, 36f, 16.5f, 14f, 0f, FrogOutline);
            c.FillRotatedEllipseAA(36f, 36f, 14.8f, 12.4f, 0f, FrogBody);
            c.FillEllipseAA(39f, 32f, 10f, 7f, A(FrogLight, 155));

            c.FillEllipseAA(29f, 45f, 6.5f, 7f, FrogEye);
            c.FillEllipseAA(45f, 46f, 6.5f, 7f, FrogEye);
            if (blink)
            {
                c.FillCapsuleAA(23f, 45f, 35f, 45.5f, 1.3f, 1.2f, FrogOutline);
                c.FillCapsuleAA(39f, 46f, 51f, 46.5f, 1.3f, 1.2f, FrogOutline);
            }
            else
            {
                c.FillEllipseAA(30f, 45f, 2.4f, 4.3f, FrogOutline);
                c.FillEllipseAA(46f, 46f, 2.4f, 4.3f, FrogOutline);
                c.FillEllipseAA(29.4f, 46.2f, 1.2f, 1.6f, A(Color.white, 200));
                c.FillEllipseAA(45.4f, 47.2f, 1.2f, 1.6f, A(Color.white, 200));
            }

            c.FillEllipseAA(34f, 41f, 13f, 6.5f, A(FrogLight, 120));
            if (recover)
            {
                c.FillEllipseAA(39f, 39f, 9f, 5.5f, FrogMouth);
                c.FillEllipseAA(39f, 38f, 6f, 3.2f, FrogPink);
                c.FillEllipseAA(28f, 39f, 4f, 2.4f, A(FrogPink, 150));
                c.FillEllipseAA(50f, 39f, 4f, 2.4f, A(FrogPink, 150));
            }
            else
            {
                c.FillCapsuleAA(28f, 40f, 40f, 39f, 1.1f, 1.0f, FrogMouth);
                c.FillCapsuleAA(40f, 39f, 47f, 41f, 1.0f, 0.7f, FrogMouth);
            }

            c.FillEllipseAA(24f, 33f, 1.3f, 1f, A(FrogOutline, 110));
            c.FillEllipseAA(46f, 35f, 1.2f, 0.9f, A(FrogOutline, 100));
            return c;
        }

        // ------------------------------------------------------------ Escenario

        static PixelCanvas GroundTile()
        {
            const int W = 64;
            const int H = 64;
            PixelCanvas c = new PixelCanvas(W, H);
            System.Random rng = new System.Random(101);

            for (int y = 0; y < H; y++)
            {
                float t = y / (float)(H - 1);
                Color32 col = t < 0.58f
                    ? Mix(DirtDark, Dirt, t / 0.58f)
                    : Mix(Dirt, DirtLight, (t - 0.58f) / 0.42f);
                c.FillRect(0, y, W, 1, col);
            }

            for (int i = 0; i < 46; i++)
            {
                float x = (float)rng.NextDouble() * W;
                float y = (float)rng.NextDouble() * 44f;
                float r = 0.7f + (float)rng.NextDouble() * 2.8f;
                c.FillEllipseAA(x, y, r, r * 0.55f, A(rng.NextDouble() < 0.5 ? DirtDark : DirtLight, 100));
            }

            for (int i = 0; i < 10; i++)
            {
                float x = 2f + (float)rng.NextDouble() * 60f;
                float y = 4f + (float)rng.NextDouble() * 36f;
                c.FillEllipseAA(x, y, 1.6f + (float)rng.NextDouble() * 1.8f,
                    0.9f + (float)rng.NextDouble() * 1.2f, A(DirtDark, 150));
                c.FillEllipseAA(x - 0.4f, y + 0.4f, 0.8f, 0.6f, A(DirtLight, 100));
            }

            c.FillRect(0, 43, W, 21, Grass);
            for (int y = 43; y < 64; y++)
            {
                float t = (y - 43f) / 20f;
                c.FillRect(0, y, W, 1, Mix(GrassDark, Grass, Mathf.Clamp01(t * 1.35f)));
            }
            c.FillRect(0, 61, W, 3, GrassLight);

            for (int i = 0; i < 58; i++)
            {
                float x = (float)rng.NextDouble() * W;
                float h = 2f + (float)rng.NextDouble() * 7f;
                float lean = ((float)rng.NextDouble() - 0.5f) * 3.5f;
                c.FillCapsuleAA(x, 62f, x + lean, 62f - h, 1.05f, 0.2f,
                    A(rng.NextDouble() < 0.5 ? GrassLight : GrassDark, 220));
            }

            c.FillCapsuleAA(7f, 4f, 11f, 20f, 1.0f, 0.4f, A(DirtDark, 170));
            c.FillCapsuleAA(49f, 7f, 45f, 27f, 1.1f, 0.4f, A(DirtDark, 150));
            c.FillCapsuleAA(30f, 43f, 33f, 55f, 0.8f, 0.3f, A(GrassDark, 160));

            return c;
        }

        static PixelCanvas PlatformTile()
        {
            const int W = 64;
            const int H = 32;
            PixelCanvas c = new PixelCanvas(W, H);
            System.Random rng = new System.Random(202);

            for (int y = 0; y < H; y++)
            {
                float t = y / (float)(H - 1);
                c.FillRect(0, y, W, 1, Mix(DirtDark, DirtLight, t * 0.8f));
            }

            for (int i = 0; i < 20; i++)
            {
                float x = (float)rng.NextDouble() * W;
                float y = 3f + (float)rng.NextDouble() * 17f;
                c.FillEllipseAA(x, y, 1.2f + (float)rng.NextDouble() * 2.2f, 0.8f + (float)rng.NextDouble(), A(DirtDark, 120));
            }

            c.FillRect(0, 22, W, 10, Grass);
            c.FillRect(0, 29, W, 3, GrassLight);
            c.FillRect(0, 21, W, 2, GrassDark);

            for (int i = 0; i < 34; i++)
            {
                float x = (float)rng.NextDouble() * W;
                float h = 1.5f + (float)rng.NextDouble() * 5f;
                float lean = ((float)rng.NextDouble() - 0.5f) * 2.8f;
                c.FillCapsuleAA(x, 31f, x + lean, 31f - h, 0.9f, 0.2f,
                    A(rng.NextDouble() < 0.5 ? GrassLight : Grass, 220));
            }

            for (int i = 0; i < 9; i++)
            {
                float x = 3f + (float)rng.NextDouble() * 58f;
                c.FillCapsuleAA(x, 1f, x + ((float)rng.NextDouble() - 0.5f) * 3f, 8f, 1.1f, 0.3f, A(DirtDark, 165));
            }

            c.FillCapsuleAA(9f, 21f, 10f, 13f, 0.9f, 0.35f, A(GrassDark, 170));
            c.FillCapsuleAA(53f, 21f, 51f, 11f, 0.9f, 0.35f, A(GrassDark, 150));
            return c;
        }

        static PixelCanvas Tree()
        {
            const int W = 192;
            const int H = 256;
            PixelCanvas c = new PixelCanvas(W, H);
            System.Random rng = new System.Random(303);
            c.FillEllipseAA(96f, 8f, 66f, 8f, new Color32(20, 28, 16, 75));

            c.FillCapsuleAA(88f, 2f, 34f, 2f, 10f, 4f, TrunkDark);
            c.FillCapsuleAA(104f, 2f, 156f, 2f, 10f, 4f, TrunkDark);
            c.FillCapsuleAA(92f, 4f, 74f, 2f, 8f, 4f, TrunkDark);
            c.FillCapsuleAA(100f, 4f, 118f, 2f, 8f, 4f, TrunkDark);

            c.FillCapsuleAA(96f, 2f, 96f, 142f, 22f, 13f, TrunkDark);
            c.FillCapsuleAA(96f, 2f, 96f, 142f, 19f, 10.5f, Trunk);
            c.FillCapsuleAA(88f, 6f, 89f, 138f, 5.5f, 2.6f, A(TrunkLight, 170));
            c.FillCapsuleAA(105f, 8f, 102f, 132f, 4f, 2.2f, A(TrunkDark, 130));

            for (int i = 0; i < 15; i++)
            {
                float y = 10f + (float)rng.NextDouble() * 118f;
                float x = 82f + (float)rng.NextDouble() * 30f;
                c.LineAA(x, y, x + 3f + (float)rng.NextDouble() * 5f, y + 1.5f, 0.8f, A(TrunkDark, 110));
            }

            c.FillCapsuleAA(96f, 112f, 62f, 158f, 9f, 5f, TrunkDark);
            c.FillCapsuleAA(96f, 120f, 132f, 166f, 8f, 4.5f, TrunkDark);
            c.FillCapsuleAA(96f, 124f, 113f, 184f, 6.5f, 3.5f, TrunkDark);

            var canopy = new[]
            {
                (70f, 170f, 48f, 43f), (122f, 181f, 52f, 47f), (96f, 218f, 45f, 38f),
                (48f, 204f, 38f, 34f), (148f, 211f, 40f, 35f), (96f, 174f, 59f, 47f),
                (157f, 184f, 29f, 28f), (38f, 183f, 27f, 27f)
            };

            // Primero todos los contornos; asi no aparecen anillos oscuros internos.
            foreach (var cluster in canopy)
                c.FillEllipseAA(cluster.Item1, cluster.Item2, cluster.Item3 + 3f, cluster.Item4 + 3f, LeafDark);
            foreach (var cluster in canopy)
                CanopyCluster(c, cluster.Item1, cluster.Item2, cluster.Item3, cluster.Item4, rng);

            for (int i = 0; i < 22; i++)
            {
                float x = 30f + (float)rng.NextDouble() * 132f;
                float y = 142f + (float)rng.NextDouble() * 72f;
                c.FillEllipseAA(x, y, 3f + (float)rng.NextDouble() * 8f, 2.4f + (float)rng.NextDouble() * 6f,
                    A(rng.NextDouble() < 0.55 ? LeafLight : LeafDark, 120));
            }

            for (int i = 0; i < 8; i++)
            {
                float x = 44f + (float)rng.NextDouble() * 102f;
                float y = 146f;
                float len = 9f + (float)rng.NextDouble() * 22f;
                c.FillCapsuleAA(x, y, x + ((float)rng.NextDouble() - 0.5f) * 8f, y - len, 1.2f, 0.3f, A(LeafDark, 145));
            }

            for (int i = 0; i < 26; i++)
            {
                float x = (float)rng.NextDouble() * W;
                float y = 4f + (float)rng.NextDouble() * 10f;
                c.FillCapsuleAA(x, y, x + ((float)rng.NextDouble() - 0.5f) * 4f, y + 5f, 0.8f, 0.2f, A(GrassDark, 140));
            }

            return c;
        }

        static void CanopyCluster(PixelCanvas c, float cx, float cy, float rx, float ry, System.Random rng)
        {
            c.FillEllipseAA(cx, cy, rx, ry, Leaf);
            c.FillEllipseAA(cx - rx * 0.28f, cy + ry * 0.22f, rx * 0.62f, ry * 0.58f, A(LeafLight, 175));
            c.FillEllipseAA(cx + rx * 0.3f, cy - ry * 0.24f, rx * 0.55f, ry * 0.48f, A(LeafDark, 145));

            int bumps = 9 + rng.Next(7);
            for (int i = 0; i < bumps; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f;
                float d = 0.62f + (float)rng.NextDouble() * 0.35f;
                float x = cx + Mathf.Cos(a) * rx * d;
                float y = cy + Mathf.Sin(a) * ry * d;
                float r = 3f + (float)rng.NextDouble() * 8f;
                c.FillEllipseAA(x, y, r, r * (0.7f + (float)rng.NextDouble() * 0.4f),
                    A(rng.NextDouble() < 0.5 ? LeafLight : Leaf, 190));
            }

            for (int i = 0; i < 12; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f;
                float d = (float)rng.NextDouble() * 0.75f;
                c.FillEllipseAA(cx + Mathf.Cos(a) * rx * d, cy + Mathf.Sin(a) * ry * d,
                    1.2f, 0.7f, A(LeafLight, 100));
            }
        }

        static PixelCanvas Bush(bool hide)
        {
            const int W = 160;
            const int H = 96;
            PixelCanvas c = new PixelCanvas(W, H);
            System.Random rng = new System.Random(hide ? 404 : 405);
            c.FillEllipseAA(80f, 6f, 60f, 7f, new Color32(20, 28, 16, 70));

            c.FillEllipseAA(46f, 40f, 35f, 28f, LeafDark);
            c.FillEllipseAA(112f, 42f, 37f, 30f, LeafDark);
            c.FillEllipseAA(80f, 61f, 54f, 34f, LeafDark);
            c.FillEllipseAA(46f, 40f, 32f, 25f, Leaf);
            c.FillEllipseAA(112f, 42f, 34f, 27f, Leaf);
            c.FillEllipseAA(80f, 61f, 51f, 31f, Leaf);

            for (int i = 0; i < 45; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f;
                float d = 0.35f + (float)rng.NextDouble() * 0.62f;
                float x = 80f + Mathf.Cos(a) * 57f * d;
                float y = 48f + Mathf.Sin(a) * 36f * d;
                float r = 4f + (float)rng.NextDouble() * 9f;
                c.FillEllipseAA(x, y, r, r * 0.75f, A(rng.NextDouble() < 0.55 ? LeafLight : LeafDark, 170));
            }

            for (int i = 0; i < 14; i++)
            {
                float x = 24f + (float)rng.NextDouble() * 112f;
                float y = 60f + (float)rng.NextDouble() * 25f;
                c.FillCapsuleAA(x, y, x + ((float)rng.NextDouble() - 0.5f) * 6f, y + 5f, 1f, 0.25f, A(LeafDark, 145));
            }

            if (!hide)
            {
                for (int i = 0; i < 9; i++)
                {
                    float x = 38f + (float)rng.NextDouble() * 84f;
                    float y = 45f + (float)rng.NextDouble() * 32f;
                    c.FillEllipseAA(x, y, 2.2f, 2.2f, PixelArt.Hex("#d85a5a"));
                    c.FillEllipseAA(x - 0.6f, y + 0.6f, 0.8f, 0.8f, A(Color.white, 160));
                }
            }
            else
            {
                // Entrada de madriguera: arquear el hueco despues de las hojas para que se lea.
                c.FillEllipseAA(80f, 43f, 41f, 34f, LeafDark);
                c.FillEllipseAA(80f, 43f, 36f, 29f, new Color32(25, 34, 18, 255));
                c.FillEllipseAA(80f, 40f, 31f, 25f, new Color32(10, 15, 7, 255));
                c.FillEllipseAA(80f, 34f, 26f, 21f, new Color32(5, 8, 4, 255));
                c.FillRect(49, 7, 62, 24, new Color32(8, 12, 6, 255));
                c.FillEllipseAA(80f, 9f, 33f, 8f, new Color32(16, 23, 12, 255));

                c.FillCapsuleAA(45f, 28f, 57f, 72f, 2.5f, 1f, A(LeafDark, 210));
                c.FillCapsuleAA(115f, 29f, 103f, 71f, 2.5f, 1f, A(LeafDark, 210));
                c.FillCapsuleAA(56f, 74f, 48f, 86f, 1.4f, 0.4f, A(LeafDark, 180));
                c.FillCapsuleAA(104f, 74f, 112f, 86f, 1.4f, 0.4f, A(LeafDark, 180));

                for (int i = 0; i < 12; i++)
                {
                    float x = 46f + (float)rng.NextDouble() * 68f;
                    float y = 69f + (float)rng.NextDouble() * 18f;
                    c.FillEllipseAA(x, y, 3f + (float)rng.NextDouble() * 5f, 2.2f + (float)rng.NextDouble() * 3f,
                        A(LeafLight, 165));
                }
            }

            return c;
        }

        static PixelCanvas RockSprite()
        {
            const int W = 96;
            const int H = 64;
            PixelCanvas c = new PixelCanvas(W, H);
            System.Random rng = new System.Random(505);
            c.FillEllipseAA(48f, 6f, 40f, 6f, new Color32(20, 18, 14, 70));

            c.FillEllipseAA(48f, 27f, 42f, 25f, RockDark);
            c.FillEllipseAA(29f, 33f, 22f, 17f, RockDark);
            c.FillEllipseAA(66f, 34f, 23f, 18f, RockDark);
            c.FillEllipseAA(48f, 27f, 39f, 22f, Rock);
            c.FillEllipseAA(28f, 33f, 19f, 14f, Rock);
            c.FillEllipseAA(67f, 34f, 20f, 15f, Rock);
            c.FillEllipseAA(35f, 42f, 27f, 11f, A(RockLight, 170));
            c.FillEllipseAA(55f, 21f, 23f, 10f, A(RockLight, 110));
            c.FillEllipseAA(49f, 39f, 30f, 7f, A(RockDark, 120));

            for (int i = 0; i < 12; i++)
            {
                float x = 18f + (float)rng.NextDouble() * 60f;
                float y = 16f + (float)rng.NextDouble() * 32f;
                c.LineAA(x, y, x + 2f + (float)rng.NextDouble() * 7f, y - 1f, 0.8f, A(RockDark, 130));
            }

            c.FillEllipseAA(42f, 9f, 28f, 7f, A(Moss, 185));
            c.FillEllipseAA(29f, 13f, 12f, 5f, A(Moss, 150));
            c.FillEllipseAA(64f, 11f, 14f, 5f, A(Moss, 140));

            for (int i = 0; i < 10; i++)
            {
                float x = (float)rng.NextDouble() * W;
                c.FillCapsuleAA(x, 2f, x + 1.5f, 4f, 0.7f, 0.2f, A(GrassDark, 130));
            }
            return c;
        }

        static PixelCanvas Log()
        {
            const int W = 160;
            const int H = 56;
            PixelCanvas c = new PixelCanvas(W, H);
            System.Random rng = new System.Random(606);
            c.FillEllipseAA(80f, 6f, 64f, 6f, new Color32(20, 18, 12, 70));

            c.FillCapsuleAA(20f, 23f, 140f, 23f, 21f, 19f, TrunkDark);
            c.FillCapsuleAA(20f, 24f, 140f, 24f, 18f, 16f, Trunk);
            c.FillCapsuleAA(28f, 35f, 134f, 35f, 7f, 6f, A(TrunkLight, 155));
            c.FillCapsuleAA(26f, 15f, 136f, 16f, 4.5f, 4f, A(TrunkDark, 120));

            c.FillEllipseAA(141f, 24f, 10f, 19f, TrunkDark);
            c.FillEllipseAA(141f, 24f, 7.5f, 16f, TrunkLight);
            c.FillEllipseAA(141f, 24f, 4.8f, 11f, A(TrunkDark, 190));
            c.FillEllipseAA(141f, 24f, 2.4f, 6f, A(TrunkLight, 150));

            for (int i = 0; i < 15; i++)
            {
                float x = 32f + (float)rng.NextDouble() * 98f;
                float y = 18f + (float)rng.NextDouble() * 20f;
                c.LineAA(x, y, x + 6f + (float)rng.NextDouble() * 9f, y + ((float)rng.NextDouble() - 0.5f) * 3f,
                    0.9f, A(TrunkDark, 120));
            }

            c.FillEllipseAA(48f, 40f, 18f, 6f, A(Moss, 190));
            c.FillEllipseAA(98f, 39f, 23f, 5f, A(Moss, 175));
            c.FillEllipseAA(126f, 39f, 10f, 4f, A(Moss, 150));

            for (int i = 0; i < 8; i++)
            {
                float x = 36f + (float)rng.NextDouble() * 80f;
                c.FillCapsuleAA(x, 43f, x + ((float)rng.NextDouble() - 0.5f) * 5f, 48f, 0.9f, 0.2f, A(GrassDark, 145));
            }

            c.FillEllipseAA(38f, 29f, 5.5f, 4f, A(TrunkDark, 90));
            c.FillEllipseAA(38f, 29f, 3.5f, 2.4f, A(TrunkLight, 100));
            return c;
        }

        static PixelCanvas Shelter()
        {
            const int W = 240;
            const int H = 176;
            PixelCanvas c = new PixelCanvas(W, H);
            System.Random rng = new System.Random(707);
            Color32 earth = PixelArt.Hex("#6b4a2f");
            Color32 earthLight = PixelArt.Hex("#8a633f");
            Color32 earthDark = PixelArt.Hex("#3f2b1d");
            c.FillEllipseAA(120f, 10f, 102f, 12f, new Color32(20, 24, 12, 85));

            // Monticulo de tierra cubierto de musgo.
            c.FillEllipseAA(120f, 55f, 105f, 57f, earthDark);
            c.FillEllipseAA(120f, 56f, 99f, 52f, earth);
            c.FillEllipseAA(78f, 72f, 64f, 34f, earth);
            c.FillEllipseAA(161f, 71f, 66f, 35f, earth);
            c.FillEllipseAA(83f, 89f, 56f, 24f, A(earthLight, 175));
            c.FillEllipseAA(158f, 89f, 58f, 24f, A(earthLight, 155));

            for (int i = 0; i < 26; i++)
            {
                float x = 24f + (float)rng.NextDouble() * 190f;
                float y = 66f + (float)rng.NextDouble() * 31f;
                c.FillEllipseAA(x, y, 4f + (float)rng.NextDouble() * 8f, 2.5f + (float)rng.NextDouble() * 4f,
                    A(rng.NextDouble() < 0.5 ? earthLight : earthDark, 100));
            }

            c.FillEllipseAA(120f, 101f, 98f, 34f, LeafDark);
            c.FillEllipseAA(120f, 104f, 92f, 29f, Leaf);
            c.FillEllipseAA(68f, 92f, 39f, 22f, Leaf);
            c.FillEllipseAA(172f, 92f, 39f, 22f, Leaf);
            c.FillEllipseAA(86f, 111f, 47f, 18f, A(LeafLight, 165));
            c.FillEllipseAA(154f, 112f, 46f, 17f, A(LeafLight, 145));

            for (int i = 0; i < 28; i++)
            {
                float x = 24f + (float)rng.NextDouble() * 190f;
                float y = 98f + (float)rng.NextDouble() * 30f;
                c.FillEllipseAA(x, y, 3f + (float)rng.NextDouble() * 7f, 2.2f + (float)rng.NextDouble() * 5f,
                    A(rng.NextDouble() < 0.5 ? LeafLight : LeafDark, 150));
            }

            // Entrada arqueada con marco de troncos.
            c.FillEllipseAA(120f, 49f, 45f, 51f, earthDark);
            c.FillRect(80, 5, 80, 48, earthDark);
            c.FillEllipseAA(120f, 47f, 38f, 45f, new Color32(20, 15, 10, 255));
            c.FillRect(86, 5, 68, 43, new Color32(18, 13, 8, 255));
            c.FillEllipseAA(120f, 42f, 31f, 37f, new Color32(6, 8, 5, 255));
            c.FillRect(92, 5, 56, 34, new Color32(5, 7, 4, 255));
            c.FillEllipseAA(120f, 10f, 29f, 8f, new Color32(32, 23, 14, 255));

            c.FillCapsuleAA(76f, 4f, 79f, 76f, 7.5f, 5f, TrunkDark);
            c.FillCapsuleAA(164f, 4f, 161f, 76f, 7.5f, 5f, TrunkDark);
            c.FillCapsuleAA(78f, 6f, 80f, 72f, 4.5f, 2.8f, A(TrunkLight, 150));
            c.FillCapsuleAA(162f, 6f, 160f, 72f, 4.5f, 2.8f, A(TrunkLight, 145));
            c.FillCapsuleAA(76f, 80f, 164f, 80f, 6f, 6f, TrunkDark);
            c.FillCapsuleAA(78f, 83f, 162f, 83f, 3.4f, 3.4f, A(TrunkLight, 130));

            c.FillCapsuleAA(68f, 62f, 55f, 47f, 2.2f, 0.8f, A(TrunkDark, 160));
            c.FillCapsuleAA(172f, 64f, 185f, 50f, 2.2f, 0.8f, A(TrunkDark, 150));
            c.FillCapsuleAA(96f, 74f, 91f, 57f, 1.4f, 0.5f, A(TrunkDark, 130));
            c.FillCapsuleAA(144f, 75f, 149f, 58f, 1.4f, 0.5f, A(TrunkDark, 130));

            c.FillEllipseAA(34f, 11f, 17f, 8f, RockDark);
            c.FillEllipseAA(34f, 12f, 14f, 6f, Rock);
            c.FillEllipseAA(205f, 10f, 16f, 7f, RockDark);
            c.FillEllipseAA(205f, 11f, 13f, 5f, Rock);
            c.FillCapsuleAA(24f, 5f, 49f, 3f, 4f, 2f, A(Moss, 190));
            c.FillCapsuleAA(216f, 4f, 190f, 3f, 4f, 2f, A(Moss, 180));

            for (int i = 0; i < 12; i++)
            {
                float x = 15f + (float)rng.NextDouble() * 210f;
                float y = 3f + (float)rng.NextDouble() * 7f;
                c.FillCapsuleAA(x, y, x + ((float)rng.NextDouble() - 0.5f) * 6f, y + 7f, 1.1f, 0.3f,
                    A(GrassDark, 150));
            }

            c.FillEllipseAA(200f, 16f, 10f, 7f, TrunkDark);
            c.FillEllipseAA(201f, 18f, 7f, 4f, A(TrunkLight, 180));
            return c;
        }

        static PixelCanvas Ravine()
        {
            const int W = 256;
            const int H = 384;
            PixelCanvas c = new PixelCanvas(W, H);
            System.Random rng = new System.Random(808);
            Color32 top = PixelArt.Hex("#4b3a2a");
            Color32 mid = PixelArt.Hex("#2b2020");
            Color32 bottom = PixelArt.Hex("#120e12");

            for (int y = 0; y < H; y++)
            {
                float t = 1f - y / (float)(H - 1);
                Color32 col = t < 0.45f ? Mix(bottom, mid, t / 0.45f) : Mix(mid, top, (t - 0.45f) / 0.55f);
                c.FillRect(0, y, W, 1, col);
            }

            c.FillRect(0, H - 9, W, 9, new Color32(64, 45, 30, 255));
            c.FillRect(0, H - 26, W, 17, A(PixelArt.Hex("#6b4a2f"), 180));
            c.FillRect(0, H - 31, W, 5, A(PixelArt.Hex("#3a2a1e"), 220));

            for (int side = 0; side < 2; side++)
            {
                float baseX = side == 0 ? 20f : 236f;
                float dir = side == 0 ? 1f : -1f;
                c.FillCapsuleAA(baseX, 18f, baseX + dir * 22f, H - 50f, 18f, 9f, new Color32(28, 20, 18, 230));
                c.FillCapsuleAA(baseX + dir * 5f, 16f, baseX + dir * 15f, H - 60f, 11f, 5f, new Color32(40, 29, 24, 190));

                for (int i = 0; i < 11; i++)
                {
                    float y = 24f + (float)rng.NextDouble() * (H - 70f);
                    float x = baseX + dir * (3f + (float)rng.NextDouble() * 20f);
                    c.FillEllipseAA(x, y, 5f + (float)rng.NextDouble() * 12f, 4f + (float)rng.NextDouble() * 9f,
                        A(rng.NextDouble() < 0.5 ? new Color32(70, 52, 38, 255) : new Color32(24, 18, 16, 255), 120));
                }
            }

            for (int i = 0; i < 14; i++)
            {
                float x = 36f + (float)rng.NextDouble() * 184f;
                float len = 16f + (float)rng.NextDouble() * 70f;
                c.FillCapsuleAA(x, H - 26f, x + ((float)rng.NextDouble() - 0.5f) * 15f, H - 26f - len,
                    1.4f, 0.4f, A(LeafDark, 170));
            }

            for (int i = 0; i < 16; i++)
            {
                float x = 65f + (float)rng.NextDouble() * 126f;
                float y = 18f + (float)rng.NextDouble() * 240f;
                c.FillEllipseAA(x, y, 1.3f, 1.3f, A(PixelArt.Hex("#d9cfa8"), 55));
            }

            return c;
        }

        static PixelCanvas Apple()
        {
            const int W = 56;
            const int H = 56;
            PixelCanvas c = new PixelCanvas(W, H);
            System.Random rng = new System.Random(909);
            c.FillEllipseAA(28f, 32f, 20f, 18f, A(PixelArt.Hex("#9b2a2a"), 80));
            c.FillEllipseAA(28f, 29f, 19.5f, 18f, PixelArt.Hex("#7a1f1f"));
            c.FillEllipseAA(27f, 30f, 17.5f, 16f, PixelArt.Hex("#cf3838"));
            c.FillEllipseAA(22f, 34f, 11f, 10f, A(PixelArt.Hex("#ef6565"), 170));
            c.FillEllipseAA(35f, 22f, 8f, 6f, A(PixelArt.Hex("#8e2424"), 150));

            c.FillCapsuleAA(29f, 45f, 34f, 51f, 2f, 1.2f, PixelArt.Hex("#5d3a1e"));
            c.FillEllipseAA(36f, 47f, 8f, 4.5f, A(PixelArt.Hex("#3f7a35"), 230));
            c.FillEllipseAA(35f, 48f, 5f, 2.5f, A(PixelArt.Hex("#71b453"), 180));
            c.FillEllipseAA(24f, 36f, 2f, 2.7f, A(Color.white, 210));

            for (int i = 0; i < 8; i++)
            {
                float x = 15f + (float)rng.NextDouble() * 26f;
                float y = 18f + (float)rng.NextDouble() * 20f;
                c.FillEllipseAA(x, y, 0.9f, 0.9f, A(Color.white, 45));
            }
            return c;
        }

        static PixelCanvas Heart()
        {
            const int W = 56;
            const int H = 48;
            PixelCanvas c = new PixelCanvas(W, H);
            Color32 outline = PixelArt.Hex("#7a1f1f");
            Color32 red = PixelArt.Hex("#d63b3b");
            Color32 light = PixelArt.Hex("#f27a7a");

            c.FillEllipseAA(19f, 30f, 14f, 13f, outline);
            c.FillEllipseAA(37f, 30f, 14f, 13f, outline);
            c.FillCapsuleAA(18f, 27f, 28f, 8f, 14.5f, 14.5f, outline);
            c.FillEllipseAA(19f, 30f, 12f, 11f, red);
            c.FillEllipseAA(37f, 30f, 12f, 11f, red);
            c.FillCapsuleAA(18f, 28f, 28f, 10f, 12f, 12f, red);

            c.FillEllipseAA(19f, 31f, 8f, 7f, light);
            c.FillEllipseAA(36f, 31f, 7f, 6f, A(light, 140));
            c.FillEllipseAA(18f, 33f, 3f, 3f, A(Color.white, 140));
            return c;
        }

        // ------------------------------------------------------------ Fondos

        static PixelCanvas Sky(int W, int H, bool level)
        {
            PixelCanvas c = new PixelCanvas(W, H);
            Color32 low = PixelArt.Hex("#ffe1a6");
            Color32 mid = PixelArt.Hex("#a8d8e8");
            Color32 high = PixelArt.Hex("#5b8fc4");
            Color32 veryHigh = PixelArt.Hex("#3e6fa8");

            for (int y = 0; y < H; y++)
            {
                float t = y / (float)(H - 1);
                Color32 col;
                if (t < 0.28f) col = Mix(low, mid, t / 0.28f);
                else if (t < 0.72f) col = Mix(mid, high, (t - 0.28f) / 0.44f);
                else col = Mix(high, veryHigh, (t - 0.72f) / 0.28f);
                c.FillRect(0, y, W, 1, col);
            }

            float sunX = W * (level ? 0.72f : 0.78f);
            float sunY = H * (level ? 0.58f : 0.62f);
            float sunR = H * (level ? 0.12f : 0.1f);
            for (int i = 24; i >= 1; i--)
            {
                float rr = sunR * (1f + i * 0.055f);
                c.FillEllipseAA(sunX, sunY, rr, rr, new Color32(255, 229, 153, 6));
            }
            c.FillEllipseAA(sunX, sunY, sunR * 1.08f, sunR * 1.08f, new Color32(255, 238, 170, 46));
            c.FillEllipseAA(sunX, sunY, sunR, sunR, new Color32(255, 242, 180, 225));
            c.FillEllipseAA(sunX - sunR * 0.18f, sunY + sunR * 0.2f, sunR * 0.7f, sunR * 0.7f,
                new Color32(255, 249, 206, 185));

            DrawCloud(c, W * 0.16f, H * 0.72f, H * 0.075f, 0.8f);
            DrawCloud(c, W * 0.42f, H * 0.83f, H * 0.058f, 0.7f);
            DrawCloud(c, W * 0.61f, H * 0.67f, H * 0.048f, 0.55f);
            DrawCloud(c, W * 0.87f, H * 0.77f, H * 0.07f, 0.72f);
            DrawCloud(c, W * 0.33f, H * 0.55f, H * 0.04f, 0.45f);
            if (level)
                DrawCloud(c, W * 0.53f, H * 0.48f, H * 0.034f, 0.35f);

            for (int i = 0; i < 70; i++)
            {
                System.Random rng = new System.Random(9000 + i);
                float x = (float)rng.NextDouble() * W;
                float y = H * 0.2f + (float)rng.NextDouble() * H * 0.5f;
                c.FillEllipseAA(x, y, 1.1f, 0.7f, new Color32(255, 255, 240, 60));
            }

            return c;
        }

        static void DrawCloud(PixelCanvas c, float x, float y, float r, float strength)
        {
            byte a = (byte)(145 * strength);
            c.FillEllipseAA(x, y - r * 0.22f, r * 1.7f, r * 0.58f, new Color32(228, 240, 248, (byte)(a * 0.8f)));
            c.FillEllipseAA(x - r * 0.82f, y, r * 0.95f, r * 0.55f, new Color32(238, 247, 252, a));
            c.FillEllipseAA(x + r * 0.82f, y + r * 0.04f, r * 0.9f, r * 0.52f, new Color32(242, 249, 255, a));
            c.FillEllipseAA(x - r * 0.35f, y + r * 0.16f, r * 0.9f, r * 0.48f, new Color32(246, 251, 255, a));
            c.FillEllipseAA(x + r * 0.35f, y + r * 0.2f, r * 0.85f, r * 0.45f, new Color32(238, 247, 252, a));
            c.FillEllipseAA(x - r * 0.18f, y - r * 0.2f, r * 0.9f, r * 0.5f, new Color32(255, 255, 255, (byte)(a * 0.95f)));
            c.FillEllipseAA(x + r * 0.18f, y - r * 0.08f, r * 0.62f, r * 0.4f, new Color32(255, 255, 255, (byte)(a * 0.8f)));
            c.FillEllipseAA(x, y + r * 0.3f, r * 1.2f, r * 0.34f, new Color32(215, 232, 244, (byte)(a * 0.55f)));
        }

        static PixelCanvas ForestStrip(int W, int H, int variant)
        {
            PixelCanvas c = new PixelCanvas(W, H);
            System.Random rng = new System.Random(variant == 1 ? 1111 : 2222);
            bool far = variant == 1;

            Color32 ground = far ? PixelArt.Hex("#456b59") : PixelArt.Hex("#203d2a");
            Color32 groundLight = far ? PixelArt.Hex("#5a8067") : PixelArt.Hex("#345b3d");
            Color32 back = far ? PixelArt.Hex("#547b68") : PixelArt.Hex("#294b35");
            Color32 backLight = far ? PixelArt.Hex("#6f947e") : PixelArt.Hex("#3b6347");
            Color32 trunk = far ? PixelArt.Hex("#4c6d58") : PixelArt.Hex("#35533a");
            Color32 canopy = far ? PixelArt.Hex("#5c876e") : PixelArt.Hex("#356b3d");
            Color32 canopyLight = far ? PixelArt.Hex("#82a98e") : PixelArt.Hex("#5f9a58");
            Color32 canopyDark = far ? PixelArt.Hex("#456f59") : PixelArt.Hex("#1e452b");

            float groundH = H * (far ? 0.13f : 0.1f);
            for (int x = 0; x < W; x++)
            {
                float h = groundH + Mathf.Sin(x * 0.008f + variant) * H * 0.02f;
                c.FillRect(x, 0, 1, Mathf.RoundToInt(h), ground);
                c.FillRect(x, 0, 1, Mathf.Max(1, Mathf.RoundToInt(h * 0.55f)), groundLight);
            }

            // Copas traseras: una franja continua de bosque, con borde irregular.
            int backCount = W / (far ? 12 : 14);
            for (int i = 0; i < backCount; i++)
            {
                float x = -20f + (i + 0.5f) * (W + 40f) / backCount;
                float y = H * 0.62f + Mathf.Sin(x * 0.009f + variant) * H * 0.045f
                          + (float)rng.NextDouble() * H * 0.055f;
                float rx = H * (far ? 0.022f : 0.028f) * (0.7f + (float)rng.NextDouble() * 0.85f);
                float ry = H * (far ? 0.04f : 0.05f) * (0.7f + (float)rng.NextDouble() * 0.8f);
                c.FillEllipseAA(x, y, rx, ry, A(rng.NextDouble() < 0.4 ? backLight : back, 245));
            }

            // Troncos visibles bajo la masa de copas (gruesos y superpuestos).
            int trunks = far ? 48 : 58;
            for (int i = 0; i < trunks; i++)
            {
                float x = (float)rng.NextDouble() * W;
                float baseY = groundH - 4f + Mathf.Sin(x * 0.008f + variant) * H * 0.012f;
                float topY = H * (0.52f + (float)rng.NextDouble() * 0.09f);
                float tw = H * (far ? 0.008f : 0.012f) * (0.75f + (float)rng.NextDouble() * 0.8f);
                float lean = ((float)rng.NextDouble() - 0.5f) * H * 0.03f;
                c.FillCapsuleAA(x, baseY, x + lean, topY, tw, tw * 0.55f, trunk);
                if (!far)
                {
                    c.FillCapsuleAA(x, baseY, x - tw * 2.3f, baseY + H * 0.02f, tw * 0.65f, tw * 0.3f, trunk);
                    c.FillCapsuleAA(x, baseY, x + tw * 2.5f, baseY + H * 0.015f, tw * 0.6f, tw * 0.28f, trunk);
                }
                if (rng.NextDouble() < 0.55)
                    c.FillCapsuleAA(x + lean, topY - H * 0.08f, x + lean + ((float)rng.NextDouble() - 0.5f) * H * 0.1f,
                        topY + H * 0.02f, tw * 0.45f, tw * 0.18f, trunk);
            }

            // Copas medias y delanteras: grandes masas que se solapan.
            int midCount = W / (far ? 17 : 19);
            for (int i = 0; i < midCount; i++)
            {
                float x = -30f + (i + 0.5f) * (W + 60f) / midCount;
                float y = H * 0.58f + Mathf.Sin(x * 0.008f + i * 0.7f) * H * 0.055f
                          + (float)rng.NextDouble() * H * 0.06f;
                float rx = H * (far ? 0.03f : 0.04f) * (0.75f + (float)rng.NextDouble() * 0.8f);
                float ry = H * (far ? 0.055f : 0.07f) * (0.7f + (float)rng.NextDouble() * 0.75f);
                c.FillEllipseAA(x, y, rx, ry, A(rng.NextDouble() < 0.35 ? canopyLight : canopy, 225));
            }

            int topCount = W / (far ? 26 : 30);
            for (int i = 0; i < topCount; i++)
            {
                float x = -20f + (i + 0.5f) * (W + 40f) / topCount;
                float y = H * 0.69f + Mathf.Sin(x * 0.012f + variant) * H * 0.035f
                          + (float)rng.NextDouble() * H * 0.045f;
                float rx = H * (far ? 0.018f : 0.024f) * (0.7f + (float)rng.NextDouble() * 0.9f);
                float ry = H * (far ? 0.028f : 0.04f) * (0.7f + (float)rng.NextDouble() * 0.8f);
                c.FillEllipseAA(x, y, rx, ry, A(rng.NextDouble() < 0.5 ? canopyLight : canopy, 230));
            }

            // Textura de hojas, luces y huecos.
            int texture = W / (far ? 24 : 20);
            for (int i = 0; i < texture; i++)
            {
                float x = (float)rng.NextDouble() * W;
                float y = H * (0.48f + (float)rng.NextDouble() * 0.28f);
                float r = H * (far ? 0.008f : 0.012f) * (0.5f + (float)rng.NextDouble() * 1.2f);
                c.FillEllipseAA(x, y, r * 1.4f, r, A(rng.NextDouble() < 0.55 ? canopyLight : canopyDark,
                    (byte)(far ? 65 : 95)));
            }

            // Arbustos y helechos en la base.
            int shrubs = far ? 80 : 110;
            for (int i = 0; i < shrubs; i++)
            {
                float x = (float)rng.NextDouble() * W;
                float y = H * 0.03f + (float)rng.NextDouble() * H * 0.08f;
                float r = H * (far ? 0.016f : 0.022f) * (0.5f + (float)rng.NextDouble() * 1.2f);
                c.FillEllipseAA(x, y, r * 1.6f, r, A(rng.NextDouble() < 0.45 ? canopyLight : canopy, 220));
                if (!far)
                    c.FillCapsuleAA(x, y, x + ((float)rng.NextDouble() - 0.5f) * r * 2.4f, y + r * 1.5f,
                        1.3f, 0.35f, A(canopyDark, 170));
            }

            // Oscurecer la base para integrar con el suelo del nivel.
            for (int y = 0; y < Mathf.RoundToInt(groundH); y++)
            {
                float t = y / Mathf.Max(1f, groundH);
                c.FillRect(0, y, W, 1, A(ground, (byte)(180 + t * 60)));
            }

            return c;
        }

        static void ForestCanopy(PixelCanvas c, float x, float y, float w, bool far,
            Color32 main, Color32 light, Color32 dark, System.Random rng)
        {
            float h = w * (0.78f + (float)rng.NextDouble() * 0.35f);
            c.FillEllipseAA(x, y, w * 1.28f, h * 1.1f, dark);
            c.FillEllipseAA(x - w * 0.58f, y + h * 0.1f, w * 0.72f, h * 0.72f, dark);
            c.FillEllipseAA(x + w * 0.6f, y + h * 0.04f, w * 0.66f, h * 0.68f, dark);

            c.FillEllipseAA(x, y, w * 1.15f, h, main);
            c.FillEllipseAA(x - w * 0.55f, y + h * 0.12f, w * 0.66f, h * 0.64f, main);
            c.FillEllipseAA(x + w * 0.58f, y + h * 0.06f, w * 0.58f, h * 0.58f, main);
            c.FillEllipseAA(x - w * 0.15f, y + h * 0.3f, w * 0.75f, h * 0.48f, A(light, far ? (byte)100 : (byte)145));
            c.FillEllipseAA(x + w * 0.3f, y + h * 0.16f, w * 0.5f, h * 0.4f, A(light, far ? (byte)75 : (byte)120));
            c.FillEllipseAA(x + w * 0.2f, y - h * 0.35f, w * 0.42f, h * 0.3f, A(dark, 125));

            int bumps = far ? 4 : 8;
            for (int i = 0; i < bumps; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f;
                float d = 0.55f + (float)rng.NextDouble() * 0.45f;
                c.FillEllipseAA(x + Mathf.Cos(a) * w * d, y + Mathf.Sin(a) * h * d * 0.8f,
                    w * (0.16f + (float)rng.NextDouble() * 0.2f), h * 0.16f,
                    A(rng.NextDouble() < 0.5 ? light : main, far ? (byte)95 : (byte)145));
            }
        }
    }
}
