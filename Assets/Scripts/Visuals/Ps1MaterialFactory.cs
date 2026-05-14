using UnityEngine;

namespace Massena.Visuals
{
    /// <summary>Creates crunchy unlit/low-spec materials and procedural pixel textures.</summary>
    public sealed class Ps1MaterialFactory : MonoBehaviour
    {
        public Material Make(string name, Color baseColor, int textureSize = 16, float noise = 0.18f)
        {
            var texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat,
                name = name + "_pixel_texture"
            };

            for (var y = 0; y < textureSize; y++)
            {
                for (var x = 0; x < textureSize; x++)
                {
                    var checker = ((x / 2 + y / 2) % 2 == 0) ? 1f : 0.78f;
                    var grain = Random.Range(1f - noise, 1f + noise);
                    texture.SetPixel(x, y, Quantize(baseColor * checker * grain));
                }
            }

            texture.Apply(false, true);
            var mat = new Material(Shader.Find("Standard"))
            {
                name = name,
                mainTexture = texture,
                color = baseColor
            };
            mat.SetFloat("_Glossiness", 0.05f);
            mat.SetFloat("_Metallic", 0f);
            return mat;
        }

        public Material MakeEmissive(string name, Color color, float intensity)
        {
            var mat = Make(name, color, 8, 0.35f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * intensity);
            return mat;
        }

        private static Color Quantize(Color input)
        {
            return new Color(
                Mathf.Floor(input.r * 7f) / 7f,
                Mathf.Floor(input.g * 7f) / 7f,
                Mathf.Floor(input.b * 7f) / 7f,
                input.a);
        }
    }
}
