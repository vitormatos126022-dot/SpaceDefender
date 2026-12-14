using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace SpaceDefender.Editor
{
    internal static class StationTypography
    {
        private const string Folder = "Assets/SpaceDefender/Art/Tipografia";

        internal static TMP_FontAsset LoadFont()
        {
            const string path = Folder + "/Inter-Regular SDF.asset";
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (font != null) return font;

            var source = AssetDatabase.LoadAssetAtPath<Font>(Folder + "/Inter-Regular.otf");
            if (source == null) throw new InvalidOperationException("A fonte Inter não foi encontrada na pasta Tipografia.");

            // O atlas estático mantém os acentos e sinais disponíveis também no executável.
            font = TMP_FontAsset.CreateFontAsset(source, 144, 14, GlyphRenderMode.SDFAA,
                2048, 2048, AtlasPopulationMode.Dynamic, false);
            if (font == null) throw new InvalidOperationException("Não foi possível gerar o atlas SDF da fonte Inter.");
            string glyphs = new string(Enumerable.Range(32, 95).Select(value => (char)value).ToArray()) +
                "ÀÁÂÃÄÇÉÊËÍÎÏÓÔÕÖÚÛÜàáâãäçéêëíîïóôõöúûüºª·–—…×→←↑↓";
            if (!font.TryAddCharacters(glyphs, out string missing, true))
                throw new InvalidOperationException($"O atlas Inter não contém estes caracteres: {missing}");

            font.name = "Inter-Regular SDF";
            font.atlasPopulationMode = AtlasPopulationMode.Static;
            font.atlasTexture.name = "Inter SDF Atlas";
            font.atlasTexture.filterMode = FilterMode.Bilinear;
            font.atlasTexture.wrapMode = TextureWrapMode.Clamp;
            var shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/TextMesh Pro/Shaders/TMP_SDF.shader");
            if (shader == null) throw new InvalidOperationException("Shader SDF do TextMeshPro não encontrado.");
            font.material.shader = shader;
            font.material.name = "Inter SDF";
            font.material.SetFloat(ShaderUtilities.ID_Sharpness, 0);
            AssetDatabase.CreateAsset(font, path);
            AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
            AssetDatabase.AddObjectToAsset(font.material, font);
            EditorUtility.SetDirty(font);
            AssetDatabase.SaveAssets();
            return font;
        }

        internal static Material LoadStatusMaterial(TMP_FontAsset font)
        {
            const string path = Folder + "/Inter HUD Mensagem.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            // A borda SDF mantém o contraste da mensagem sobre partes claras do cenário.
            material = new Material(font.material) { name = "Inter HUD Mensagem" };
            material.SetColor(ShaderUtilities.ID_OutlineColor, new Color32(4, 12, 23, 255));
            material.SetFloat(ShaderUtilities.ID_OutlineWidth, .15f);
            material.SetFloat(ShaderUtilities.ID_OutlineSoftness, .03f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
