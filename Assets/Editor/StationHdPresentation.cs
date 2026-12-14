using System;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace SpaceDefender.Editor
{
    public static partial class SpaceDefenderSetup
    {
        internal const string FinalArt = Root + "/Art/Definitiva";
        internal static bool UsesFinalArt => File.Exists(FinalArt + "/Astronauta/Parado01.png");

        internal static Sprite ImportFinalSprite(string name, float ppu = 100)
        {
            string path = $"{FinalArt}/{name}.png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
                throw new InvalidOperationException($"A arte definitiva está incompleta: {path}");
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single ||
                importer.spritePixelsPerUnit != ppu || settings.spriteMeshType != SpriteMeshType.FullRect ||
                importer.filterMode != FilterMode.Bilinear || !importer.alphaIsTransparency ||
                importer.mipmapEnabled || importer.textureCompression != TextureImporterCompression.Uncompressed)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = ppu;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = 2048;
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteAlignment = (int)SpriteAlignment.Center;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void UseDefaultSprite(ref Sprite field, string path, float ppu = 100)
        {
            if (field == null) field = ImportFinalSprite(path, ppu);
        }

        private static void BindFinalProfile(StationVisualProfile profile)
        {
            if (!UsesFinalArt) return;
            UseDefaultSprite(ref profile.astronautIdle, "Astronauta/Parado01");
            UseDefaultSprite(ref profile.robotIdle, "Robos/Patrulha01");
            UseDefaultSprite(ref profile.platform, "Objetos/Plataforma", 78);
            UseDefaultSprite(ref profile.laboratoryPlatform, "Objetos/PlataformaVerde", 78);
            UseDefaultSprite(ref profile.reactorPlatform, "Objetos/PlataformaReator", 63);
            UseDefaultSprite(ref profile.ladder, "Objetos/Escada");
            UseDefaultSprite(ref profile.cell, "Objetos/Celula");
            UseDefaultSprite(ref profile.doorClosed, "Objetos/PortaFechada");
            UseDefaultSprite(ref profile.doorOpen, "Objetos/PortaAberta");
            UseDefaultSprite(ref profile.hazard, "Objetos/Espinhos");
            UseDefaultSprite(ref profile.stationBackground, "Cenarios/Estacao");
            UseDefaultSprite(ref profile.laboratoryBackground, "Cenarios/Laboratorio");
            UseDefaultSprite(ref profile.reactorBackground, "Cenarios/Reator");
            UseDefaultSprite(ref profile.menuPortrait, "Astronauta/Heroi");
            EditorUtility.SetDirty(profile);
        }

        private static void BuildScenicPlate(Transform parent, Camera view, Sprite scenery, StationSector sector)
        {
            var root = Child(parent, "Arte em paralaxe · sem colisão");
            var wall = AddSprite(Child(root.transform, "Parede de fundo"), scenery, -30);
            wall.color = new Color(.57f, .64f, .70f);
            MakeUnlit(wall);
            wall.transform.position = new Vector3(view.transform.position.x, 2.75f);
            wall.transform.localScale = Vector3.one * 1.6f;
            Sprite glow = EffectSprite("LuzDifusa", false);
            var motes = new SpriteRenderer[26];
            for (int i = 0; i < motes.Length; i++)
            {
                motes[i] = AddSprite(Child(root.transform, $"Partícula {i + 1}"), glow, -7);
                motes[i].color = sector.Accent;
                motes[i].transform.localScale = Vector3.one * (.075f + .035f * (i % 4));
                MakeUnlit(motes[i]);
            }
            root.AddComponent<StationScenicMotion>().Configure(view, wall, motes, sector.Width);

            for (float x = 6; x < sector.Width; x += 11)
                AddAreaLight(root.transform, new Vector2(x, 3.1f), sector.Accent, 4.1f, .29f);
        }

        private static void AddAreaLight(Transform parent, Vector2 position, Color color, float radius, float intensity)
        {
            var obj = Child(parent, "Luz de ambiente");
            obj.transform.localPosition = position;
            var light = obj.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.pointLightInnerRadius = radius * .17f;
            light.pointLightOuterRadius = radius;
            light.color = color;
            light.intensity = intensity;
        }

        private static void MakeUnlit(SpriteRenderer renderer)
        {
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) return;
            string path = FinalArt + "/Interface/MaterialSemLuz.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader) { name = "MaterialSemLuz" };
                AssetDatabase.CreateAsset(material, path);
            }
            renderer.sharedMaterial = material;
        }

        private static Sprite EffectSprite(string name, bool horizontal)
        {
            string path = $"{FinalArt}/Interface/{name}.png";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null) return sprite;

            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = (x + .5f) / size;
                    float v = (y + .5f) / size;
                    float alpha = horizontal
                        ? Mathf.Lerp(.99f, .03f, Mathf.SmoothStep(0, 1, u))
                        : Mathf.Pow(Mathf.Max(0, 1 - Vector2.Distance(new Vector2(u, v), new Vector2(.5f, .5f)) * 2), 2.6f);
                    pixels[y * size + x] = new Color(1, 1, 1, alpha);
                }
            texture.SetPixels(pixels);
            texture.Apply();
            Directory.CreateDirectory(FinalArt + "/Interface");
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            return ImportFinalSprite("Interface/" + name);
        }

        private static Image FullImage(Transform parent, string name, Sprite art, Color tint)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = obj.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var image = obj.GetComponent<Image>();
            image.sprite = art;
            image.color = tint;
            image.raycastTarget = false;
            return image;
        }
    }
}
