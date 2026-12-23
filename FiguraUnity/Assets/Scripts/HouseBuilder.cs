using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Figura
{
    public class HouseRefs
    {
        public GameObject Hatch;
        public GameObject WoodsGate;
        public Transform Door;
        public Light Hall;
        public Light Foyer;
        public Light Kitchen;
        public Light Basement;
        public Light Bed;
        public Renderer Tv;
        public GameObject Shard;
        public GameObject BathGlass;
    }

    public static class HouseBuilder
    {
        static Transform root;
        public static readonly System.Collections.Generic.List<Rect> Rugs = new System.Collections.Generic.List<Rect>();

        public static HouseRefs Build()
        {
            var house = new GameObject("House");
            root = house.transform;
            Rugs.Clear();
            var refs = new HouseRefs();

            Room("Крыльцо", 2, -2, 4, 4, 0, "wood", "plank", 2.7f, false, "n", null, null, null);
            Room("Прихожая", 0, 2, 8, 8, 0, "wood", "plank", 2.7f, true, "e",
                new[] { MakeGap("s", 3, 5), MakeGap("e", 4, 7) }, null, null);
            Room("Коридор", 8, 0, 4, 16, 0, "wood", "plank", 2.7f, true, "n",
                new[] { MakeGap("w", 4, 7), MakeGap("e", 2, 4.5f), MakeGap("e", 9.2f, 11.6f), MakeGap("n", 8.7f, 11.3f) }, null, null);
            Room("Спальня", 12, 0, 9, 8, 0, "wood", "plank", 2.7f, true, "w",
                new[] { MakeGap("w", 2, 4.5f) }, null, null);
            Room("Ванная", 12, 8, 6, 7, 0, "wood", "plank", 2.7f, true, "ws",
                new[] { MakeGap("w", 9.2f, 11.6f) }, null, null);
            Room("Кухня", 4, 16, 12, 10, 0, "wood", "plank", 2.7f, true, "",
                new[] { MakeGap("s", 8.7f, 11.3f), MakeGap("e", 18.2f, 20.8f), MakeGap("n", 4.2f, 6.9f), MakeGap("n", 11, 14) },
                new[] { new RectR(4.05f, 21, 3.05f, 5.25f) }, null);
            Room("Кладовая", 16, 17.4f, 6, 5.4f, 0, "wood", "plank", 2.7f, true, "w", null, null, null);
            Room("Подвал", -8, 26.02f, 16, 16, -3, "concrete", "concrete", 2.5f, true, "s", null, null, null, 2.45f);
            Room("Чаща", 10, 26, 24, 24, 0, "dirt", "thicket", 4.4f, false, "s", null, null, null);

            Wall(4, 21, 4, 26, -3, "concrete", 2.98f, true);
            Wall(4.2f, 26, 6.9f, 26, 0, "plank", 2.7f, true);
            Wall(6.95f, 21, 6.95f, 26.02f, -3, "concrete", 3.02f, true);
            Wall(-8, 26, 4.15f, 26, -3, "concrete", 2.5f, true);
            Wall(6.95f, 26, 8, 26, -3, "concrete", 2.5f, true);
            Wall(16, 26, 34, 26, 0, "thicket", 4.4f, true);

            const float z0 = 21f, z1 = 26.05f, drop = 3f;
            const int count = 8;
            float depth = (z1 - z0) / count;
            const float stairX0 = 4.02f, stairX1 = 6.94f;
            float width = stairX1 - stairX0;
            for (int i = 0; i < count; i++)
            {
                float yTop = -drop * ((i + 1) / (float)count);
                float height = yTop + 3.08f;
                var step = Box(new Vector3(width, height, depth * 1.06f), -3.08f, (stairX0 + stairX1) * 0.5f, z0 + (i + 0.5f) * depth, HorrorLook.Concrete, true);
                step.name = "step";
            }

            refs.Hatch = new GameObject("Hatch");
            refs.Hatch.transform.SetParent(root, false);
            refs.Hatch.transform.position = new Vector3(5.55f, 0f, 21.02f);
            Plank(refs.Hatch.transform, 0.32f, 3.15f);
            Plank(refs.Hatch.transform, 0.68f, 3.15f);
            var hatchBox = refs.Hatch.AddComponent<BoxCollider>();
            hatchBox.center = new Vector3(0f, 0.5f, 0f);
            hatchBox.size = new Vector3(3.2f, 1.05f, 0.36f);
            Wall(4.14f, 21f, 4.14f, 25.95f, 0f, "wood", 1.12f, true);
            Wall(7.02f, 21f, 7.02f, 25.95f, 0f, "wood", 1.12f, true);
            Box(new Vector3(3.15f, 0.72f, 0.34f), -0.64f, 5.48f, 26.14f, HorrorLook.Concrete, true);

            refs.WoodsGate = new GameObject("WoodsGate");
            refs.WoodsGate.transform.SetParent(root, false);
            refs.WoodsGate.transform.position = new Vector3(12.5f, 0f, 25.96f);
            Plank(refs.WoodsGate.transform, 0.38f, 2.85f);
            Plank(refs.WoodsGate.transform, 0.86f, 2.85f);
            Plank(refs.WoodsGate.transform, 1.34f, 2.85f);
            var gateBox = refs.WoodsGate.AddComponent<BoxCollider>();
            gateBox.center = new Vector3(0f, 0.85f, 0f);
            gateBox.size = new Vector3(2.9f, 1.7f, 0.22f);

            Shelf(20.5f, 21.5f);
            Bench(6.3f, 7.6f);
            Console(11.15f, 1.2f);
            Bed(16.7f, 5.4f);
            Tub(15.4f, 13.5f);
            Sink(13.3f, 14.35f);
            Toilet(16.6f, 8.55f);
            Fridge(14.7f, 17.7f);
            Table(9.3f, 21.2f);
            Counter(4.55f, 18.2f);
            TableAt(-1.4f, 36f, -3f);
            Crate(-6.2f, 31f, -3f);
            Crate(5.4f, 39f, -3f);
            Wardrobe(19.35f, 1.15f);
            Post(2.35f, -1.55f);
            Post(5.65f, -1.55f);
            Bench(4.7f, -0.35f);
            Box(new Vector3(0.8f, 0.42f, 0.8f), 0, 23.2f, 43.85f, HorrorLook.Wood, true);
            Box(new Vector3(0.12f, 1.35f, 0.12f), 0, 22.3f, 44.28f, HorrorLook.Wood, true);
            Box(new Vector3(0.34f, 0.2f, 0.26f), 0, 21.5f, 42.5f, HorrorLook.Dark, true);
            Box(new Vector3(0.28f, 0.16f, 0.3f), 0, 24.7f, 42.9f, HorrorLook.Dark, true);
            Box(new Vector3(0.3f, 0.18f, 0.24f), 0, 24.5f, 45.1f, HorrorLook.Dark, true);

            refs.Tv = Quad(new Vector3(14.6f, 1.2f, 0.18f), Vector3.forward, new Vector2(0.55f, 0.4f), HorrorLook.Emissive);
            Window(new Vector3(0.12f, 1.55f, 6.4f), Vector3.right, 0.72f, 0.95f);
            Window(new Vector3(20.86f, 1.55f, 3.4f), Vector3.left, 0.9f, 1.1f);
            Window(new Vector3(15.86f, 1.55f, 23.2f), Vector3.left, 0.8f, 0.95f);
            refs.BathGlass = Window(new Vector3(17.86f, 1.5f, 12.2f), Vector3.left, 0.7f, 0.95f);
            var glassBox = refs.BathGlass.AddComponent<BoxCollider>();
            glassBox.size = new Vector3(0.7f, 0.95f, 0.12f);
            var glassPickup = refs.BathGlass.AddComponent<Pickup>();
            glassPickup.kind = "glass";
            Window(new Vector3(16.4f, 1.5f, 0.12f), Vector3.forward, 0.85f, 1.05f);
            Window(new Vector3(21.86f, 1.5f, 20f), Vector3.left, 0.7f, 0.9f);
            Window(new Vector3(8.8f, 1.55f, 25.88f), Vector3.back, 0.85f, 0.95f);
            Mirror(new Vector3(0.14f, 1.4f, 8.6f), Vector3.right, 0.46f, 0.7f);
            Mirror(new Vector3(20.84f, 1.45f, 4.7f), Vector3.left, 0.42f, 0.7f);
            Window(new Vector3(8.8f, 1.55f, 26.28f), Vector3.forward, 0.85f, 0.95f);
            Mirror(new Vector3(13.3f, 1.5f, 14.9f), Vector3.back, 0.42f, 0.55f);
            Exterior();
            Carpet(4f, 6.2f, 3.4f, 4.2f);
            Carpet(10f, 8f, 1.6f, 6.4f);
            Carpet(16.6f, 4.2f, 3.4f, 2.5f);
            Carpet(10.4f, 19f, 2.2f, 1.6f);

            Note(new Vector3(0.16f, 1.25f, 5.2f), Vector3.right, "Не смотри в углы. Если она выйдет — не успеешь моргнуть.");
            Note(new Vector3(15.82f, 1.25f, 17.55f), Vector3.left, "Рычаг от подвала лежит в кладовой. Без него вниз не спуститься.");
            Note(new Vector3(16.4f, 1.25f, 7.82f), Vector3.back, "В шкафу темно. Так и должно быть.");
            Note(new Vector3(14.4f, 1.25f, 14.82f), Vector3.back, "Молоток в подвале. Разбей им стекло в ванной — осколок останется на полу.");
            Note(new Vector3(20.82f, 1.25f, 4.2f), Vector3.left, "Она умерла у этого зеркала. Дом оставил её, а зеркало — нет.");
            Note(new Vector3(8.18f, 1.25f, 11.2f), Vector3.right, "Долгий взгляд зовёт её ближе. Отведёшь глаза — и в углу снова пусто.");
            Note(new Vector3(4.18f, 1.25f, 19.2f), Vector3.right, "Соседи слышали её шаги ещё год после того, как дом заперли.");
            Note(new Vector3(6.7f, -1.75f, 26.2f), Vector3.forward, "Хозяин заколотил подвал в ночь, когда она перестала отзываться на имя.");
            Note(new Vector3(-7.82f, -1.75f, 34f), Vector3.right, "На столе ключ от цепи. Парадный ключ выброшен в чащу.");
            Note(new Vector3(14.7f, 1.25f, 25.78f), Vector3.back, "Чаща за этой дверью. Цепь снять нечем — ключ в подвале.");
            Note(new Vector3(22.3f, 1.25f, 44.12f), Vector3.back, "Парадный ключ на пне. Дальше дороги нет.");

            Prop("lever", new Vector3(20.5f, 0.8f, 21.5f));
            refs.Shard = Prop("shard", new Vector3(16.85f, 0.04f, 12.15f));
            refs.Shard.SetActive(false);
            Prop("battery", new Vector3(6.2f, 0.02f, 17.6f));
            Prop("battery", new Vector3(3.2f, -2.98f, 38.2f));
            Prop("battery", new Vector3(15.2f, 0.02f, 36.4f));
            Prop("hammer", new Vector3(-6.05f, -2.4f, 31.15f));
            Prop("chain", new Vector3(-1.05f, -2.26f, 36.15f));
            Prop("key", new Vector3(23.2f, 0.42f, 43.32f));

            var doorPivot = new GameObject("DoorPivot");
            doorPivot.transform.SetParent(root, false);
            doorPivot.transform.position = new Vector3(3.02f, 0f, 2f);
            var door = Box(new Vector3(1.9f, 2.35f, 0.1f), 0f, 0f, 0f, HorrorLook.Wood, true);
            door.transform.SetParent(doorPivot.transform, false);
            door.transform.localPosition = new Vector3(0.95f, 1.18f, 0f);
            refs.Door = doorPivot.transform;

            refs.Foyer = Point(new Vector3(4f, 2.35f, 6f), new Color(1f, 0.72f, 0.5f), 360f, 4.4f);
            refs.Hall = Point(new Vector3(10f, 2.4f, 8f), new Color(1f, 0.74f, 0.54f), 380f, 7f);
            refs.Bed = Point(new Vector3(16.2f, 2.25f, 4.2f), new Color(1f, 0.55f, 0.4f), 220f, 5.2f);
            Point(new Vector3(15.2f, 2.25f, 12f), new Color(0.45f, 0.58f, 0.48f), 240f, 5.2f);
            refs.Kitchen = Point(new Vector3(10f, 2.3f, 20.5f), new Color(1f, 0.76f, 0.54f), 420f, 7f);
            Point(new Vector3(5.55f, 2.56f, 23.4f), new Color(1f, 0.68f, 0.46f), 480f, 6.5f);
            refs.Basement = Point(new Vector3(0.2f, -1.1f, 34f), new Color(0.55f, 0.08f, 0.07f), 280f, 8f);
            Point(new Vector3(12.6f, 2.2f, 31f), new Color(0.35f, 0.4f, 0.3f), 140f, 6f);
            Point(new Vector3(23.2f, 2f, 43.4f), new Color(0.42f, 0.46f, 0.32f), 180f, 5.2f);

            var moonLight = new GameObject("MoonLight");
            moonLight.transform.SetParent(root, false);
            moonLight.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
            var moon = moonLight.AddComponent<Light>();
            moon.type = LightType.Directional;
            moon.lightUnit = LightUnit.Lux;
            moon.color = new Color(0.55f, 0.6f, 0.75f);
            moon.intensity = 0.08f;
            moon.shadows = LightShadows.Soft;

            var moonDisc = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            moonDisc.name = "Moon";
            moonDisc.transform.SetParent(root, false);
            moonDisc.transform.position = new Vector3(22f, 14f, 54f);
            moonDisc.transform.localScale = Vector3.one * 3.2f;
            Object.Destroy(moonDisc.GetComponent<Collider>());
            moonDisc.GetComponent<Renderer>().sharedMaterial = HorrorLook.Unlit;

            var rng = new System.Random(11);
            var cone = ConeMesh();
            for (int i = 0; i < 34; i++)
            {
                float x = 11.4f + (float)rng.NextDouble() * 21f;
                float z = 29f + (float)rng.NextDouble() * 19f;
                if (x > 11.05f && x < 13.95f && z < 36.5f) continue;
                if (PathDistance(x, z) < 1.6f) continue;
                if (Vector2.Distance(new Vector2(x, z), new Vector2(23.2f, 43.6f)) < 2.8f) continue;
                Tree(x, z, cone);
            }

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.026f;
            RenderSettings.fogColor = new Color(0.012f, 0.009f, 0.008f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.012f, 0.01f, 0.009f);
            RenderSettings.skybox = null;
            return refs;
        }

        static void Room(string name, float x, float z, float w, float d, float y, string floor, string wall, float wallH, bool ceil, string skip, Gap[] gaps, RectR[] holes, RectR[] ceilHoles, float ceilH = -1f)
        {
            float x0 = x, x1 = x + w, z0 = z, z1 = z + d;
            if (!skip.Contains("s"))
                foreach (var seg in Cut(x0, x1, Side(gaps, "s")))
                    Wall(seg.x, z0, seg.y, z0, y, wall, wallH, true);
            if (!skip.Contains("n"))
                foreach (var seg in Cut(x0, x1, Side(gaps, "n")))
                    Wall(seg.x, z1, seg.y, z1, y, wall, wallH, true);
            if (!skip.Contains("w"))
                foreach (var seg in Cut(z0, z1, Side(gaps, "w")))
                    Wall(x0, seg.x, x0, seg.y, y, wall, wallH, true);
            if (!skip.Contains("e"))
                foreach (var seg in Cut(z0, z1, Side(gaps, "e")))
                    Wall(x1, seg.x, x1, seg.y, y, wall, wallH, true);

            var pieces = new List<RectR> { new RectR(x, z, w, d) };
            if (holes != null)
                foreach (var hole in holes)
                    pieces = SubtractAll(pieces, hole);
            foreach (var piece in pieces)
                Slab(piece, y - 0.04f, floor, true);

            if (!ceil) return;
            float top = y + (ceilH > 0f ? ceilH : wallH);
            var caps = new List<RectR> { new RectR(x, z, w, d) };
            if (ceilHoles != null)
                foreach (var hole in ceilHoles)
                    caps = SubtractAll(caps, hole);
            foreach (var piece in caps)
                Slab(piece, top + 0.04f, wall, false);
        }

        static void Slab(RectR piece, float y, string mat, bool floor)
        {
            if (piece.w < 0.05f || piece.d < 0.05f) return;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = floor ? "floor" : "ceil";
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(piece.x + piece.w / 2f, y, piece.z + piece.d / 2f);
            go.transform.localScale = new Vector3(piece.w, 0.08f, piece.d);
            var rend = go.GetComponent<Renderer>();
            rend.sharedMaterial = HorrorLook.For(mat);
            HorrorLook.Stamp(rend, piece.w, piece.d);
            if (!floor) Object.DestroyImmediate(go.GetComponent<Collider>());
            else go.GetComponent<Collider>().sharedMaterial = HorrorLook.Phys(rend.sharedMaterial);
        }

        static void Wall(float x1, float z1, float x2, float z2, float y, string mat, float h, bool solid)
        {
            var dir = new Vector3(x2 - x1, 0f, z2 - z1);
            float len = dir.magnitude;
            if (len < 0.04f) return;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "wall";
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3((x1 + x2) / 2f, y + h / 2f, (z1 + z2) / 2f);
            go.transform.rotation = Quaternion.LookRotation(dir.normalized);
            go.transform.localScale = new Vector3(0.16f, h, len);
            var rend = go.GetComponent<Renderer>();
            rend.sharedMaterial = HorrorLook.For(mat);
            HorrorLook.Stamp(rend, len, h);
            if (!solid) Object.DestroyImmediate(go.GetComponent<Collider>());
            else go.GetComponent<Collider>().sharedMaterial = HorrorLook.Phys(rend.sharedMaterial);
        }

        static GameObject Box(Vector3 size, float bottom, float x, float z, Material mat, bool solid)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, bottom + size.y / 2f, z);
            go.transform.localScale = size;
            var rend = go.GetComponent<Renderer>();
            rend.sharedMaterial = mat;
            HorrorLook.Stamp(rend, Mathf.Max(size.x, size.z), Mathf.Max(size.y, 0.2f));
            if (!solid) Object.DestroyImmediate(go.GetComponent<Collider>());
            else go.GetComponent<Collider>().sharedMaterial = HorrorLook.Phys(mat);
            return go;
        }

        static void Plank(Transform parent, float y, float width = 2.28f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, y, 0f);
            go.transform.localScale = new Vector3(width, 0.1f, 0.08f);
            var rend = go.GetComponent<Renderer>();
            rend.sharedMaterial = HorrorLook.Wood;
            HorrorLook.Stamp(rend, width, 0.2f);
            Object.DestroyImmediate(go.GetComponent<Collider>());
        }

        static Renderer Quad(Vector3 pos, Vector3 face, Vector2 size, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.LookRotation(face);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            go.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            return go.GetComponent<Renderer>();
        }

        static void Note(Vector3 pos, Vector3 face, string text)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = "note";
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.LookRotation(face);
            go.transform.localScale = new Vector3(0.46f, 0.58f, 1f);
            go.GetComponent<Renderer>().sharedMaterial = HorrorLook.Paper;
            var pickup = go.AddComponent<Pickup>();
            pickup.kind = "note";
            pickup.text = text;
        }

        static Light Point(Vector3 pos, Color color, float lumens, float range)
        {
            var go = new GameObject("lamp");
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.lightUnit = LightUnit.Lumen;
            light.color = color;
            light.intensity = lumens;
            light.range = range;
            light.shadows = LightShadows.None;
            var shade = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            shade.transform.SetParent(go.transform, false);
            shade.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            shade.transform.localScale = new Vector3(0.34f, 0.04f, 0.34f);
            shade.GetComponent<Renderer>().sharedMaterial = HorrorLook.Dark;
            Object.DestroyImmediate(shade.GetComponent<Collider>());
            return light;
        }

        static void Carpet(float x, float z, float w, float d)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "carpet";
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, 0.035f, z);
            go.transform.localScale = new Vector3(w, 0.02f, d);
            var rend = go.GetComponent<Renderer>();
            rend.sharedMaterial = HorrorLook.Carpet;
            HorrorLook.Stamp(rend, w, d);
            Rugs.Add(new Rect(x - w * 0.5f, z - d * 0.5f, w, d));
            Object.DestroyImmediate(go.GetComponent<Collider>());
        }

        static GameObject Window(Vector3 pos, Vector3 face, float w, float h)
        {
            var frame = new GameObject("window");
            frame.transform.SetParent(root, false);
            frame.transform.position = pos;
            frame.transform.rotation = Quaternion.LookRotation(face);
            float t = 0.05f;
            Part(frame.transform, PrimitiveType.Cube, new Vector3(0f, h * 0.5f - t * 0.5f, 0f), new Vector3(w, t, 0.045f), Vector3.zero, HorrorLook.Dark);
            Part(frame.transform, PrimitiveType.Cube, new Vector3(0f, -h * 0.5f + t * 0.5f, 0f), new Vector3(w, t, 0.045f), Vector3.zero, HorrorLook.Dark);
            Part(frame.transform, PrimitiveType.Cube, new Vector3(-w * 0.5f + t * 0.5f, 0f, 0f), new Vector3(t, h, 0.045f), Vector3.zero, HorrorLook.Dark);
            Part(frame.transform, PrimitiveType.Cube, new Vector3(w * 0.5f - t * 0.5f, 0f, 0f), new Vector3(t, h, 0.045f), Vector3.zero, HorrorLook.Dark);
            Part(frame.transform, PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(0.03f, h, 0.03f), Vector3.zero, HorrorLook.Dark);
            var pane = Part(frame.transform, PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(w - t * 2f, h - t * 2f, 0.02f), Vector3.zero, HorrorLook.Glass);
            pane.name = "pane";
            return frame;
        }

        static GameObject Prop(string kind, Vector3 pos)
        {
            var go = new GameObject(kind);
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            var box = go.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, 0.08f, 0f);
            box.size = new Vector3(0.36f, 0.28f, 0.36f);
            var pickup = go.AddComponent<Pickup>();
            pickup.kind = kind;
            if (kind == "lever") Lever(go.transform);
            else if (kind == "key") Key(go.transform, HorrorLook.Key, 1f);
            else if (kind == "chain") Key(go.transform, HorrorLook.Metal, 0.82f);
            else if (kind == "shard") Shard(go.transform);
            else if (kind == "hammer") Hammer(go.transform);
            else Battery(go.transform);
            return go;
        }

        static void Hammer(Transform parent)
        {
            Part(parent, PrimitiveType.Cube, new Vector3(0f, 0.03f, 0f), new Vector3(0.24f, 0.035f, 0.035f), new Vector3(0f, 0f, 8f), HorrorLook.Wood);
            Part(parent, PrimitiveType.Cube, new Vector3(0.1f, 0.055f, 0f), new Vector3(0.055f, 0.08f, 0.05f), Vector3.zero, HorrorLook.Metal);
        }

        static void Lever(Transform parent)
        {
            Part(parent, PrimitiveType.Cube, new Vector3(0f, 0.02f, 0f), new Vector3(0.1f, 0.025f, 0.07f), Vector3.zero, HorrorLook.Dark);
            Part(parent, PrimitiveType.Cube, new Vector3(0f, 0.1f, 0f), new Vector3(0.035f, 0.16f, 0.035f), Vector3.zero, HorrorLook.Metal);
            Part(parent, PrimitiveType.Cube, new Vector3(0.06f, 0.18f, 0f), new Vector3(0.16f, 0.03f, 0.035f), new Vector3(0f, 0f, -16f), HorrorLook.Wood);
            Part(parent, PrimitiveType.Sphere, new Vector3(0.14f, 0.2f, 0f), Vector3.one * 0.05f, Vector3.zero, HorrorLook.Dark);
        }

        static void Key(Transform parent, Material mat, float scale)
        {
            parent.localScale = Vector3.one * scale;
            Part(parent, PrimitiveType.Cube, new Vector3(0.045f, 0.02f, 0f), new Vector3(0.13f, 0.012f, 0.018f), Vector3.zero, mat);
            Part(parent, PrimitiveType.Cylinder, new Vector3(-0.04f, 0.02f, 0f), new Vector3(0.05f, 0.006f, 0.05f), new Vector3(90f, 0f, 0f), mat);
            Part(parent, PrimitiveType.Cube, new Vector3(0.095f, 0.012f, 0.014f), new Vector3(0.022f, 0.01f, 0.014f), Vector3.zero, mat);
            Part(parent, PrimitiveType.Cube, new Vector3(0.075f, 0.012f, -0.012f), new Vector3(0.016f, 0.01f, 0.012f), Vector3.zero, mat);
        }

        static void Shard(Transform parent)
        {
            Part(parent, PrimitiveType.Cube, new Vector3(0f, 0.02f, 0f), new Vector3(0.16f, 0.012f, 0.055f), new Vector3(0f, 28f, 7f), HorrorLook.Glass);
            Part(parent, PrimitiveType.Cube, new Vector3(0.05f, 0.028f, 0.02f), new Vector3(0.09f, 0.01f, 0.032f), new Vector3(8f, -18f, -5f), HorrorLook.Shard);
            Part(parent, PrimitiveType.Cube, new Vector3(-0.04f, 0.018f, -0.015f), new Vector3(0.07f, 0.008f, 0.028f), new Vector3(-6f, 10f, 12f), HorrorLook.Glass);
        }

        static void Battery(Transform parent)
        {
            Part(parent, PrimitiveType.Cylinder, new Vector3(0f, 0.08f, 0f), new Vector3(0.055f, 0.08f, 0.055f), Vector3.zero, HorrorLook.Dark);
            Part(parent, PrimitiveType.Cylinder, new Vector3(0f, 0.155f, 0f), new Vector3(0.04f, 0.012f, 0.04f), Vector3.zero, HorrorLook.Metal);
            Part(parent, PrimitiveType.Cube, new Vector3(0f, 0.172f, 0f), new Vector3(0.012f, 0.02f, 0.012f), Vector3.zero, HorrorLook.Metal);
        }

        static GameObject Part(Transform parent, PrimitiveType type, Vector3 localPos, Vector3 scale, Vector3 euler, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.transform.localScale = scale;
            var rend = go.GetComponent<Renderer>();
            rend.sharedMaterial = mat;
            HorrorLook.Stamp(rend, Mathf.Max(scale.x, scale.z), Mathf.Max(scale.y, 0.15f));
            Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        static void Shelf(float x, float z)
        {
            Box(new Vector3(1.15f, 0.08f, 0.42f), 0.64f, x, z, HorrorLook.Wood, true);
            Box(new Vector3(0.08f, 0.72f, 0.42f), 0f, x - 0.52f, z, HorrorLook.Wood, true);
            Box(new Vector3(0.08f, 0.72f, 0.42f), 0f, x + 0.52f, z, HorrorLook.Wood, true);
            Box(new Vector3(1.15f, 0.05f, 0.4f), 0.28f, x, z, HorrorLook.Dark, false);
        }

        static void Bench(float x, float z)
        {
            Box(new Vector3(1.05f, 0.08f, 0.4f), 0.42f, x, z, HorrorLook.Wood, true);
            Box(new Vector3(0.08f, 0.42f, 0.08f), 0f, x - 0.42f, z - 0.14f, HorrorLook.Dark, false);
            Box(new Vector3(0.08f, 0.42f, 0.08f), 0f, x + 0.42f, z - 0.14f, HorrorLook.Dark, false);
            Box(new Vector3(0.08f, 0.42f, 0.08f), 0f, x - 0.42f, z + 0.14f, HorrorLook.Dark, false);
            Box(new Vector3(0.08f, 0.42f, 0.08f), 0f, x + 0.42f, z + 0.14f, HorrorLook.Dark, false);
        }

        static void Console(float x, float z)
        {
            Box(new Vector3(0.72f, 0.06f, 0.34f), 0.74f, x, z, HorrorLook.Wood, true);
            Box(new Vector3(0.06f, 0.74f, 0.34f), 0f, x - 0.32f, z, HorrorLook.Dark, true);
            Box(new Vector3(0.06f, 0.74f, 0.34f), 0f, x + 0.32f, z, HorrorLook.Dark, true);
        }

        static void Bed(float x, float z)
        {
            Box(new Vector3(1.45f, 0.1f, 2f), 0.28f, x, z, HorrorLook.Wood, true);
            Box(new Vector3(1.3f, 0.16f, 1.8f), 0.38f, x, z, HorrorLook.Fabric, false);
            Box(new Vector3(0.42f, 0.1f, 0.28f), 0.54f, x - 0.28f, z - 0.65f, HorrorLook.Fabric, false);
            Box(new Vector3(1.45f, 0.65f, 0.08f), 0.38f, x, z - 0.96f, HorrorLook.Dark, true);
        }

        static void Tub(float x, float z)
        {
            Box(new Vector3(1.45f, 0.4f, 0.68f), 0f, x, z, HorrorLook.Tile, true);
            Box(new Vector3(1.15f, 0.06f, 0.4f), 0.4f, x, z, HorrorLook.Dark, false);
        }

        static void Sink(float x, float z)
        {
            Box(new Vector3(0.52f, 0.72f, 0.38f), 0f, x, z, HorrorLook.Wood, true);
            Box(new Vector3(0.34f, 0.05f, 0.24f), 0.72f, x, z, HorrorLook.Tile, false);
            Box(new Vector3(0.04f, 0.14f, 0.04f), 0.77f, x, z - 0.08f, HorrorLook.Metal, false);
        }

        static void Toilet(float x, float z)
        {
            Box(new Vector3(0.4f, 0.36f, 0.48f), 0f, x, z, HorrorLook.Tile, true);
            Box(new Vector3(0.36f, 0.08f, 0.36f), 0.36f, x, z, HorrorLook.Tile, false);
            Box(new Vector3(0.38f, 0.42f, 0.08f), 0.36f, x, z - 0.2f, HorrorLook.Tile, true);
        }

        static void Fridge(float x, float z)
        {
            Box(new Vector3(0.62f, 1.65f, 0.58f), 0f, x, z, HorrorLook.Metal, true);
            Box(new Vector3(0.46f, 0.03f, 0.02f), 1.05f, x, z - 0.3f, HorrorLook.Dark, false);
        }

        static void Table(float x, float z)
        {
            Box(new Vector3(1.35f, 0.08f, 0.75f), 0.68f, x, z, HorrorLook.Wood, true);
            Leg(x - 0.55f, z - 0.28f, 0.68f);
            Leg(x + 0.55f, z - 0.28f, 0.68f);
            Leg(x - 0.55f, z + 0.28f, 0.68f);
            Leg(x + 0.55f, z + 0.28f, 0.68f);
            Chair(x, z - 0.62f);
            Chair(x, z + 0.62f);
        }

        static void TableAt(float x, float z, float y)
        {
            Box(new Vector3(1.2f, 0.08f, 0.7f), y + 0.62f, x, z, HorrorLook.Wood, true);
            Leg(x - 0.5f, z - 0.26f, 0.62f, y);
            Leg(x + 0.5f, z - 0.26f, 0.62f, y);
            Leg(x - 0.5f, z + 0.26f, 0.62f, y);
            Leg(x + 0.5f, z + 0.26f, 0.62f, y);
        }

        static void Counter(float x, float z)
        {
            Box(new Vector3(0.5f, 0.86f, 1.5f), 0f, x, z, HorrorLook.Wood, true);
            Box(new Vector3(0.46f, 0.04f, 1.4f), 0.86f, x, z, HorrorLook.Dark, false);
        }

        static void Crate(float x, float z, float y)
        {
            Box(new Vector3(0.55f, 0.42f, 0.55f), y, x, z, HorrorLook.Wood, true);
        }

        static void Wardrobe(float x, float z)
        {
            Box(new Vector3(1.55f, 1.85f, 0.5f), 0f, x, z, HorrorLook.Wood, true);
            Box(new Vector3(0.02f, 1.6f, 0.02f), 0.12f, x, z - 0.26f, HorrorLook.Dark, false);
        }

        static void Post(float x, float z)
        {
            Box(new Vector3(0.14f, 2.45f, 0.14f), 0f, x, z, HorrorLook.Wood, true);
        }

        static void Leg(float x, float z, float h, float y = 0f)
        {
            Box(new Vector3(0.07f, h, 0.07f), y, x, z, HorrorLook.Dark, false);
        }

        static void Chair(float x, float z)
        {
            Box(new Vector3(0.36f, 0.06f, 0.36f), 0.42f, x, z, HorrorLook.Wood, false);
            Box(new Vector3(0.36f, 0.38f, 0.05f), 0.48f, x, z, HorrorLook.Dark, false);
        }

        static void Mirror(Vector3 pos, Vector3 face, float w, float h)
        {
            var frame = new GameObject("mirror");
            frame.transform.SetParent(root, false);
            frame.transform.position = pos;
            frame.transform.rotation = Quaternion.LookRotation(face);
            float t = 0.04f;
            Part(frame.transform, PrimitiveType.Cube, new Vector3(0f, h * 0.5f, 0f), new Vector3(w + t, t, 0.04f), Vector3.zero, HorrorLook.Dark);
            Part(frame.transform, PrimitiveType.Cube, new Vector3(0f, -h * 0.5f, 0f), new Vector3(w + t, t, 0.04f), Vector3.zero, HorrorLook.Dark);
            Part(frame.transform, PrimitiveType.Cube, new Vector3(-w * 0.5f, 0f, 0f), new Vector3(t, h, 0.04f), Vector3.zero, HorrorLook.Dark);
            Part(frame.transform, PrimitiveType.Cube, new Vector3(w * 0.5f, 0f, 0f), new Vector3(t, h, 0.04f), Vector3.zero, HorrorLook.Dark);
            Part(frame.transform, PrimitiveType.Cube, Vector3.zero, new Vector3(w, h, 0.015f), Vector3.zero, HorrorLook.Glass);
        }

        static void Exterior()
        {
            Box(new Vector3(23.4f, 0.16f, 29.4f), 2.74f, 11f, 12.1f, HorrorLook.Dark, false);
            Box(new Vector3(0.6f, 1.5f, 0.6f), 2.9f, 18.4f, 23.6f, HorrorLook.Concrete, false);
            Box(new Vector3(0.85f, 2.5f, 0.1f), 0f, 7.5f, 26.22f, HorrorLook.Boards, false);
            Box(new Vector3(1.1f, 2.5f, 0.1f), 0f, 10f, 26.22f, HorrorLook.Boards, false);
            Box(new Vector3(1.5f, 2.5f, 0.1f), 0f, 15.15f, 26.22f, HorrorLook.Boards, false);
            Box(new Vector3(0.12f, 2.4f, 0.14f), 0f, 10.85f, 26.16f, HorrorLook.Dark, false);
            Box(new Vector3(0.12f, 2.4f, 0.14f), 0f, 14.15f, 26.16f, HorrorLook.Dark, false);
            Box(new Vector3(3.5f, 0.14f, 0.14f), 2.28f, 12.5f, 26.16f, HorrorLook.Dark, false);
        }

        static void Tree(float x, float z, Mesh cone)
        {
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.transform.SetParent(root, false);
            trunk.transform.position = new Vector3(x, 1.2f, z);
            trunk.transform.localScale = new Vector3(0.32f, 1.2f, 0.32f);
            trunk.GetComponent<Renderer>().sharedMaterial = HorrorLook.Bark;
            var top = new GameObject("crown");
            top.transform.SetParent(root, false);
            top.transform.position = new Vector3(x, 2.05f, z);
            top.transform.localScale = new Vector3(1.6f, 2.2f, 1.6f);
            var filter = top.AddComponent<MeshFilter>();
            filter.sharedMesh = cone;
            var rend = top.AddComponent<MeshRenderer>();
            rend.sharedMaterial = HorrorLook.Thicket;
            var col = top.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, -0.2f, 0f);
            col.height = 1f;
            col.radius = 0.35f;
        }

        static Mesh ConeMesh()
        {
            const int seg = 6;
            var mesh = new Mesh();
            var verts = new Vector3[seg + 2];
            verts[0] = Vector3.up;
            for (int i = 0; i < seg; i++)
            {
                float a = i * Mathf.PI * 2f / seg;
                verts[i + 1] = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            }
            verts[seg + 1] = Vector3.zero;
            var tris = new int[seg * 6];
            int t = 0;
            for (int i = 0; i < seg; i++)
            {
                int a = 1 + i;
                int b = 1 + (i + 1) % seg;
                tris[t++] = 0; tris[t++] = b; tris[t++] = a;
                tris[t++] = seg + 1; tris[t++] = a; tris[t++] = b;
            }
            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            return mesh;
        }

        static float PathDistance(float x, float z)
        {
            var a = new Vector2(12.5f, 34.5f);
            var b = new Vector2(23.2f, 43.6f);
            var p = new Vector2(x, z);
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            return Vector2.Distance(p, a + ab * t);
        }

        static Gap MakeGap(string side, float from, float to) => new Gap { side = side, from = from, to = to };

        static List<Vector2> Side(Gap[] gaps, string side)
        {
            var list = new List<Vector2>();
            if (gaps == null) return list;
            foreach (var gap in gaps)
                if (gap.side == side) list.Add(new Vector2(gap.from, gap.to));
            list.Sort((a, b) => a.x.CompareTo(b.x));
            return list;
        }

        static List<Vector2> Cut(float a, float b, List<Vector2> gaps)
        {
            var segs = new List<Vector2>();
            float c = a;
            foreach (var gap in gaps)
            {
                float g0 = Mathf.Clamp(gap.x, a, b);
                float g1 = Mathf.Clamp(gap.y, a, b);
                if (g1 - g0 <= 0.02f) continue;
                if (g0 > c + 0.02f) segs.Add(new Vector2(c, g0));
                c = Mathf.Max(c, g1);
            }
            if (b - c > 0.02f) segs.Add(new Vector2(c, b));
            return segs;
        }

        static List<RectR> SubtractAll(List<RectR> pieces, RectR hole)
        {
            var next = new List<RectR>();
            foreach (var piece in pieces) next.AddRange(Subtract(piece, hole));
            return next;
        }

        static List<RectR> Subtract(RectR rect, RectR hole)
        {
            float x1 = rect.x, z1 = rect.z, x2 = rect.x + rect.w, z2 = rect.z + rect.d;
            float hx1 = Mathf.Max(x1, hole.x), hz1 = Mathf.Max(z1, hole.z);
            float hx2 = Mathf.Min(x2, hole.x + hole.w), hz2 = Mathf.Min(z2, hole.z + hole.d);
            var pieces = new List<RectR>();
            if (hx2 - hx1 < 0.02f || hz2 - hz1 < 0.02f)
            {
                pieces.Add(rect);
                return pieces;
            }
            if (hz1 - z1 > 0.02f) pieces.Add(new RectR(x1, z1, x2 - x1, hz1 - z1));
            if (z2 - hz2 > 0.02f) pieces.Add(new RectR(x1, hz2, x2 - x1, z2 - hz2));
            if (hx1 - x1 > 0.02f) pieces.Add(new RectR(x1, hz1, hx1 - x1, hz2 - hz1));
            if (x2 - hx2 > 0.02f) pieces.Add(new RectR(hx2, hz1, x2 - hx2, hz2 - hz1));
            return pieces;
        }

        struct Gap { public string side; public float from, to; }
        struct RectR
        {
            public float x, z, w, d;
            public RectR(float x, float z, float w, float d) { this.x = x; this.z = z; this.w = w; this.d = d; }
        }
    }
}
