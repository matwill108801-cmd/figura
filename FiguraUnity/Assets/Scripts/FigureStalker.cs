using UnityEngine;

namespace Figura
{
    public class FigureStalker : MonoBehaviour
    {
        static readonly Vector2[] spots =
        {
            new Vector2(1.05f, 3.15f), new Vector2(6.7f, 8.7f), new Vector2(8.95f, 1.05f),
            new Vector2(11.05f, 14.5f), new Vector2(8.95f, 12.2f), new Vector2(19.35f, 2.15f),
            new Vector2(13.4f, 6.5f), new Vector2(17.15f, 14.15f), new Vector2(13.55f, 13.6f),
            new Vector2(5.35f, 17.55f), new Vector2(14.55f, 23.7f), new Vector2(18.6f, 19.2f),
            new Vector2(-6.1f, 39.8f), new Vector2(5.8f, 29.1f), new Vector2(-4.8f, 29.4f),
            new Vector2(1.8f, 39.4f), new Vector2(12.5f, 30.2f), new Vector2(17.2f, 38.4f),
            new Vector2(22.4f, 42.2f)
        };

        Transform body;
        Transform head;
        bool present;
        float timer;
        float grace;
        float stare;
        float cooldown = 36f;
        bool hallIntro;
        bool titlePose;

        public bool Visible => present;

        public void PoseBack(Vector3 feet, Vector3 faceToward)
        {
            feet.y = Ground(feet.x, feet.z);
            transform.position = feet;
            faceToward.y = feet.y;
            transform.LookAt(faceToward);
            present = false;
            titlePose = true;
            body.gameObject.SetActive(true);
            if (head != null) head.localRotation = Quaternion.identity;
        }

        public void ClearPose()
        {
            titlePose = false;
            if (body != null) body.gameObject.SetActive(false);
        }

        public void Build()
        {
            body = new GameObject("Body").transform;
            body.SetParent(transform, false);
            var coat = HorrorLook.Coat;
            var skin = HorrorLook.Skin;
            Part(body, new Vector3(0.42f, 0.28f, 0.24f), new Vector3(0f, 0.95f, 0f), coat);
            Part(body, new Vector3(0.46f, 0.48f, 0.26f), new Vector3(0f, 1.28f, 0f), coat);
            Part(body, new Vector3(0.58f, 0.16f, 0.22f), new Vector3(0f, 1.52f, 0f), coat);
            head = Part(body, new Vector3(0.26f, 0.3f, 0.24f), new Vector3(0f, 1.74f, 0f), skin);
            var face = GameObject.CreatePrimitive(PrimitiveType.Quad);
            face.transform.SetParent(head, false);
            face.transform.localPosition = new Vector3(0f, 0f, 0.13f);
            face.transform.localScale = new Vector3(0.22f, 0.26f, 1f);
            Object.DestroyImmediate(face.GetComponent<Collider>());
            if (HorrorLook.Unlit != null)
            {
                var mat = new Material(HorrorLook.Unlit);
                mat.SetTexture("_BaseMap", Face());
                mat.SetColor("_BaseColor", Color.white);
                face.GetComponent<Renderer>().sharedMaterial = mat;
            }
            Arm(body, -1);
            Arm(body, 1);
            Leg(body, -1);
            Leg(body, 1);
            body.gameObject.SetActive(false);
        }

        public void ResetStalker()
        {
            present = false;
            cooldown = 36f;
            hallIntro = false;
            titlePose = false;
            stare = 0f;
            if (body != null) body.gameObject.SetActive(false);
        }

        void Update()
        {
            if (!titlePose || head == null) return;
            head.localRotation = Quaternion.Euler(0f, Mathf.Sin(Time.time * 0.55f) * 7f, 0f);
        }

        public void Tick(Transform eyes, Vector3 feet, bool hasShard, bool playing)
        {
            if (!playing || eyes == null) return;
            if (!hallIntro && feet.x > 8.45f && feet.z > 3f && feet.z < 9f)
            {
                var intro = Pick(eyes);
                if (intro.HasValue)
                {
                    hallIntro = true;
                    Place(intro.Value, 3.2f);
                }
            }

            if (!present)
            {
                cooldown -= Time.deltaTime;
                if (cooldown <= 0f)
                {
                    var spot = Pick(eyes);
                    if (spot.HasValue) Place(spot.Value, 2.4f + Random.value * 2.2f);
                    else cooldown = 8f;
                }
                return;
            }

            grace -= Time.deltaTime;
            timer -= Time.deltaTime;
            var to = transform.position + Vector3.up * 1.5f - eyes.position;
            float dist = to.magnitude;
            float dot = Vector3.Dot(eyes.forward, to.normalized);
            bool seen = dot > 0.72f && dist < 14f;
            if (seen && grace <= 0f) stare += Time.deltaTime;
            else stare = 0f;
            float hold = hasShard ? 2.6f : 0.4f;
            if (stare > hold || timer <= 0f) Hide(40f + Random.value * 22f);

            if (!present) return;
            var look = eyes.position;
            look.y = transform.position.y;
            transform.LookAt(look);
            if (head != null) head.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 3.4f) * 4f);
        }

        public bool TryBanish(Transform eyes)
        {
            if (!present || eyes == null) return false;
            var to = transform.position + Vector3.up * 1.5f - eyes.position;
            if (to.magnitude > 12f || Vector3.Dot(eyes.forward, to.normalized) < 0.7f) return false;
            Hide(999f);
            return true;
        }

        void Place(Vector3 spot, float seconds)
        {
            float y = Ground(spot.x, spot.z);
            transform.position = new Vector3(spot.x, y, spot.z);
            present = true;
            timer = seconds;
            grace = 0.7f;
            stare = 0f;
            body.gameObject.SetActive(true);
        }

        void Hide(float next)
        {
            present = false;
            cooldown = next;
            stare = 0f;
            if (body != null) body.gameObject.SetActive(false);
        }

        Vector3? Pick(Transform eyes)
        {
            Vector3? best = null;
            float bestScore = -999f;
            foreach (var spot in spots)
            {
                var point = new Vector3(spot.x, Ground(spot.x, spot.y) + 1.4f, spot.y);
                var to = point - eyes.position;
                float dist = to.magnitude;
                if (dist < 4.2f || dist > 12f) continue;
                float dot = Vector3.Dot(eyes.forward, to / dist);
                if (dot < 0.42f) continue;
                if (Physics.Raycast(eyes.position, to / dist, dist - 0.35f)) continue;
                float score = dot * 3f - Mathf.Abs(dist - 7f) * 0.15f;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = new Vector3(spot.x, 0f, spot.y);
                }
            }
            return best;
        }

        static float Ground(float x, float z)
        {
            var hits = Physics.RaycastAll(new Vector3(x, 12f, z), Vector3.down, 30f);
            float best = 0f;
            bool found = false;
            foreach (var hit in hits)
            {
                if (hit.normal.y < 0.7f) continue;
                if (!found || hit.point.y < best)
                {
                    best = hit.point.y;
                    found = true;
                }
            }
            return found ? best : 0f;
        }

        static Transform Part(Transform parent, Vector3 size, Vector3 pos, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            return go.transform;
        }

        static void Arm(Transform parent, int side)
        {
            var pivot = new GameObject("arm").transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = new Vector3(side * 0.34f, 1.5f, 0f);
            pivot.localRotation = Quaternion.Euler(12f, 0f, side * -16f);
            Part(pivot, new Vector3(0.13f, 0.32f, 0.13f), new Vector3(0f, -0.16f, 0f), HorrorLook.Coat);
            Part(pivot, new Vector3(0.11f, 0.3f, 0.12f), new Vector3(0f, -0.46f, 0.04f), HorrorLook.Coat);
            Part(pivot, new Vector3(0.1f, 0.1f, 0.08f), new Vector3(0f, -0.62f, 0.08f), HorrorLook.Skin);
        }

        static void Leg(Transform parent, int side)
        {
            Part(parent, new Vector3(0.16f, 0.42f, 0.17f), new Vector3(side * 0.12f, 0.68f, 0f), HorrorLook.Pants);
            Part(parent, new Vector3(0.14f, 0.36f, 0.15f), new Vector3(side * 0.12f, 0.3f, 0.01f), HorrorLook.Pants);
            Part(parent, new Vector3(0.16f, 0.1f, 0.26f), new Vector3(side * 0.12f, 0.06f, 0.04f), HorrorLook.Dark);
        }

        static Texture2D Face()
        {
            var tex = new Texture2D(32, 32, TextureFormat.RGB24, false);
            tex.filterMode = FilterMode.Point;
            var pixels = new Color[32 * 32];
            var skin = new Color(0.55f, 0.42f, 0.36f);
            for (int i = 0; i < pixels.Length; i++) pixels[i] = skin;
            Paint(pixels, 8, 18, 5, 4, Color.black);
            Paint(pixels, 19, 18, 5, 4, Color.black);
            Paint(pixels, 12, 10, 8, 2, new Color(0.15f, 0.05f, 0.05f));
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        static void Paint(Color[] pixels, int x, int y, int w, int h, Color color)
        {
            for (int yy = y; yy < y + h; yy++)
                for (int xx = x; xx < x + w; xx++)
                    pixels[yy * 32 + xx] = color;
        }
    }
}
