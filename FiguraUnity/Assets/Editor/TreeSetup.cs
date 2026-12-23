using System.IO;
using UnityEditor;
using UnityEngine;

namespace Figura.EditorTools
{
    public static class TreeSetup
    {
        const string Tex = "Assets/Trees/Textures";

        public static void Prepare()
        {
            Directory.CreateDirectory("Assets/Resources");
            ImportNormal(Tex + "/bark_nor.jpg");
            ImportNormal(Tex + "/twig_nor.jpg");
            ImportNormal(Tex + "/trunk_a_nor_dx.jpg");
            ImportNormal(Tex + "/trunk_b_nor_dx.jpg");
            ImportNormal(Tex + "/trunk_c_nor_dx.jpg");
            PackTwig();

            var bark = MakeLit("FirBark", Tex + "/bark_diff.jpg", Tex + "/bark_nor.jpg", false);
            var twig = MakeLit("FirTwig", Tex + "/twig_cutout.png", Tex + "/twig_nor.jpg", true);
            var trunkA = MakeLit("FirTrunkA", Tex + "/trunk_a_diff.jpg", Tex + "/trunk_a_nor_dx.jpg", false);
            var trunkB = MakeLit("FirTrunkB", Tex + "/trunk_b_diff.jpg", Tex + "/trunk_b_nor_dx.jpg", false);
            var trunkC = MakeLit("FirTrunkC", Tex + "/trunk_c_diff.jpg", Tex + "/trunk_c_nor_dx.jpg", false);

            SavePrefab("a", bark, twig, trunkA);
            SavePrefab("b", bark, twig, trunkB);
            SavePrefab("c", bark, twig, trunkC);
            AssetDatabase.SaveAssets();
            Debug.Log("FIGURA_TREES_OK");
        }

        static void ImportNormal(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return;
            importer.textureType = TextureImporterType.NormalMap;
            importer.SaveAndReimport();
        }

        static void PackTwig()
        {
            string diffPath = Tex + "/twig_diff.jpg";
            string alphaPath = Tex + "/twig_alpha.jpg";
            SetReadable(diffPath, true);
            SetReadable(alphaPath, true);
            var diff = AssetDatabase.LoadAssetAtPath<Texture2D>(diffPath);
            var alpha = AssetDatabase.LoadAssetAtPath<Texture2D>(alphaPath);
            var packed = new Texture2D(diff.width, diff.height, TextureFormat.RGBA32, false);
            var src = diff.GetPixels();
            var mask = alpha.GetPixels();
            for (int i = 0; i < src.Length; i++)
            {
                int m = Mathf.Min(i, mask.Length - 1);
                src[i].a = mask[m].grayscale;
            }
            packed.SetPixels(src);
            packed.Apply();
            File.WriteAllBytes(Tex + "/twig_cutout.png", packed.EncodeToPNG());
            AssetDatabase.ImportAsset(Tex + "/twig_cutout.png");
            var importer = AssetImporter.GetAtPath(Tex + "/twig_cutout.png") as TextureImporter;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            SetReadable(diffPath, false);
            SetReadable(alphaPath, false);
        }

        static void SetReadable(string path, bool readable)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return;
            importer.isReadable = readable;
            importer.SaveAndReimport();
        }

        static Material MakeLit(string name, string albedo, string normal, bool cutout)
        {
            var shader = AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/FiguraLit.mat").shader;
            var mat = new Material(shader);
            mat.name = name;
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(albedo));
            mat.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(normal));
            mat.EnableKeyword("_NORMALMAP");
            mat.SetFloat("_Smoothness", cutout ? 0.12f : 0.18f);
            mat.SetFloat("_Metallic", 0f);
            if (cutout)
            {
                mat.SetFloat("_AlphaClip", 1f);
                mat.SetFloat("_Cutoff", 0.38f);
                mat.EnableKeyword("_ALPHATEST_ON");
                mat.SetFloat("_Cull", 0f);
                mat.renderQueue = 2450;
                mat.SetOverrideTag("RenderType", "TransparentCutout");
            }
            string path = "Assets/Resources/" + name + ".mat";
            AssetDatabase.CreateAsset(mat, path);
            return AssetDatabase.LoadAssetAtPath<Material>(path);
        }

        static void SavePrefab(string letter, Material bark, Material twig, Material trunk)
        {
            var root = new GameObject("Fir" + letter.ToUpperInvariant());
            var lods = new LOD[3];
            float[] cuts = { 0.32f, 0.12f, 0.03f };
            Bounds bounds = new Bounds(Vector3.zero, Vector3.one);
            for (int lod = 0; lod < 3; lod++)
            {
                string path = "Assets/Trees/fir_" + letter + "_lod" + lod + ".fbx";
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var instance = Object.Instantiate(model, root.transform);
                instance.name = "lod" + lod;
                instance.transform.localPosition = new Vector3(0f, 0.5f, 0f);
                var renderers = instance.GetComponentsInChildren<Renderer>();
                foreach (var renderer in renderers)
                {
                    var mats = renderer.sharedMaterials;
                    for (int i = 0; i < mats.Length; i++)
                    {
                        string n = mats[i] != null ? mats[i].name.ToLowerInvariant() : "";
                        if (n.Contains("twig")) mats[i] = twig;
                        else if (n.Contains("trunk")) mats[i] = trunk;
                        else mats[i] = bark;
                    }
                    renderer.sharedMaterials = mats;
                    if (lod == 0) bounds.Encapsulate(renderer.bounds);
                }
                lods[lod] = new LOD(cuts[lod], renderers);
            }
            var group = root.AddComponent<LODGroup>();
            group.SetLODs(lods);
            group.RecalculateBounds();
            var col = root.AddComponent<CapsuleCollider>();
            col.radius = 0.45f;
            col.height = Mathf.Max(4f, bounds.size.y * 0.55f);
            col.center = new Vector3(0f, col.height * 0.5f, 0f);
            Debug.Log("FIGURA_FIR " + letter + " height " + bounds.size.y.ToString("0.00") + " minY " + bounds.min.y.ToString("0.00"));
            PrefabUtility.SaveAsPrefabAsset(root, "Assets/Resources/Fir" + letter.ToUpperInvariant() + ".prefab");
            Object.DestroyImmediate(root);
        }
    }
}
