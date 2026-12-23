using UnityEngine;

namespace Figura
{
    public static class HorrorLook
    {
        public static Material Plaster;
        public static Material Wood;
        public static Material Floor;
        public static Material Concrete;
        public static Material Tile;
        public static Material Dirt;
        public static Material Thicket;
        public static Material Bark;
        public static Material Dark;
        public static Material Coat;
        public static Material Skin;
        public static Material Pants;
        public static Material Paper;
        public static Material Metal;
        public static Material Key;
        public static Material Shard;
        public static Material Glass;
        public static Material Carpet;
        public static Material Boards;
        public static Material Fabric;
        public static Material Unlit;
        public static Material Emissive;

        static Shader lit;
        static Shader unlit;
        static Material glowSource;
        const float TileMeters = 1.45f;

        public static bool Init()
        {
            var litMat = Resources.Load<Material>("FiguraLitNormal");
            if (litMat == null) litMat = Resources.Load<Material>("FiguraLit");
            var unlitMat = Resources.Load<Material>("FiguraUnlit");
            glowSource = Resources.Load<Material>("FiguraGlow");
            lit = litMat != null ? litMat.shader : Shader.Find("Universal Render Pipeline/Lit");
            unlit = unlitMat != null ? unlitMat.shader : Shader.Find("Universal Render Pipeline/Unlit");
            if (lit == null || unlit == null || glowSource == null)
            {
                Debug.LogError("FIGURA shaders missing");
                return false;
            }
            Plaster = Make(lit, new Color(0.34f, 0.18f, 0.14f), new Color(0.16f, 0.07f, 0.05f), 0.16f, 3, "blotch");
            Floor = Photo("old_wooden_floor_01", new Color(0.42f, 0.36f, 0.30f), 0.22f, 0f, "wood",
                Make(lit, new Color(0.18f, 0.09f, 0.05f), new Color(0.06f, 0.03f, 0.015f), 0.26f, 7, "grain"));
            Wood = Photo("wood_table_worn", new Color(0.40f, 0.33f, 0.26f), 0.24f, 0f, "wood",
                Make(lit, new Color(0.18f, 0.09f, 0.05f), new Color(0.06f, 0.03f, 0.015f), 0.26f, 7, "grain"));
            Boards = Photo("dark_wooden_planks", new Color(0.36f, 0.30f, 0.25f), 0.18f, 0f, "plank",
                Make(lit, new Color(0.16f, 0.08f, 0.04f), new Color(0.05f, 0.025f, 0.012f), 0.22f, 67, "boards"));
            Concrete = Photo("concrete_floor_worn_001", new Color(0.36f, 0.35f, 0.33f), 0.12f, 0f, "concrete",
                Make(lit, new Color(0.28f, 0.26f, 0.24f), new Color(0.1f, 0.09f, 0.08f), 0.14f, 11, "grit"));
            Tile = Photo("interior_tiles", new Color(0.38f, 0.42f, 0.40f), 0.46f, 0.02f, "tile",
                Make(lit, new Color(0.22f, 0.3f, 0.28f), new Color(0.08f, 0.12f, 0.11f), 0.48f, 13, "tile"));
            Dirt = Photo("dirt_floor", new Color(0.28f, 0.25f, 0.18f), 0.06f, 0f, "dirt",
                Make(lit, new Color(0.12f, 0.13f, 0.07f), new Color(0.04f, 0.05f, 0.02f), 0.08f, 17, "blotch"));
            Bark = Photo("bark_brown_01", new Color(0.24f, 0.20f, 0.16f), 0.08f, 0f, "bark",
                Make(lit, new Color(0.08f, 0.06f, 0.04f), new Color(0.03f, 0.02f, 0.015f), 0.08f, 19, "grain"));
            Thicket = Photo("bark_brown_01", new Color(0.16f, 0.18f, 0.12f), 0.06f, 0f, "thicket",
                Make(lit, new Color(0.06f, 0.09f, 0.05f), new Color(0.02f, 0.03f, 0.015f), 0.06f, 19, "blotch"));
            Dark = Photo("dark_wooden_planks", new Color(0.16f, 0.14f, 0.12f), 0.16f, 0f, "wood",
                Make(lit, new Color(0.05f, 0.04f, 0.04f), new Color(0.015f, 0.012f, 0.012f), 0.22f, 23, "grain"));
            Fabric = Photo("denim_fabric", new Color(0.26f, 0.22f, 0.20f), 0.08f, 0f, "fabric",
                Make(lit, new Color(0.1f, 0.07f, 0.06f), new Color(0.03f, 0.02f, 0.018f), 0.08f, 71, "blotch"));
            Coat = Photo("denim_fabric", new Color(0.12f, 0.12f, 0.13f), 0.1f, 0f, "fabric",
                Make(lit, new Color(0.09f, 0.09f, 0.1f), new Color(0.03f, 0.03f, 0.035f), 0.12f, 29, "grain"));
            Pants = Photo("denim_fabric", new Color(0.09f, 0.09f, 0.1f), 0.08f, 0f, "fabric",
                Make(lit, new Color(0.06f, 0.06f, 0.07f), new Color(0.02f, 0.02f, 0.025f), 0.1f, 31, "grain"));
            Skin = Make(lit, new Color(0.48f, 0.38f, 0.33f), new Color(0.24f, 0.17f, 0.15f), 0.24f, 37, "blotch");
            Paper = Make(lit, new Color(0.68f, 0.58f, 0.42f), new Color(0.4f, 0.32f, 0.22f), 0.08f, 41, "grain");
            Metal = Photo("rusty_metal_02", new Color(0.48f, 0.42f, 0.36f), 0.34f, 0.55f, "metal",
                Make(lit, new Color(0.42f, 0.4f, 0.36f), new Color(0.16f, 0.15f, 0.13f), 0.62f, 43, "grit"));
            Metal.SetFloat("_Metallic", 0.55f);
            Glass = Make(lit, new Color(0.05f, 0.07f, 0.08f), new Color(0.015f, 0.02f, 0.025f), 0.82f, 53, "glass");
            Glass.SetFloat("_Metallic", 0.04f);
            Carpet = Photo("dirty_carpet", new Color(0.42f, 0.26f, 0.24f), 0.05f, 0f, "carpet",
                Make(lit, new Color(0.16f, 0.04f, 0.035f), new Color(0.04f, 0.015f, 0.012f), 0.06f, 61, "rug"));
            Key = Glow(new Color(0.78f, 0.58f, 0.24f), new Color(0.4f, 0.24f, 0.06f));
            Shard = Glow(new Color(0.78f, 0.88f, 0.92f), new Color(0.2f, 0.36f, 0.42f));
            Unlit = new Material(unlit);
            Unlit.SetColor("_BaseColor", new Color(0.75f, 0.72f, 0.62f));
            Emissive = Glow(new Color(0.02f, 0.08f, 0.04f), new Color(0.1f, 0.45f, 0.2f));
            return true;
        }

        public static Material For(string name)
        {
            switch (name)
            {
                case "wood": return Floor;
                case "plank": return Boards;
                case "concrete": return Concrete;
                case "tile": return Tile;
                case "dirt": return Dirt;
                case "thicket": return Thicket;
                default: return Plaster;
            }
        }

        public static PhysicsMaterial Phys(Material mat)
        {
            var kind = mat != null ? mat.name : "wood";
            var phys = new PhysicsMaterial(kind);
            phys.bounciness = 0f;
            phys.bounceCombine = PhysicsMaterialCombine.Minimum;
            if (kind == "carpet" || kind == "fabric")
            {
                phys.dynamicFriction = 0.85f;
                phys.staticFriction = 0.9f;
            }
            else if (kind == "concrete" || kind == "tile")
            {
                phys.dynamicFriction = 0.45f;
                phys.staticFriction = 0.5f;
            }
            else if (kind == "dirt" || kind == "thicket" || kind == "bark")
            {
                phys.dynamicFriction = 0.7f;
                phys.staticFriction = 0.75f;
            }
            else if (kind == "metal")
            {
                phys.dynamicFriction = 0.35f;
                phys.staticFriction = 0.4f;
            }
            else
            {
                phys.dynamicFriction = 0.55f;
                phys.staticFriction = 0.6f;
            }
            return phys;
        }

        static Material Photo(string id, Color tint, float smooth, float metal, string kind, Material fallback)
        {
            var albedo = Resources.Load<Texture2D>("Tex/" + id + "_diff");
            var normal = Resources.Load<Texture2D>("Tex/" + id + "_nor");
            var ao = Resources.Load<Texture2D>("Tex/" + id + "_ao");
            var rough = Resources.Load<Texture2D>("Tex/" + id + "_rough");
            if (albedo == null)
            {
                Debug.LogWarning("FIGURA_TEX missing " + id);
                fallback.name = kind;
                return fallback;
            }
            var mat = new Material(lit);
            mat.name = kind;
            mat.SetTexture("_BaseMap", albedo);
            mat.SetColor("_BaseColor", tint);
            mat.SetFloat("_Metallic", metal);
            mat.SetFloat("_Smoothness", smooth);
            if (normal != null)
            {
                mat.SetTexture("_BumpMap", normal);
                mat.SetFloat("_BumpScale", 0.9f);
                mat.EnableKeyword("_NORMALMAP");
            }
            if (ao != null)
            {
                mat.SetTexture("_OcclusionMap", ao);
                mat.SetFloat("_OcclusionStrength", 0.9f);
                mat.EnableKeyword("_OCCLUSIONMAP");
            }
            var gloss = PackGloss(rough, metal);
            if (gloss != null)
            {
                mat.SetTexture("_MetallicGlossMap", gloss);
                mat.SetFloat("_Smoothness", 1f);
                mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            Debug.Log("FIGURA_TEX " + id);
            return mat;
        }

        static Texture2D PackGloss(Texture2D rough, float metal)
        {
            if (rough == null || !rough.isReadable) return null;
            var packed = new Texture2D(rough.width, rough.height, TextureFormat.RGBA32, true, true);
            packed.wrapMode = TextureWrapMode.Repeat;
            packed.filterMode = FilterMode.Bilinear;
            var src = rough.GetPixels();
            var dst = new Color[src.Length];
            for (int i = 0; i < src.Length; i++)
            {
                float smooth = 1f - src[i].r;
                dst[i] = new Color(metal, metal, metal, smooth);
            }
            packed.SetPixels(dst);
            packed.Apply(true, false);
            return packed;
        }

        static Material Make(Shader shader, Color a, Color b, float smooth, int seed, string style)
        {
            var mat = new Material(shader);
            var tex = Noise(a, b, seed, style);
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

        static Texture2D Noise(Color a, Color b, int seed, string style)
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGB24, true);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            var rnd = new System.Random(seed);
            var pixels = new Color[n * n];
            for (var y = 0; y < n; y++)
            {
                for (var x = 0; x < n; x++)
                {
                    float f = (float)rnd.NextDouble();
                    float mix;
                    if (style == "grain")
                    {
                        float band = Mathf.PerlinNoise(x * 0.02f, y * 0.004f + seed);
                        float line = Mathf.Abs(Mathf.Sin((y + seed) * 0.45f)) * 0.18f;
                        mix = band * 0.75f + line + (f - 0.5f) * 0.08f;
                    }
                    else if (style == "tile")
                    {
                        bool grout = x % 64 < 3 || y % 64 < 3;
                        mix = grout ? 0.05f : 0.35f + f * 0.25f;
                    }
                    else if (style == "grit")
                    {
                        float speck = f > 0.92f ? 0.85f : f * 0.35f;
                        mix = speck + Mathf.PerlinNoise(x * 0.05f, y * 0.05f) * 0.25f;
                    }
                    else if (style == "glass")
                    {
                        mix = 0.25f + Mathf.Sin(x * 0.08f + y * 0.02f) * 0.08f;
                    }
                    else if (style == "boards")
                    {
                        bool seam = x % 18 < 2;
                        float grain = Mathf.PerlinNoise(y * 0.05f + seed, x * 0.008f);
                        mix = seam ? 0.06f : 0.42f + grain * 0.4f;
                    }
                    else if (style == "rug")
                    {
                        bool edge = x < 16 || y < 16 || x > n - 16 || y > n - 16;
                        bool motif = (x / 28 + y / 28) % 2 == 0;
                        mix = edge ? 0.12f : (motif ? 0.62f : 0.34f);
                    }
                    else
                    {
                        float blot = Mathf.PerlinNoise(x * 0.03f + seed, y * 0.03f);
                        mix = blot * 0.8f + (f - 0.5f) * 0.12f;
                    }
                    pixels[y * n + x] = Color.Lerp(a, b, Mathf.Clamp01(mix));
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
            var st = new Vector4(Mathf.Max(0.25f, x / TileMeters), Mathf.Max(0.25f, y / TileMeters), 0f, 0f);
            block.SetVector("_BaseMap_ST", st);
            block.SetVector("_BumpMap_ST", st);
            block.SetVector("_OcclusionMap_ST", st);
            block.SetVector("_MetallicGlossMap_ST", st);
            renderer.SetPropertyBlock(block);
        }
    }
}
