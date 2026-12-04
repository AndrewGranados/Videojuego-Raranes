using UnityEditor;
using UnityEngine;

namespace Raranes.EditorTools
{
    /// <summary>
    /// Configura automáticamente el arte de vista superior (Assets/Art/TopDown), los sprites
    /// mejorados de los personajes (Assets/Art/Characters/Nico|Ssspencer|Raranes/) y la música nueva.
    /// No toca las hojas generadas por PixelArt (Assets/Art/Characters/Nico.png, etc.).
    /// </summary>
    public class TopDownImporter : AssetPostprocessor
    {
        const string TopDown = "Assets/Art/TopDown/";
        const string Chars = "Assets/Art/Characters/";

        static bool IsCharacterFrame(string path)
        {
            if (!path.StartsWith(Chars)) return false;
            string rest = path.Substring(Chars.Length);
            return rest.Contains("/"); // está dentro de una subcarpeta
        }

        void OnPreprocessTexture()
        {
            bool td = assetPath.StartsWith(TopDown);
            bool ch = IsCharacterFrame(assetPath);
            if (!td && !ch) return;

            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;

            var s = new TextureImporterSettings();
            ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.spriteExtrude = 1;
            s.mipmapEnabled = false;
            s.alphaIsTransparency = true;
            s.filterMode = FilterMode.Bilinear;
            s.wrapMode = TextureWrapMode.Clamp;

            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            bool bottom = ch || file.StartsWith("prop_");
            s.spriteAlignment = (int)(bottom ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
            s.spritePixelsPerUnit = Ppu(assetPath, file);
            ti.SetTextureSettings(s);
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.maxTextureSize = 2048;
        }

        static float Ppu(string path, string file)
        {
            if (path.Contains("/Characters/Nico/")) return 230f;
            if (path.Contains("/Characters/Ssspencer/")) return 170f;
            if (path.Contains("/Characters/Raranes/")) return 180f;
            if (file.StartsWith("tile_")) return 128f;
            switch (file)
            {
                case "fx_path": return 128f;
                case "fx_shadow": return 170f;
                case "fx_dust": return 200f;
                case "fx_glow": return 128f;
                case "fx_firefly": return 160f;
                case "fx_crown_a":
                case "fx_crown_b": return 64f;
                case "prop_stone": return 128f;
                case "prop_bridge": return 128f;
                case "prop_pine": return 120f;
                case "prop_tree": return 125f;
                case "prop_tree_ssspencer": return 88f;
                case "prop_log": return 95f;
                case "prop_rock": return 85f;
                case "prop_rock_big": return 78f;
                case "prop_stump": return 85f;
                case "prop_flower_pink":
                case "prop_flower_yellow":
                case "prop_flower_blue": return 135f;
                case "prop_grass": return 115f;
                case "prop_bush": return 62f;
                case "prop_refuge": return 82f;
                case "prop_ladder": return 110f;
                case "prop_hole": return 120f;
                case "prop_sign": return 110f;
                case "item_heart": return 80f;
                case "item_apple": return 80f;
                case "ui_arrow": return 100f;
                // Nivel 2 — El bosque profundo
                case "prop_liana": return 110f;
                case "prop_tree_deep":
                case "prop_tree_deep_b": return 120f;
                case "prop_root":
                case "prop_root_v": return 100f;
                case "fx_pit": return 100f;
                case "prop_snakehole": return 110f;
                case "prop_mushroom_red":
                case "prop_mushroom_blue": return 130f;
                case "prop_fern": return 120f;
                case "prop_mossrock": return 95f;
                case "fx_mist": return 64f;
                case "fx_branch_end": return 128f;
                // Nivel 4 — El territorio de Ssspencer (TerritoryArt)
                case "fx_snaketrack": return 100f;
                case "fx_shedskin": return 100f;
                case "fx_ravine": return 100f;
                case "prop_deadtree": return 120f;
                case "prop_spire": return 100f;
                case "prop_cave": return 100f;
                case "prop_goldtree": return 100f;
                // Nivel 3 — El pantano (SwampArt)
                case "fx_lilypad":
                case "fx_lilypad_old": return 75f;
                case "prop_plant_closed":
                case "prop_plant_open": return 105f;
                case "prop_reeds": return 110f;
                case "prop_hollowlog": return 100f;
                // Nivel 5 — La gran manzana
                case "item_bigapple": return 80f;
                case "prop_bramble": return 100f;
            }
            return 100f;
        }

        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Audio/")) return;
            var ai = (AudioImporter)assetImporter;
            bool music = assetPath.StartsWith("Assets/Audio/Music/");
            var s = ai.defaultSampleSettings;
            if (music)
            {
                ai.forceToMono = false;
                ai.loadInBackground = true;
                s.loadType = AudioClipLoadType.CompressedInMemory;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.7f;
            }
            else
            {
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = AudioCompressionFormat.PCM;
            }
            ai.defaultSampleSettings = s;
        }
    }
}
