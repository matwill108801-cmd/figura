using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Figura
{
    public class PlayerMotor : MonoBehaviour
    {
        public bool Control = false;
        public Transform Eyes;
        public Light Flash;
        public bool LightOn = true;
        public float Battery = 100f;
        public float LookScale = 1f;

        CharacterController body;
        float pitch;
        float bob;
        float vertical;
        float jolt;
        public string Ground = "wood";

        public void Boot()
        {
            body = gameObject.AddComponent<CharacterController>();
            body.height = 1.75f;
            body.radius = 0.34f;
            body.center = new Vector3(0f, 0.88f, 0f);
            body.stepOffset = 0.4f;
            body.slopeLimit = 52f;
            body.skinWidth = 0.05f;

            var eyes = new GameObject("Eyes");
            eyes.transform.SetParent(transform, false);
            eyes.transform.localPosition = new Vector3(0f, 1.58f, 0f);
            Eyes = eyes.transform;
            var cam = eyes.AddComponent<Camera>();
            cam.fieldOfView = 68f;
            cam.nearClipPlane = 0.06f;
            cam.farClipPlane = 48f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.015f, 0.012f, 0.01f);
            var extra = eyes.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            extra.renderPostProcessing = true;
            eyes.AddComponent<AudioListener>();

            var lamp = new GameObject("Flashlight");
            lamp.transform.SetParent(eyes.transform, false);
            lamp.transform.localPosition = new Vector3(0.18f, -0.12f, 0.2f);
            lamp.transform.localRotation = Quaternion.identity;
            Flash = lamp.AddComponent<Light>();
            Flash.type = LightType.Spot;
            Flash.lightUnit = LightUnit.Lumen;
            Flash.color = new Color(1f, 0.9f, 0.75f);
            Flash.intensity = 850f;
            Flash.range = 18f;
            Flash.spotAngle = 42f;
            Flash.innerSpotAngle = 18f;
            Flash.shadows = LightShadows.Soft;
            Flash.shadowStrength = 0.85f;
        }

        public void Jolt()
        {
            jolt = 0.45f;
        }

        public void Warp(Vector3 pos, float yawDegrees)
        {
            if (body != null) body.enabled = false;
            transform.position = pos;
            transform.rotation = Quaternion.Euler(0f, yawDegrees, 0f);
            pitch = 0f;
            if (Eyes != null) Eyes.localRotation = Quaternion.identity;
            vertical = 0f;
            if (body != null) body.enabled = true;
        }

        void Update()
        {
            if (!Control || Eyes == null) return;
            var keys = Keyboard.current;
            if (keys == null) return;

            if (keys.fKey.wasPressedThisFrame)
            {
                if (!LightOn && Battery <= 0f) return;
                LightOn = !LightOn;
            }

            var wish = Vector3.zero;
            var forward = Eyes.forward;
            forward.y = 0f;
            forward.Normalize();
            var right = Eyes.right;
            right.y = 0f;
            right.Normalize();
            if (keys.wKey.isPressed || keys.upArrowKey.isPressed) wish += forward;
            if (keys.sKey.isPressed || keys.downArrowKey.isPressed) wish -= forward;
            if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) wish += right;
            if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) wish -= right;
            if (wish.sqrMagnitude > 1f) wish.Normalize();

            var running = keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed;
            var speed = running ? 3.7f : 2.15f;
            if (body.isGrounded)
                vertical = -1.5f;
            else
                vertical += -20f * Time.deltaTime;
            body.Move(wish * speed * Time.deltaTime + Vector3.up * vertical * Time.deltaTime);
            runningHeld = running;
            movingHeld = wish.sqrMagnitude > 0.1f && body.isGrounded;
            SampleGround();
        }

        public void SampleGround()
        {
            Ground = "wood";
            var origin = transform.position + Vector3.up * 0.45f;
            var hits = Physics.RaycastAll(origin, Vector3.down, 1.5f, ~0, QueryTriggerInteraction.Ignore);
            float best = 99f;
            Collider ground = null;
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].collider == null || hits[i].collider is CharacterController) continue;
                if (hits[i].distance < best)
                {
                    best = hits[i].distance;
                    ground = hits[i].collider;
                }
            }
            if (ground != null)
            {
                var rend = ground.GetComponent<Renderer>();
                if (rend != null && rend.sharedMaterial != null && !string.IsNullOrEmpty(rend.sharedMaterial.name))
                    Ground = rend.sharedMaterial.name;
                else if (ground.sharedMaterial != null)
                    Ground = ground.sharedMaterial.name;
            }
            var p = transform.position;
            for (int i = 0; i < HouseBuilder.Rugs.Count; i++)
            {
                var rug = HouseBuilder.Rugs[i];
                if (p.x >= rug.xMin && p.x <= rug.xMax && p.z >= rug.yMin && p.z <= rug.yMax && p.y < 1.2f)
                    Ground = "carpet";
            }
        }

        bool runningHeld;
        bool movingHeld;
        public bool Moving => movingHeld;
        public bool Running => runningHeld;

        void LateUpdate()
        {
            if (!Control || Eyes == null) return;
            var mouse = Mouse.current;
            if (mouse != null)
            {
                var look = mouse.delta.ReadValue();
                look.x = Mathf.Clamp(look.x, -35f, 35f);
                look.y = Mathf.Clamp(look.y, -35f, 35f);
                var scale = Mathf.Clamp(LookScale, 0.25f, 2.5f);
                transform.Rotate(0f, look.x * 0.065f * scale, 0f);
                pitch = Mathf.Clamp(pitch - look.y * 0.055f * scale, -75f, 75f);
                Eyes.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }

            float bobRate = runningHeld ? 8f : 5.5f;
            float bobAmp = 0.02f;
            if (Ground == "carpet" || Ground == "fabric") { bobRate *= 0.92f; bobAmp = 0.014f; }
            else if (Ground == "concrete" || Ground == "tile" || Ground == "metal") { bobRate *= 1.06f; bobAmp = 0.024f; }
            else if (Ground == "dirt" || Ground == "thicket") { bobAmp = 0.018f; }
            bob += Time.deltaTime * bobRate * (movingHeld ? 1f : 0f);
            var bobY = movingHeld ? Mathf.Sin(bob) * bobAmp : 0f;
            var kick = Vector3.zero;
            if (jolt > 0f)
            {
                jolt -= Time.deltaTime;
                kick = new Vector3(Random.Range(-0.03f, 0.03f), Random.Range(-0.04f, 0.02f), 0f);
            }
            Eyes.localPosition = new Vector3(0f, 1.58f + bobY, 0f) + kick;

            if (LightOn && Battery > 0f)
            {
                Battery = Mathf.Max(0f, Battery - Time.deltaTime * 1.15f);
                if (Battery <= 0f) LightOn = false;
            }
            var dim = Battery < 18f ? 0.55f + Mathf.PerlinNoise(Time.time * 1.5f, 0f) * 0.2f : 1f;
            Flash.intensity = LightOn && Battery > 0f ? 850f * dim : 0f;
        }
    }
}
