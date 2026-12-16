using UnityEngine;

namespace Figura
{
    public static class HorrorLook
    {
        public static Material Plaster;
        public static Material Wood;
        public static Material Concrete;
        public static Material Tile;
        public static Material Dirt;
        public static Material Thicket;
        public static Material Dark;
        public static Material Coat;
        public static Material Skin;
        public static Material Pants;
        public static Material Paper;
        public static Material Metal;
        public static Material Key;
        public static Material Shard;
        public static Material Unlit;
        public static Material Emissive;

        static Shader lit;
        static Shader unlit;
        static Material glowSource;

        public static bool Init()
        {
            var litMat = Resources.Load<Material>("FiguraLit");
            var unlitMat = Resources.Load<Material>("FiguraUnlit");
            glowSource = Resources.Load<Material>("FiguraGlow");
            lit = litMat != null ? litMat.shader : Shader.Find("Universal Render Pipeline/Lit");
            unlit = unlitMat != null ? unlitMat.shader : Shader.Find("Universal Render Pipeline/Unlit");
            if (lit == null || unlit == null || glowSource == null)
            {
                Debug.LogError("FIGURA shaders missing");
                return false;
            }
            Plaster = Make(lit, new Color(0.32f, 0.16f, 0.13f), new Color(0.12f, 0.05f, 0.04f), 0.18f, 3);
            Wood = Make(lit, new Color(0.24f, 0.13f, 0.08f), new Color(0.08f, 0.04f, 0.02f), 0.28f, 7);
            Concrete = Make(lit, new Color(0.26f, 0.24f, 0.22f), new Color(0.08f, 0.07f, 0.07f), 0.12f, 11);
            Tile = Make(lit, new Color(0.18f, 0.26f, 0.24f), new Color(0.06f, 0.1f, 0.09f), 0.42f, 13);
            Dirt = Make(lit, new Color(0.1f, 0.11f, 0.06f), new Color(0.03f, 0.04f, 0.02f), 0.08f, 17);
            Thicket = Make(lit, new Color(0.05f, 0.07f, 0.04f), new Color(0.01f, 0.02f, 0.01f), 0.05f, 19);
            Dark = Make(lit, new Color(0.04f, 0.03f, 0.03f), new Color(0.01f, 0.01f, 0.01f), 0.2f, 23);
            Coat = Make(lit, new Color(0.08f, 0.08f, 0.09f), new Color(0.02f, 0.02f, 0.025f), 0.15f, 29);
            Pants = Make(lit, new Color(0.05f, 0.05f, 0.06f), new Color(0.015f, 0.015f, 0.02f), 0.1f, 31);
            Skin = Make(lit, new Color(0.45f, 0.36f, 0.32f), new Color(0.22f, 0.16f, 0.14f), 0.22f, 37);
            Paper = Make(lit, new Color(0.62f, 0.54f, 0.4f), new Color(0.35f, 0.3f, 0.2f), 0.08f, 41);
            Metal = Make(lit, new Color(0.35f, 0.33f, 0.3f), new Color(0.12f, 0.11f, 0.1f), 0.55f, 43);
            Key = Glow(new Color(0.72f, 0.55f, 0.22f), new Color(0.35f, 0.22f, 0.05f));
            Shard = Glow(new Color(0.75f, 0.84f, 0.88f), new Color(0.15f, 0.28f, 0.32f));
            Unlit = new Material(unlit);
            Unlit.SetColor("_BaseColor", new Color(0.75f, 0.72f, 0.62f));
            Emissive = Glow(new Color(0.02f, 0.08f, 0.04f), new Color(0.1f, 0.45f, 0.2f));
            return true;
        }

        public static Material For(string name)
        {
            switch (name)
            {
                case "wood": return Wood;
                case "concrete": return Concrete;
                case "tile": return Tile;
                case "dirt": return Dirt;
                case "thicket": return Thicket;
                default: return Plaster;
            }
        }

        static Material Make(Shader shader, Color a, Color b, float smooth, int seed)
        {
            var mat = new Material(shader);
            var tex = Noise(a, b, seed);
            mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Smoothness", smooth);
            mat.SetFloat("_Metallic", 0f);
            return mat;
        }

        static Material Glow(Color color, Color emission)
        {
            var mat = new Material(glowSource);
            mat.SetColor("_BaseColor", color);
            mat.SetColor("_EmissionColor", emission);
            mat.EnableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            mat.SetFloat("_Smoothness", 0.45f);
            return mat;
        }

        static Texture2D Noise(Color a, Color b, int seed)
        {
            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGB24, true);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            var rnd = new System.Random(seed);
            var pixels = new Color[n * n];
            for (var y = 0; y < n; y++)
            {
                for (var x = 0; x < n; x++)
                {
                    var f = (float)rnd.NextDouble();
                    var streak = Mathf.Abs(Mathf.Sin(x * 0.35f + seed)) * 0.15f;
                    var row = (y % 16 == 0) ? 0.08f : 0f;
                    pixels[y * n + x] = Color.Lerp(a, b, Mathf.Clamp01(f * 0.75f + streak + row));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        public static void Stamp(Renderer renderer, float x, float y)
        {
            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            block.SetVector("_BaseMap_ST", new Vector4(Mathf.Max(0.4f, x), Mathf.Max(0.4f, y), 0f, 0f));
            renderer.SetPropertyBlock(block);
        }
    }
}
