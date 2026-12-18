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
        Transform armL;
        Transform armR;
        Transform legL;
        Transform legR;
        bool present;
        bool chasing;
        bool scare;
        float timer;
        float grace;
        float stare;
        float cooldown = 14f;
        float phase;
        float stuck;
        float chaseLeft;
        bool hallIntro;
        bool titlePose;

        public bool Visible => present;
        public Texture FaceTex { get; private set; }

        public void PoseBack(Vector3 feet, Vector3 faceToward)
        {
            feet.y = Ground(feet.x, feet.z);
            transform.position = feet;
            faceToward.y = feet.y;
            transform.LookAt(faceToward);
            present = false;
            chasing = false;
            titlePose = true;
            body.gameObject.SetActive(true);
            ResetBody();
            if (head != null) head.localRotation = Quaternion.Euler(16f, 0f, 0f);
        }

        public void PoseForEnding(Vector3 feet, Vector3 faceToward)
        {
            feet.y = Ground(feet.x, feet.z);
            transform.position = feet;
            faceToward.y = feet.y;
            transform.LookAt(faceToward);
            present = false;
            chasing = false;
            titlePose = false;
            body.gameObject.SetActive(true);
            ResetBody();
        }

        public void SetCollapse(float amount)
        {
            if (body == null) return;
            float u = Mathf.Clamp01(amount);
            body.localPosition = new Vector3(0f, Mathf.Lerp(0f, -0.85f, u), 0f);
            body.localRotation = Quaternion.Euler(Mathf.Lerp(0f, 76f, u), 0f, Mathf.Lerp(0f, 14f, u));
            body.localScale = new Vector3(0.9f, Mathf.Lerp(1.16f, 0.2f, u), 0.9f);
            if (u > 0.35f) Swing(Mathf.Lerp(0.2f, 1f, u), false);
            if (u >= 0.98f) ClearPose();
        }

        public void ClearPose()
        {
            titlePose = false;
            chasing = false;
            if (body != null)
            {
                ResetBody();
                body.gameObject.SetActive(false);
            }
        }

        public void Build()
        {
            body = new GameObject("Body").transform;
            body.SetParent(transform, false);
            body.localScale = new Vector3(0.9f, 1.16f, 0.9f);
            var coat = HorrorLook.Coat;
            var skin = GrimSkin();
            Part(body, new Vector3(0.34f, 0.32f, 0.2f), new Vector3(0f, 0.98f, 0.04f), coat);
            Part(body, new Vector3(0.4f, 0.52f, 0.22f), new Vector3(0f, 1.32f, 0.06f), coat);
            Part(body, new Vector3(0.5f, 0.14f, 0.2f), new Vector3(0f, 1.56f, 0.05f), coat);
            head = Part(body, new Vector3(0.28f, 0.34f, 0.26f), new Vector3(0f, 1.82f, 0.08f), skin);
            head.localRotation = Quaternion.Euler(16f, 0f, 0f);
            var face = GameObject.CreatePrimitive(PrimitiveType.Quad);
            face.transform.SetParent(head, false);
            face.transform.localPosition = new Vector3(0f, -0.01f, 0.14f);
            face.transform.localScale = new Vector3(0.24f, 0.3f, 1f);
            Object.DestroyImmediate(face.GetComponent<Collider>());
            FaceTex = Face();
            if (HorrorLook.Unlit != null)
            {
                var mat = new Material(HorrorLook.Unlit);
                mat.SetTexture("_BaseMap", FaceTex);
                mat.SetColor("_BaseColor", Color.white);
                face.GetComponent<Renderer>().sharedMaterial = mat;
            }
            armL = Arm(body, -1);
            armR = Arm(body, 1);
            legL = Leg(body, -1);
            legR = Leg(body, 1);
            body.gameObject.SetActive(false);
        }

        public void ResetStalker()
        {
            present = false;
            chasing = false;
            scare = false;
            cooldown = 14f;
            hallIntro = false;
            titlePose = false;
            stare = 0f;
            stuck = 0f;
            if (body != null) body.gameObject.SetActive(false);
        }

        public bool TakeScare()
        {
            if (!scare) return false;
            scare = false;
            return true;
        }

        void Update()
        {
            if (!titlePose || head == null) return;
            head.localRotation = Quaternion.Euler(16f, Mathf.Sin(Time.time * 0.55f) * 7f, 0f);
        }

        public void Tick(Transform eyes, Vector3 feet, bool hasShard, bool playing)
        {
            if (!playing || eyes == null || titlePose) return;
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
                    if (Random.value < 0.38f && TryBehind(eyes, feet)) return;
                    var spot = Pick(eyes);
                    if (spot.HasValue) Place(spot.Value, 2.4f + Random.value * 2.2f);
                    else cooldown = 8f;
                }
                return;
            }

            if (chasing)
            {
                Chase(feet);
                return;
            }

            grace -= Time.deltaTime;
            timer -= Time.deltaTime;
            var to = transform.position + Vector3.up * 1.6f - eyes.position;
            float dist = to.magnitude;
            float dot = Vector3.Dot(eyes.forward, to.normalized);
            bool seen = dot > 0.72f && dist < 14f;
            if (seen && grace <= 0f) stare += Time.deltaTime;
            else stare = 0f;
            float hold = hasShard ? 2.6f : 0.4f;
            if (stare > hold || timer <= 0f)
            {
                Hide(28f + Random.value * 16f);
                return;
            }

            var look = eyes.position;
            look.y = transform.position.y;
            transform.LookAt(look);
            if (head != null) head.localRotation = Quaternion.Euler(16f, 0f, Mathf.Sin(Time.time * 2.2f) * 6f);
            IdleSway();

            var flat = feet - transform.position;
            flat.y = 0f;
            if (grace <= 0f && flat.magnitude < 9f && flat.magnitude > 0.8f && Sees(feet))
            {
                chasing = true;
                chaseLeft = 8f;
            }
        }

        public bool TryBanish(Transform eyes)
        {
            if (!present || eyes == null) return false;
            var to = transform.position + Vector3.up * 1.6f - eyes.position;
            if (to.magnitude > 12f || Vector3.Dot(eyes.forward, to.normalized) < 0.7f) return false;
            Hide(999f);
            return true;
        }

        void Chase(Vector3 feet)
        {
            chaseLeft -= Time.deltaTime;
            if (chaseLeft <= 0f)
            {
                Hide(24f);
                return;
            }
            var flat = feet - transform.position;
            flat.y = 0f;
            float dist = flat.magnitude;
            if (dist < 1.05f)
            {
                Scare();
                return;
            }
            var dir = flat / dist;
            var look = feet;
            look.y = transform.position.y;
            transform.LookAt(look);
            var chest = transform.position + Vector3.up * 1.05f;
            float probe = Mathf.Min(0.65f, dist - 0.95f);
            Vector3 step = dir;
            if (Blocked(chest, dir, probe))
            {
                var side = Vector3.Cross(Vector3.up, dir);
                if (!Blocked(chest, side, 0.65f)) step = side;
                else if (!Blocked(chest, -side, 0.65f)) step = -side;
                else
                {
                    stuck += Time.deltaTime;
                    Swing(0.15f, false);
                    if (stuck > 2.2f) Hide(18f);
                    return;
                }
            }
            stuck = 0f;
            var next = transform.position + step * 1.35f * Time.deltaTime;
            next.y = Ground(next.x, next.z);
            transform.position = next;
            phase += Time.deltaTime * Mathf.PI * 2f * 1.15f;
            Swing(1f, true);
            if (head != null) head.localRotation = Quaternion.Euler(18f, Mathf.Sin(phase) * 4f, 0f);
        }

        void Scare()
        {
            scare = true;
            Hide(22f);
        }

        bool TryBehind(Transform eyes, Vector3 feet)
        {
            var back = -eyes.forward;
            back.y = 0f;
            if (back.sqrMagnitude < 0.01f) return false;
            back.Normalize();
            var spot = feet + back * 2.5f;
            var from = feet + back * 0.55f + Vector3.up * 1.15f;
            var delta = spot - feet;
            delta.y = 0f;
            if (Blocked(from, delta.normalized, delta.magnitude - 0.55f)) return false;
            float y = Ground(spot.x, spot.z);
            if (Mathf.Abs(y - feet.y) > 0.45f) return false;
            Place(new Vector3(spot.x, 0f, spot.z), 8f);
            chasing = true;
            chaseLeft = 8f;
            var face = feet;
            face.y = transform.position.y;
            transform.LookAt(face);
            return true;
        }

        bool Sees(Vector3 feet)
        {
            var origin = transform.position + Vector3.up * 1.45f;
            var target = feet + Vector3.up * 1.2f;
            var to = target - origin;
            float len = to.magnitude;
            if (len < 0.2f) return true;
            if (Blocked(origin, to / len, len - 0.2f)) return false;
            return Vector3.Dot(transform.forward, to / len) > 0.2f;
        }

        static bool Blocked(Vector3 origin, Vector3 dir, float dist)
        {
            if (dist <= 0.05f) return false;
            if (!Physics.Raycast(origin, dir, out var hit, dist)) return false;
            return hit.collider.GetComponentInParent<PlayerMotor>() == null;
        }

        void Place(Vector3 spot, float seconds)
        {
            float y = Ground(spot.x, spot.z);
            transform.position = new Vector3(spot.x, y, spot.z);
            present = true;
            chasing = false;
            timer = seconds;
            grace = 0.85f;
            stare = 0f;
            stuck = 0f;
            phase = 0f;
            body.gameObject.SetActive(true);
            ResetBody();
        }

        void ResetBody()
        {
            if (body == null) return;
            body.localPosition = Vector3.zero;
            body.localRotation = Quaternion.identity;
            body.localScale = new Vector3(0.9f, 1.16f, 0.9f);
            RestLimbs();
        }

        void Hide(float next)
        {
            present = false;
            chasing = false;
            cooldown = next;
            stare = 0f;
            stuck = 0f;
            if (body != null) body.gameObject.SetActive(false);
        }

        void Swing(float amount, bool walking)
        {
            float swing = Mathf.Sin(phase) * 34f * amount;
            if (!walking) swing = Mathf.Sin(Time.time * 1.3f) * 4f;
            if (legL != null) legL.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (legR != null) legR.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (armL != null) armL.localRotation = Quaternion.Euler(-swing * 0.65f + 10f, 0f, -6f);
            if (armR != null) armR.localRotation = Quaternion.Euler(swing * 0.65f + 10f, 0f, 6f);
        }

        void IdleSway()
        {
            Swing(0.2f, false);
        }

        void RestLimbs()
        {
            phase = 0f;
            Swing(0f, true);
        }

        Vector3? Pick(Transform eyes)
        {
            Vector3? best = null;
            float bestScore = -999f;
            foreach (var spot in spots)
            {
                var point = new Vector3(spot.x, Ground(spot.x, spot.y) + 1.5f, spot.y);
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

        static Material GrimSkin()
        {
            if (HorrorLook.Skin == null) return null;
            var mat = new Material(HorrorLook.Skin);
            mat.SetColor("_BaseColor", new Color(0.62f, 0.58f, 0.52f));
            return mat;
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

        static Transform Arm(Transform parent, int side)
        {
            var pivot = new GameObject("arm").transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = new Vector3(side * 0.3f, 1.5f, 0.04f);
            pivot.localRotation = Quaternion.Euler(10f, 0f, side * -6f);
            Part(pivot, new Vector3(0.1f, 0.38f, 0.1f), new Vector3(0f, -0.2f, 0f), HorrorLook.Coat);
            Part(pivot, new Vector3(0.09f, 0.36f, 0.09f), new Vector3(0f, -0.56f, 0.02f), HorrorLook.Coat);
            Part(pivot, new Vector3(0.1f, 0.12f, 0.08f), new Vector3(0f, -0.78f, 0.05f), GrimSkin());
            return pivot;
        }

        static Transform Leg(Transform parent, int side)
        {
            var pivot = new GameObject("leg").transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = new Vector3(side * 0.11f, 0.84f, 0.02f);
            Part(pivot, new Vector3(0.14f, 0.42f, 0.15f), new Vector3(0f, -0.2f, 0f), HorrorLook.Pants);
            Part(pivot, new Vector3(0.12f, 0.38f, 0.13f), new Vector3(0f, -0.58f, 0.01f), HorrorLook.Pants);
            Part(pivot, new Vector3(0.15f, 0.08f, 0.26f), new Vector3(0f, -0.78f, 0.06f), HorrorLook.Dark);
            return pivot;
        }

        static Texture2D Face()
        {
            var tex = new Texture2D(32, 32, TextureFormat.RGB24, false);
            tex.filterMode = FilterMode.Point;
            var pixels = new Color[32 * 32];
            var skin = new Color(0.72f, 0.67f, 0.6f);
            var bruise = new Color(0.28f, 0.18f, 0.18f);
            for (int i = 0; i < pixels.Length; i++) pixels[i] = skin;
            Paint(pixels, 4, 6, 8, 10, bruise);
            Paint(pixels, 6, 20, 7, 6, Color.black);
            Paint(pixels, 19, 18, 8, 7, Color.black);
            Paint(pixels, 8, 21, 2, 2, new Color(0.85f, 0.82f, 0.78f));
            Paint(pixels, 13, 8, 6, 9, Color.black);
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        static void Paint(Color[] pixels, int x, int y, int w, int h, Color color)
        {
            for (int yy = y; yy < y + h; yy++)
                for (int xx = x; xx < x + w; xx++)
                    if (xx >= 0 && yy >= 0 && xx < 32 && yy < 32)
                        pixels[yy * 32 + xx] = color;
        }
    }
}
