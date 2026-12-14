using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SpaceDefender.Editor
{
    // Gera pixel art original com formas simples, incluindo quadros de animação.
    internal static class StationSpriteFactory
    {
        private static readonly Color32 Dark = new(15, 24, 43, 255);
        private static readonly Color32 Steel = new(44, 64, 88, 255);
        private static readonly Color32 Edge = new(86, 123, 151, 255);
        private static readonly Color32 Ice = new(194, 226, 232, 255);
        private static readonly Color32 White = new(247, 251, 240, 255);
        private static readonly Color32 Cyan = new(44, 239, 226, 255);
        private static readonly Color32 Blue = new(31, 117, 159, 255);
        private static readonly Color32 Amber = new(255, 173, 84, 255);
        private static readonly Color32 Coral = new(244, 96, 99, 255);
        private static readonly Color32 Green = new(93, 248, 163, 255);

        internal static Sprite Astronaut(string folder, string name, int stride, bool airborne = false)
        {
            return Create(folder, name, 32, 40, canvas =>
            {
                int lift = airborne ? 4 : Mathf.Abs(stride) / 2;
                canvas.Rect(7, 14 + lift, 6, 15, Dark);
                canvas.Rect(8, 16 + lift, 4, 11, Edge);
                canvas.Rect(9, 19 + lift, 2, 5, Blue);
                SuitLeg(canvas, 13 - stride, 2, 16 + lift);
                SuitLeg(canvas, 19 + stride, 2 + Mathf.Abs(stride), 16 + lift);
                canvas.Rect(11, 12 + lift, 12, 14, Dark);
                canvas.Rect(12, 15 + lift, 10, 10, Ice);
                canvas.Rect(13, 18 + lift, 8, 6, White);
                canvas.Rect(14, 14 + lift, 7, 2, Blue);
                canvas.Rect(15, 19 + lift, 5, 3, Steel);
                canvas.Rect(16, 20 + lift, 2, 1, Cyan);
                canvas.Rect(21, 13 + lift + stride / 2, 5, 11, Dark);
                canvas.Rect(22, 15 + lift + stride / 2, 3, 8, Ice);
                canvas.Rect(22, 14 + lift + stride / 2, 3, 3, Blue);
                canvas.Rect(10, 25 + lift, 17, 7, Dark);
                canvas.Rect(12, 24 + lift, 13, 10, Dark);
                canvas.Rect(12, 26 + lift, 13, 6, White);
                canvas.Rect(14, 25 + lift, 9, 8, Ice);
                canvas.Rect(16, 26 + lift, 10, 5, Blue);
                canvas.Rect(19, 28 + lift, 7, 3, Cyan);
                canvas.Rect(20, 29 + lift, 4, 1, White);
                canvas.Rect(12, 27 + lift, 2, 3, Amber);
            });
        }

        private static void SuitLeg(PixelCanvas canvas, int x, int y, int top)
        {
            canvas.Rect(x - 1, y, 8, 4, Dark);
            canvas.Rect(x, y + 3, 6, top - y - 3, Dark);
            canvas.Rect(x + 1, y + 5, 4, top - y - 5, Ice);
            canvas.Rect(x + 1, y + 3, 4, 2, Blue);
            canvas.Rect(x + 2, y + 1, 4, 1, Edge);
        }

        internal static Sprite Robot(string folder, string name, int phase)
        {
            return Create(folder, name, 32, 30, canvas =>
            {
                canvas.Rect(3, 2, 26, 10, Dark);
                canvas.Rect(5, 3, 22, 7, Steel);
                for (int x = 6 + phase; x < 27; x += 5)
                    canvas.Rect(x, 4, 2, 5, Edge);
                canvas.Rect(7, 8, 19, 13, Dark);
                canvas.Rect(9, 10, 15, 9, Edge);
                canvas.Rect(10, 11, 13, 2, Amber);
                canvas.Rect(12, 15, 13, 9, Dark);
                canvas.Rect(13, 16, 11, 7, Steel);
                canvas.Rect(17, 18, 9, 4, Coral);
                canvas.Rect(21, 19, 4, 2, Amber);
                canvas.Rect(13, 24, 2, 4, Edge);
                canvas.Rect(12, 27, 3, 2, Coral);
            });
        }

        internal static Sprite Platform(string folder) => Create(folder, "Plataforma", 64, 16, canvas =>
        {
            canvas.Rect(0, 0, 64, 16, Dark);
            canvas.Rect(0, 2, 64, 12, Steel);
            canvas.Rect(0, 13, 64, 3, Edge);
            canvas.Rect(0, 15, 64, 1, Ice);
            for (int x = 0; x < 64; x += 16)
            {
                canvas.Rect(x, 2, 1, 11, Dark);
                canvas.Rect(x + 3, 5, 10, 4, Dark);
                canvas.Rect(x + 4, 6, 6, 2, Blue);
                canvas.Rect(x + 5, 7, 3, 1, Cyan);
                canvas.Rect(x + 12, 10, 2, 2, Edge);
            }
        });

        internal static Sprite Ladder(string folder) => Create(folder, "Escada", 20, 12, canvas =>
        {
            canvas.Rect(3, 0, 4, 12, Dark);
            canvas.Rect(13, 0, 4, 12, Dark);
            canvas.Rect(4, 0, 2, 12, Edge);
            canvas.Rect(14, 0, 2, 12, Edge);
            canvas.Rect(5, 4, 10, 4, Steel);
            canvas.Rect(5, 7, 10, 1, Cyan);
            canvas.Rect(5, 2, 1, 2, Amber);
            canvas.Rect(14, 2, 1, 2, Amber);
        });

        internal static Sprite Cell(string folder) => Create(folder, "Celula", 24, 24, canvas =>
        {
            canvas.Rect(5, 5, 14, 14, new Color32(50, 249, 204, 54));
            canvas.Rect(8, 3, 8, 18, Steel);
            canvas.Rect(6, 6, 12, 12, Dark);
            canvas.Rect(8, 6, 8, 12, Cyan);
            canvas.Rect(10, 6, 4, 12, Green);
            canvas.Rect(10, 8, 2, 8, White);
            canvas.Rect(8, 3, 8, 3, Ice);
            canvas.Rect(8, 18, 8, 3, Ice);
            canvas.Rect(3, 11, 2, 2, Green);
            canvas.Rect(19, 14, 2, 2, Green);
        });

        internal static Sprite Door(string folder, bool open)
        {
            return Create(folder, open ? "PortaAberta" : "PortaFechada", 48, 64, canvas =>
            {
                canvas.Rect(0, 0, 48, 64, Dark);
                canvas.Rect(3, 2, 42, 59, Steel);
                canvas.Rect(6, 3, 36, 54, Edge);
                canvas.Rect(9, 4, 30, 50, Dark);
                canvas.Rect(10, 5, 28, 47, open ? Blue : Steel);
                if (open)
                {
                    canvas.Rect(13, 5, 22, 45, new Color32(14, 58, 74, 255));
                    canvas.Rect(21, 11, 6, 24, Cyan);
                    canvas.Rect(16, 27, 16, 4, Cyan);
                    canvas.Rect(19, 31, 10, 3, Cyan);
                    canvas.Rect(22, 34, 4, 2, White);
                }
                else
                {
                    for (int y = 8; y < 50; y += 8)
                        canvas.Rect(10, y, 28, 1, Dark);
                    canvas.Rect(23, 5, 2, 47, Dark);
                    canvas.Rect(17, 23, 14, 7, Dark);
                    canvas.Rect(20, 25, 8, 3, Amber);
                }
                Color32 signal = open ? Green : Coral;
                canvas.Rect(14, 56, 20, 5, Dark);
                canvas.Rect(17, 57, 14, 3, signal);
                canvas.Rect(5, 12, 2, 31, signal);
                canvas.Rect(41, 12, 2, 31, signal);
            });
        }

        internal static Sprite Hazard(string folder) => Create(folder, "PisoEletrificado", 44, 20, canvas =>
        {
            canvas.Rect(0, 0, 44, 7, Dark);
            canvas.Rect(0, 1, 44, 3, Steel);
            for (int x = 1; x < 41; x += 10)
            {
                canvas.Rect(x, 4, 7, 4, Amber);
                canvas.Rect(x + 3, 7, 4, 3, Coral);
                canvas.Rect(x + 5, 10, 3, 3, Amber);
                canvas.Rect(x + 3, 13, 3, 3, Coral);
            }
        });

        internal static Sprite Wall(string folder) => Create(folder, "PainelDaEstacao", 96, 96, canvas =>
        {
            var wall = new Color32(16, 30, 49, 255);
            var panel = new Color32(22, 40, 60, 255);
            canvas.Rect(0, 0, 96, 96, wall);
            canvas.Rect(3, 4, 90, 88, panel);
            canvas.Rect(6, 70, 84, 21, Dark);
            canvas.Rect(12, 73, 72, 14, new Color32(12, 26, 45, 255));
            canvas.Rect(17, 81, 2, 2, Edge);
            canvas.Rect(50, 76, 1, 2, Edge);
            canvas.Rect(75, 83, 2, 1, Ice);
            canvas.Rect(11, 46, 74, 1, Steel);
            canvas.Rect(18, 20, 60, 24, wall);
            for (int x = 23; x < 73; x += 7)
                canvas.Rect(x, 26, 3, 12, Steel);
            canvas.Rect(8, 8, 80, 3, Steel);
            canvas.Rect(12, 9, 12, 1, Blue);
            canvas.Rect(76, 9, 8, 1, Blue);
        });

        internal static Sprite Landmark(string folder, int theme)
        {
            string name = theme switch { 0 => "VisorOrbital", 1 => "TanqueLaboratorio", _ => "ColunaReator" };
            return Create(folder, name, 112, 72, canvas =>
            {
                canvas.Rect(4, 4, 104, 64, Dark);
                canvas.Rect(8, 9, 96, 54, Steel);
                canvas.Rect(10, 11, 92, 50, new Color32(17, 34, 53, 255));
                canvas.Rect(12, 58, 88, 2, Edge);
                if (theme == 0)
                {
                    canvas.Rect(17, 16, 78, 40, new Color32(10, 21, 42, 255));
                    for (int i = 0; i < 19; i++)
                        canvas.Rect(20 + i * 31 % 70, 18 + i * 19 % 34, i % 3 == 0 ? 2 : 1, 1, Edge);
                    canvas.Rect(42, 23, 37, 19, new Color32(33, 91, 123, 255));
                    canvas.Rect(47, 20, 27, 26, new Color32(33, 91, 123, 255));
                    canvas.Rect(49, 38, 23, 5, new Color32(64, 134, 158, 255));
                    canvas.Rect(34, 30, 53, 2, Edge);
                }
                else
                {
                    Color32 body = theme == 1 ? new Color32(36, 97, 90, 255) : new Color32(112, 58, 45, 255);
                    Color32 stripe = theme == 1 ? new Color32(72, 140, 127, 255) : new Color32(181, 102, 57, 255);
                    for (int x = 22; x <= 76; x += 27)
                    {
                        canvas.Rect(x, 16, 14, 40, Dark);
                        canvas.Rect(x + 2, 20, 10, 32, body);
                        for (int y = 24; y < 52; y += 7)
                            canvas.Rect(x + 2, y, 10, 2, stripe);
                        canvas.Rect(x - 2, 17, 18, 5, Steel);
                        canvas.Rect(x - 2, 51, 18, 5, Edge);
                    }
                }
                canvas.Rect(15, 12, 82, 2, Steel);
            });
        }

        private static Sprite Create(string folder, string name, int width, int height, Action<PixelCanvas> draw)
        {
            string path = $"{folder}/{name}.png";
            Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (existing != null)
                return existing;

            var canvas = new PixelCanvas(width, height);
            draw(canvas);
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(canvas.Pixels);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 24;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private sealed class PixelCanvas
        {
            private readonly int width;
            private readonly int height;
            internal Color32[] Pixels { get; }

            internal PixelCanvas(int width, int height)
            {
                this.width = width;
                this.height = height;
                Pixels = new Color32[width * height];
            }

            internal void Rect(int x, int y, int w, int h, Color32 color)
            {
                for (int row = Mathf.Max(0, y); row < Mathf.Min(height, y + h); row++)
                    for (int col = Mathf.Max(0, x); col < Mathf.Min(width, x + w); col++)
                        Pixels[row * width + col] = color;
            }
        }
    }
}
