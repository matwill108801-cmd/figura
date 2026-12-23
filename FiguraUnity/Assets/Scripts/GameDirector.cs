using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Figura
{
    public class GameDirector : MonoBehaviour
    {
        HouseRefs house;
        PlayerMotor player;
        FigureStalker figure;
        AudioSource drone;
        AudioSource stings;
        AudioClip blip;
        AudioClip scream;
        AudioClip step;
        AudioClip stepHard;
        AudioClip stepSoft;
        AudioClip stepDirt;
        AudioClip creak;
        AudioClip glass;
        AudioClip presence;
        float stepTimer;
        bool figureHeard;
        GameObject scareRoot;
        Image scareFlash;
        float scareLeft;

        bool hasKey;
        bool hasLever;
        bool hasChain;
        bool hasShard;
        bool hasHammer;
        bool glassBroken;
        bool won;
        bool playing;
        bool started;
        float doorAngle;
        int prologue;

        Font font;
        GameObject menu;
        GameObject settings;
        GameObject prologuePanel;
        GameObject ending;
        GameObject hud;
        Slider lookSlider;
        Text lookValue;
        Slider volumeSlider;
        Text volumeValue;
        Image menuDim;
        GameObject titleScrim;
        Light titleFill;
        Light titleCast;
        GameObject skipRoot;
        Text cutsceneLine;
        float cutsceneTime;
        float cutsceneLength = 12.6f;
        int cutMode;
        float foyerLamp;
        Image skipFill;
        bool inCutscene;
        float skipHold;
        Text menuKicker;
        Text menuTitle;
        Text menuLead;
        Text playLabel;
        RectTransform playRect;
        RectTransform settingsRect;
        GameObject homeButton;
        GameObject quitButton;
        Text prologueText;
        Text prologueNext;
        Text endingKicker;
        Text endingTitle;
        Text endingLead;
        Text objective;
        Text prompt;
        Text note;
        Text battery;
        Text location;

        static readonly string[] prologueLines =
        {
            "Дождь закрыл фары, и я свернул к единственному свету на дороге.",
            "Дверь этого дома была приоткрыта. Я хотел только спросить, как выехать обратно.",
            "На пороге свет погас. Где-то внутри скрипнула половица."
        };

        void Awake()
        {
            if (!HorrorLook.Init())
            {
                ShowShaderFailure();
                return;
            }
            house = HouseBuilder.Build();
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            var body = new GameObject("Player");
            player = body.AddComponent<PlayerMotor>();
            player.Boot();
            player.LookScale = PlayerPrefs.GetFloat("figura.look", 1f);
            player.Warp(new Vector3(4f, 0.08f, 6f), 90f);

            var stalker = new GameObject("Figure");
            figure = stalker.AddComponent<FigureStalker>();
            figure.Build();

            BuildAudio();
            AudioListener.volume = PlayerPrefs.GetFloat("figura.volume", 1f);
            BuildVolume();
            var fill = new GameObject("TitleFill");
            fill.transform.position = new Vector3(2.3f, 1.65f, 0.35f);
            titleFill = fill.AddComponent<Light>();
            titleFill.type = LightType.Point;
            titleFill.lightUnit = LightUnit.Lumen;
            titleFill.color = new Color(1f, 0.74f, 0.52f);
            titleFill.intensity = 90f;
            titleFill.range = 5f;
            titleFill.shadows = LightShadows.None;
            titleFill.enabled = false;
            var cast = new GameObject("TitleCast");
            cast.transform.position = new Vector3(2.55f, 1.45f, 0.05f);
            cast.transform.LookAt(new Vector3(4.7f, 0.9f, 3.4f));
            titleCast = cast.AddComponent<Light>();
            titleCast.type = LightType.Spot;
            titleCast.lightUnit = LightUnit.Lumen;
            titleCast.color = new Color(1f, 0.55f, 0.38f);
            titleCast.intensity = 1600f;
            titleCast.range = 11f;
            titleCast.spotAngle = 48f;
            titleCast.innerSpotAngle = 16f;
            titleCast.shadows = LightShadows.Soft;
            titleCast.shadowStrength = 0.9f;
            titleCast.enabled = false;
            BuildUi();
            ShowMenu(false);
        }

        void Update()
        {
            var keys = Keyboard.current;
            var mouse = Mouse.current;
            if (inCutscene)
            {
                TickCutscene(keys);
                return;
            }

            if (settings != null && settings.activeSelf && keys != null && keys.escapeKey.wasPressedThisFrame)
            {
                CloseSettings();
                return;
            }

            if (playing && !won && keys != null && keys.escapeKey.wasPressedThisFrame)
            {
                playing = false;
                player.Control = false;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                ShowMenu(true);
            }

            if (playing && !won && mouse != null && mouse.leftButton.wasPressedThisFrame && hasShard && figure.TryBanish(player.Eyes))
            {
                ShowEnding(true);
            }

            if (playing && !won)
            {
                figure.Tick(player.Eyes, player.transform.position, hasShard, true);
                if (figure.TakeScare()) BeginScare();
                TickScare();
                InteractLook();
                if (hasKey)
                {
                    doorAngle = Mathf.MoveTowards(doorAngle, 78f, Time.deltaTime * 80f);
                    house.Door.localRotation = Quaternion.Euler(0f, -doorAngle, 0f);
                }
                var p = player.transform.position;
                if (hasKey && p.z < -1.15f && p.x > 2.2f && p.x < 5.8f) ShowEnding(false);
                UpdateHud();
                UpdateFog();
                TickSteps();
                TickFigureSound();
                if (house.Hall != null) house.Hall.intensity = 400f + Mathf.PerlinNoise(Time.time * 0.7f, 2f) * 36f;
            }

#if UNITY_EDITOR
            if (Application.isBatchMode && Time.realtimeSinceStartup > 2.5f)
            {
                Debug.Log("FIGURA_PLAY_OK");
                UnityEditor.EditorApplication.Exit(0);
            }
#endif
        }

        void InteractLook()
        {
            prompt.text = "";
            var item = LookPickup();
            if (item != null)
            {
                if (item.kind == "note") note.text = item.text;
                else if (item.kind == "key") prompt.text = "E — взять ключ";
                else if (item.kind == "lever") prompt.text = "E — взять рычаг";
                else if (item.kind == "chain") prompt.text = "E — взять ключ от цепи";
                else if (item.kind == "shard") prompt.text = "E — взять осколок";
                else if (item.kind == "hammer") prompt.text = "E — взять молоток";
                else if (item.kind == "glass") prompt.text = hasHammer ? "E — разбить стекло" : "Нужен молоток из подвала";
                else if (item.kind == "battery") prompt.text = "E — батарейка";
            }
            else if (note.text != "Подвал открылся." && note.text != "Цепь снята." && note.text != "Где-то открылась дверь." && note.text != "Холодное стекло. Смотри на неё и ударь." && note.text != "Молоток тяжёлый. Стекло в ванной." && note.text != "Стекло осыпалось. Осколок на полу.")
            {
                note.text = "";
            }

            if (prompt.text == "" && hasShard && figure.Visible && player.Eyes != null)
            {
                var to = figure.transform.position + Vector3.up * 1.5f - player.Eyes.position;
                if (to.magnitude < 12f && Vector3.Dot(player.Eyes.forward, to.normalized) > 0.7f)
                    prompt.text = "ЛКМ — ударить осколком";
            }

            var keys = Keyboard.current;
            if (keys != null && keys.eKey.wasPressedThisFrame && item != null && item.kind != "note" && item.kind != "glass") Take(item);
            if (keys != null && keys.eKey.wasPressedThisFrame && item != null && item.kind == "glass" && hasHammer && !glassBroken) BreakGlass(item);
        }

        Pickup LookPickup()
        {
            if (player.Eyes == null) return null;
            if (!Physics.Raycast(player.Eyes.position, player.Eyes.forward, out var hit, 1.8f)) return null;
            return hit.collider.GetComponentInParent<Pickup>();
        }

        void Take(Pickup item)
        {
            if (item.kind == "battery")
            {
                player.Battery = Mathf.Min(100f, player.Battery + 42f);
                Sting(blip, 0.25f);
            }
            else if (item.kind == "lever")
            {
                hasLever = true;
                house.Hatch.SetActive(false);
                note.text = "Подвал открылся.";
                Sting(creak, 0.45f);
            }
            else if (item.kind == "chain")
            {
                hasChain = true;
                house.WoodsGate.SetActive(false);
                note.text = "Цепь снята.";
                Sting(creak, 0.4f);
            }
            else if (item.kind == "hammer")
            {
                hasHammer = true;
                note.text = "Молоток тяжёлый. Стекло в ванной.";
                Sting(blip, 0.35f);
            }
            else if (item.kind == "shard")
            {
                hasShard = true;
                note.text = "Холодное стекло. Смотри на неё и ударь.";
                Sting(blip, 0.3f);
            }
            else if (item.kind == "key")
            {
                hasKey = true;
                note.text = "Где-то открылась дверь.";
                Sting(creak, 0.55f);
            }
            item.gameObject.SetActive(false);
        }

        void BreakGlass(Pickup item)
        {
            glassBroken = true;
            var pane = item.transform.Find("pane");
            if (pane != null) pane.gameObject.SetActive(false);
            if (house.Shard != null) house.Shard.SetActive(true);
            note.text = "Стекло осыпалось. Осколок на полу.";
            Sting(glass, 0.8f);
        }

        void UpdateHud()
        {
            if (hasKey) objective.text = "Парадная открыта. Уходи.";
            else if (!hasLever) objective.text = "Рычаг от подвала лежит в кладовой.";
            else if (!hasChain) objective.text = "В подвале ключ от цепи. Чаща за кухней.";
            else objective.text = "Цепь снята. Ключ от двери лежит в чаще.";
            if (!hasShard)
            {
                if (!hasHammer) objective.text += " Молоток для стекла — в подвале.";
                else if (!glassBroken) objective.text += " Разбей стекло в ванной.";
                else objective.text += " Подними осколок.";
            }
            else if (!hasKey) objective.text += " Осколок при тебе: смотри и бей.";

            int bars = Mathf.RoundToInt(player.Battery / 100f * 8f);
            battery.text = "фонарик " + new string('█', bars) + new string('░', 8 - bars);
            var room = RoomName(player.transform.position);
            if (!string.IsNullOrEmpty(room)) location.text = room;
        }

        void UpdateFog()
        {
            var p = player.transform.position;
            float density = 0.024f;
            var color = new Color(0.02f, 0.014f, 0.012f);
            if (p.y < -1.2f)
            {
                density = 0.06f;
                color = new Color(0.06f, 0.012f, 0.01f);
            }
            else if (p.z > 26.2f && p.x > 10f)
            {
                density = 0.04f;
                color = new Color(0.012f, 0.016f, 0.012f);
            }
            RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, density, Time.deltaTime);
            RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, color, Time.deltaTime);
            if (player.Eyes != null) player.Eyes.GetComponent<Camera>().backgroundColor = RenderSettings.fogColor;
        }

        static string RoomName(Vector3 p)
        {
            if (p.y < -1.2f) return "Подвал";
            if (p.z > 26.05f && p.x > 10f && p.x < 34f) return "Чаща";
            if (p.x > 16f && p.z > 17.4f && p.z < 22.8f) return "Кладовая";
            if (p.x > 12f && p.z > 8f && p.z < 15f && p.x < 18f) return "Ванная";
            if (p.x > 12f && p.z < 8f && p.z > 0f) return "Спальня";
            if (p.z > 16f && p.x > 4f && p.x < 16f) return "Кухня";
            if (p.x > 8f && p.x < 12f && p.z > 0f && p.z < 16f) return "Коридор";
            if (p.z < 2f && p.z > -2f) return "Крыльцо";
            if (p.z > 2f && p.x < 8f) return "Прихожая";
            return "";
        }

        void ShowShaderFailure()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var text = Label(canvasGo.transform, "Шейдеры не попали в сборку.", 28, Vector2.zero, new Color(0.9f, 0.84f, 0.74f));
            text.rectTransform.sizeDelta = new Vector2(900f, 80f);
        }

        void ShowMenu(bool paused)
        {
            menu.SetActive(true);
            settings.SetActive(false);
            hud.SetActive(false);
            ending.SetActive(false);
            prologuePanel.SetActive(false);
            menuKicker.text = paused ? "пауза" : "хоррор от первого лица";
            menuLead.text = paused ? "Она всё ещё в доме." : "Дождь загнал тебя в дом. Можно уйти с ключом. Можно разбить её осколком.";
            playLabel.text = paused ? "Продолжить" : "Играть";
            if (paused) LayoutPause();
            else LayoutTitle();
        }

        void LayoutTitle()
        {
            menuDim.color = new Color(0f, 0f, 0f, 0f);
            titleScrim.SetActive(true);
            titleScrim.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.5f);
            titleFill.enabled = true;
            titleCast.enabled = true;
            house.Door.localRotation = Quaternion.Euler(0f, -78f, 0f);
            player.LightOn = false;
            player.Flash.intensity = 0f;
            player.Warp(new Vector3(3.55f, 0.08f, -0.85f), 7f);
            player.Eyes.localRotation = Quaternion.Euler(12f, 0f, 0f);
            figure.PoseBack(new Vector3(4.45f, 0f, 2.22f), new Vector3(4.45f, 0f, 8f));
            menuKicker.gameObject.SetActive(false);
            menuLead.gameObject.SetActive(false);
            PlaceText(menuTitle.rectTransform, new Vector2(56f, 210f), new Vector2(420f, 100f), TextAnchor.MiddleLeft);
            PlaceButton(playRect, new Vector2(56f, 100f), new Vector2(360f, 72f));
            PlaceButton(settingsRect, new Vector2(56f, 8f), new Vector2(360f, 72f));
            if (homeButton != null) homeButton.SetActive(false);
            if (quitButton != null)
            {
                quitButton.SetActive(true);
                PlaceButton(quitButton.GetComponent<RectTransform>(), new Vector2(56f, -84f), new Vector2(360f, 72f));
            }
        }

        void LayoutPause()
        {
            menuDim.color = new Color(0f, 0f, 0f, 0.82f);
            titleScrim.SetActive(false);
            if (titleFill != null) titleFill.enabled = false;
            if (titleCast != null) titleCast.enabled = false;
            menuKicker.gameObject.SetActive(true);
            menuLead.gameObject.SetActive(true);
            PlaceText(menuKicker.rectTransform, new Vector2(0f, 210f), new Vector2(900f, 60f), TextAnchor.MiddleCenter);
            PlaceText(menuTitle.rectTransform, new Vector2(0f, 130f), new Vector2(900f, 90f), TextAnchor.MiddleCenter);
            PlaceText(menuLead.rectTransform, new Vector2(0f, 50f), new Vector2(760f, 80f), TextAnchor.MiddleCenter);
            PlaceButton(playRect, new Vector2(0f, -40f), new Vector2(280f, 56f));
            PlaceButton(settingsRect, new Vector2(0f, -108f), new Vector2(280f, 56f));
            if (quitButton != null) quitButton.SetActive(false);
            if (homeButton != null)
            {
                homeButton.SetActive(true);
                PlaceButton(homeButton.GetComponent<RectTransform>(), new Vector2(0f, -176f), new Vector2(280f, 56f));
            }
        }

        static void PlaceText(RectTransform rect, Vector2 pos, Vector2 size, TextAnchor align)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(align == TextAnchor.MiddleLeft ? 0f : 0.5f, 0.5f);
            if (align == TextAnchor.MiddleLeft)
            {
                rect.anchorMin = new Vector2(0f, 0.5f);
                rect.anchorMax = new Vector2(0f, 0.5f);
            }
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            var text = rect.GetComponent<Text>();
            if (text != null) text.alignment = align;
        }

        static void PlaceButton(RectTransform rect, Vector2 pos, Vector2 size)
        {
            bool left = pos.x > 0f && size.x > 300f;
            rect.anchorMin = rect.anchorMax = left ? new Vector2(0f, 0.5f) : new Vector2(0.5f, 0.5f);
            rect.pivot = left ? new Vector2(0f, 0.5f) : new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            var label = rect.GetComponentInChildren<Text>();
            if (label == null) return;
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = Vector2.zero;
            label.rectTransform.offsetMax = Vector2.zero;
            label.fontSize = size.y > 64f ? 26 : 22;
        }

        void BeginScare()
        {
            scareLeft = 0.7f;
            scareRoot.SetActive(true);
            scareFlash.color = new Color(0.93f, 0.88f, 0.82f, 1f);
            if (stings != null && scream != null) stings.PlayOneShot(scream, 0.9f);
            player.Jolt();
        }

        void TickScare()
        {
            if (scareLeft <= 0f || scareRoot == null) return;
            scareLeft -= Time.deltaTime;
            float alpha = scareLeft > 0.45f ? 1f : Mathf.Clamp01(scareLeft / 0.45f);
            scareFlash.color = new Color(0.05f, 0.02f, 0.02f, alpha);
            if (scareLeft <= 0f) scareRoot.SetActive(false);
        }

        void OnPlay()
        {
            if (!started && !won)
            {
                menu.SetActive(false);
                StartCutscene();
                return;
            }
            Begin();
        }

        void ToMainMenu()
        {
            playing = false;
            started = false;
            won = false;
            player.Control = false;
            scareLeft = 0f;
            if (scareRoot != null) scareRoot.SetActive(false);
            ResetGame();
            ShowMenu(false);
        }

        void QuitGame()
        {
            Application.Quit();
        }

        void StartCutscene()
        {
            inCutscene = true;
            cutMode = 0;
            cutsceneLength = 12.6f;
            skipHold = 0f;
            cutsceneTime = 0f;
            skipRoot.SetActive(true);
            skipFill.rectTransform.anchorMax = new Vector2(0f, 1f);
            titleFill.enabled = false;
            titleCast.enabled = false;
            player.Control = false;
            player.LightOn = false;
            player.Flash.intensity = 0f;
            foyerLamp = house.Foyer != null ? house.Foyer.intensity : 360f;
            if (house.Foyer != null) house.Foyer.intensity = 900f;
            figure.PoseBack(new Vector3(4.4f, 0f, 3.35f), new Vector3(4.4f, 0f, 8f));
            FrameCutscene(0f);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = false;
        }

        void TickCutscene(Keyboard keys)
        {
            if (keys != null && keys.eKey.isPressed) skipHold += Time.deltaTime;
            else skipHold = Mathf.Max(0f, skipHold - Time.deltaTime * 3f);
            if (skipFill != null) skipFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(skipHold / 3f), 1f);
            if (skipHold >= 3f)
            {
                FinishCutscene();
                return;
            }
            cutsceneTime += Time.deltaTime;
            if (cutsceneTime >= cutsceneLength) FinishCutscene();
            else if (cutMode == 1) FrameBreak(cutsceneTime);
            else if (cutMode == 2) FrameLeave(cutsceneTime);
            else FrameCutscene(cutsceneTime);
        }

        void FrameCutscene(float t)
        {
            Vector3 from;
            Vector3 to;
            float yaw0;
            float yaw1;
            float pitch0;
            float pitch1;
            float door0;
            float door1;
            float span;
            float start;
            if (t < 5.2f)
            {
                from = new Vector3(4.25f, 0.08f, -1.45f);
                to = new Vector3(4.25f, 0.08f, -0.35f);
                yaw0 = 1f;
                yaw1 = 2f;
                pitch0 = 6f;
                pitch1 = 4f;
                door0 = 72f;
                door1 = 76f;
                span = 5.2f;
                start = 0f;
                cutsceneLine.text = prologueLines[0];
            }
            else if (t < 9.6f)
            {
                from = new Vector3(4.25f, 0.08f, -0.35f);
                to = new Vector3(4.3f, 0.08f, 0.85f);
                yaw0 = 2f;
                yaw1 = 1f;
                pitch0 = 4f;
                pitch1 = 1f;
                door0 = 76f;
                door1 = 78f;
                span = 4.4f;
                start = 5.2f;
                cutsceneLine.text = prologueLines[1];
            }
            else
            {
                from = new Vector3(4.3f, 0.08f, 0.85f);
                to = new Vector3(4.35f, 0.08f, 1.15f);
                yaw0 = 1f;
                yaw1 = 0f;
                pitch0 = 1f;
                pitch1 = 4f;
                door0 = 78f;
                door1 = 78f;
                span = 3f;
                start = 9.6f;
                cutsceneLine.text = prologueLines[2];
                if (house.Foyer != null)
                    house.Foyer.intensity = Mathf.Lerp(900f, 0f, Mathf.Clamp01((t - 10.6f) / 0.35f));
            }
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - start) / span));
            var pos = Vector3.Lerp(from, to, u);
            pos.y += Mathf.Sin(t * 7.2f) * 0.012f;
            house.Door.localRotation = Quaternion.Euler(0f, -Mathf.Lerp(door0, door1, u), 0f);
            player.Warp(pos, Mathf.Lerp(yaw0, yaw1, u));
            player.Eyes.localRotation = Quaternion.Euler(Mathf.Lerp(pitch0, pitch1, u), 0f, 0f);
            player.Flash.intensity = 0f;
        }

        void FrameBreak(float t)
        {
            cutsceneLine.text = "Ты не отвёл глаз. Осколок стал тёплым, и фигура рассыпалась.";
            var pos = Vector3.Lerp(new Vector3(4.25f, 0.08f, 3.35f), new Vector3(4.3f, 0.08f, 3.7f), Mathf.Clamp01(t / 6.5f));
            pos.y += Mathf.Sin(t * 6f) * 0.008f;
            house.Door.localRotation = Quaternion.identity;
            player.Warp(pos, 2f);
            player.Eyes.localRotation = Quaternion.Euler(Mathf.Lerp(4f, 12f, Mathf.Clamp01(t / 6f)), 0f, 0f);
            player.Flash.intensity = 0f;
            float fall = Mathf.Clamp01((t - 1.6f) / 4.2f);
            figure.SetCollapse(fall);
            if (house.Foyer != null) house.Foyer.intensity = Mathf.Lerp(700f, 40f, fall);
        }

        void FrameLeave(float t)
        {
            Vector3 from;
            Vector3 to;
            float yaw0;
            float yaw1;
            float door0;
            float door1;
            float span;
            float start;
            if (t < 3.6f)
            {
                from = new Vector3(4.2f, 0.08f, 0.95f);
                to = new Vector3(4.2f, 0.08f, -0.75f);
                yaw0 = 180f;
                yaw1 = 180f;
                door0 = 76f;
                door1 = 76f;
                span = 3.6f;
                start = 0f;
                cutsceneLine.text = "Дверь за спиной ещё открыта.";
            }
            else
            {
                from = new Vector3(4.2f, 0.08f, -0.75f);
                to = new Vector3(4.25f, 0.08f, -1.15f);
                yaw0 = 180f;
                yaw1 = 0f;
                door0 = 76f;
                door1 = 0f;
                span = 4.8f;
                start = 3.6f;
                cutsceneLine.text = "Дверь закрылась. В углах крыльца никого нет.";
            }
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - start) / span));
            var pos = Vector3.Lerp(from, to, u);
            pos.y += Mathf.Sin(t * 7.2f) * 0.01f;
            house.Door.localRotation = Quaternion.Euler(0f, -Mathf.Lerp(door0, door1, u), 0f);
            player.Warp(pos, Mathf.Lerp(yaw0, yaw1, u));
            player.Eyes.localRotation = Quaternion.Euler(6f, 0f, 0f);
            player.Flash.intensity = 0f;
            figure.ClearPose();
        }

        void FinishCutscene()
        {
            if (!inCutscene) return;
            inCutscene = false;
            if (house.Foyer != null) house.Foyer.intensity = foyerLamp;
            figure.ClearPose();
            if (skipRoot != null) skipRoot.SetActive(false);
            if (cutMode == 0)
            {
                Begin();
                return;
            }
            ending.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void OnPrologue()
        {
            prologue++;
            if (prologue >= prologueLines.Length)
            {
                prologuePanel.SetActive(false);
                Begin();
                return;
            }
            prologueText.text = prologueLines[prologue];
            prologueNext.text = prologue == prologueLines.Length - 1 ? "Войти" : "Дальше";
        }

        void Begin()
        {
            if (won) ResetGame();
            if (!started)
            {
                figure.ClearPose();
                titleFill.enabled = false;
                titleCast.enabled = false;
                house.Door.localRotation = Quaternion.identity;
                player.LightOn = true;
                player.Warp(new Vector3(4f, 0.08f, 6f), 90f);
            }
            started = true;
            playing = true;
            won = false;
            player.Control = true;
            menu.SetActive(false);
            prologuePanel.SetActive(false);
            ending.SetActive(false);
            hud.SetActive(true);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (drone != null && !drone.isPlaying) drone.Play();
        }

        void ShowEnding(bool broke)
        {
            won = true;
            playing = false;
            player.Control = false;
            player.Flash.intensity = 0f;
            hud.SetActive(false);
            menu.SetActive(false);
            ending.SetActive(false);
            cutMode = broke ? 1 : 2;
            cutsceneLength = broke ? 7.4f : 8.4f;
            inCutscene = true;
            skipHold = 0f;
            cutsceneTime = 0f;
            skipRoot.SetActive(true);
            skipFill.rectTransform.anchorMax = new Vector2(0f, 1f);
            titleFill.enabled = false;
            titleCast.enabled = false;
            player.LightOn = false;
            player.Flash.intensity = 0f;
            endingKicker.text = broke ? "она сломалась" : "конец плёнки";
            endingTitle.text = broke ? "Её больше нет" : "Ты вышел";
            endingLead.text = broke
                ? "Ты не отвёл глаз. Осколок стал тёплым, и фигура рассыпалась. В доме тихо."
                : "Дверь за спиной закрылась. В углах крыльца никого нет. Пока.";
            if (house.Foyer != null && foyerLamp < 1f) foyerLamp = house.Foyer.intensity;
            if (broke)
            {
                if (house.Foyer != null) house.Foyer.intensity = 700f;
                figure.PoseForEnding(new Vector3(4.4f, 0f, 5.55f), new Vector3(4.25f, 0f, 3.3f));
                FrameBreak(0f);
            }
            else
            {
                figure.ClearPose();
                FrameLeave(0f);
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = false;
        }

        void ResetGame()
        {
            hasKey = hasLever = hasChain = hasShard = hasHammer = glassBroken = false;
            figureHeard = false;
            won = false;
            doorAngle = 0f;
            house.Door.localRotation = Quaternion.identity;
            house.Hatch.SetActive(true);
            house.WoodsGate.SetActive(true);
            player.Battery = 100f;
            player.LightOn = true;
            player.Warp(new Vector3(4f, 0.08f, 6f), 90f);
            figure.ResetStalker();
            foreach (var pickup in Object.FindObjectsByType<Pickup>(FindObjectsSortMode.None))
                pickup.gameObject.SetActive(true);
            if (house.Shard != null) house.Shard.SetActive(false);
            if (house.BathGlass != null)
            {
                var pane = house.BathGlass.transform.Find("pane");
                if (pane != null) pane.gameObject.SetActive(true);
            }
            note.text = "";
        }

        void BuildVolume()
        {
            var go = new GameObject("Grade");
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var vignette = volume.profile.Add<Vignette>();
            vignette.intensity.Override(0.55f);
            vignette.smoothness.Override(0.4f);
            var grain = volume.profile.Add<FilmGrain>();
            grain.intensity.Override(0.1f);
            grain.type.Override(FilmGrainLookup.Medium1);
            var color = volume.profile.Add<ColorAdjustments>();
            color.postExposure.Override(-0.85f);
            color.contrast.Override(18f);
            color.saturation.Override(-22f);
            color.colorFilter.Override(new Color(1f, 0.9f, 0.82f));
        }

        void BuildAudio()
        {
            const int rate = 22050;
            var clip = AudioClip.Create("drone", rate * 2, 1, rate, false);
            var data = new float[rate * 2];
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)rate;
                data[i] = Mathf.Sin(t * 42f * Mathf.PI * 2f) * 0.25f + Mathf.Sin(t * 45f * Mathf.PI * 2f) * 0.15f;
            }
            clip.SetData(data, 0);
            drone = gameObject.AddComponent<AudioSource>();
            drone.clip = clip;
            drone.loop = true;
            drone.volume = 0.12f;
            drone.spatialBlend = 0f;

            blip = AudioClip.Create("blip", 4000, 1, rate, false);
            var ping = new float[4000];
            for (int i = 0; i < ping.Length; i++)
            {
                float env = 1f - i / (float)ping.Length;
                ping[i] = Mathf.Sin(i / (float)rate * 70f * Mathf.PI * 2f) * env * 0.4f;
            }
            blip.SetData(ping, 0);
            scream = AudioClip.Create("scream", rate / 2, 1, rate, false);
            var yell = new float[rate / 2];
            for (int i = 0; i < yell.Length; i++)
            {
                float u = i / (float)yell.Length;
                float env = u < 0.08f ? u / 0.08f : 1f - u;
                float tone = Mathf.Sin(i / (float)rate * Mathf.Lerp(180f, 70f, u) * Mathf.PI * 2f);
                yell[i] = (tone * 0.55f + (Random.value * 2f - 1f) * 0.35f) * env;
            }
            scream.SetData(yell, 0);
            step = Noise("step", rate, 0.07f, 90f, 0.5f);
            stepHard = Noise("stepHard", rate, 0.06f, 160f, 0.62f);
            stepSoft = Noise("stepSoft", rate, 0.08f, 55f, 0.28f);
            stepDirt = Noise("stepDirt", rate, 0.09f, 70f, 0.22f);
            creak = Tone("creak", rate, 0.42f, 140f, 70f);
            glass = Noise("glass", rate, 0.28f, 1400f, 0.15f);
            presence = Tone("presence", rate, 0.7f, 92f, 48f);
            stings = gameObject.AddComponent<AudioSource>();
            stings.playOnAwake = false;
            stings.spatialBlend = 0f;
        }

        void TickSteps()
        {
            if (player == null || !player.Moving || stings == null)
            {
                stepTimer = 0f;
                return;
            }
            stepTimer -= Time.deltaTime;
            if (stepTimer > 0f) return;
            var ground = player.Ground;
            float pace = player.Running ? 0.34f : 0.5f;
            float volume = player.Running ? 0.42f : 0.28f;
            var clip = step;
            if (ground == "carpet" || ground == "fabric")
            {
                pace *= 1.04f;
                volume *= 0.62f;
                clip = stepSoft;
            }
            else if (ground == "concrete" || ground == "tile" || ground == "metal")
            {
                pace *= 0.96f;
                volume *= 1.08f;
                clip = stepHard;
            }
            else if (ground == "dirt" || ground == "thicket" || ground == "bark")
            {
                volume *= 0.84f;
                clip = stepDirt;
            }
            stepTimer = pace;
            Sting(clip, volume);
        }

        void TickFigureSound()
        {
            if (figure == null) return;
            bool seen = figure.Visible;
            if (seen && !figureHeard) Sting(presence, 0.5f);
            figureHeard = seen;
        }

        void Sting(AudioClip clip, float volume)
        {
            if (stings != null && clip != null) stings.PlayOneShot(clip, volume);
        }

        static AudioClip Tone(string name, int rate, float seconds, float fromHz, float toHz)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(rate * seconds));
            var clip = AudioClip.Create(name, n, 1, rate, false);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n;
                float env = Mathf.Sin(u * Mathf.PI);
                float hz = Mathf.Lerp(fromHz, toHz, u);
                data[i] = Mathf.Sin(i / (float)rate * hz * Mathf.PI * 2f) * env * 0.45f;
            }
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip Noise(string name, int rate, float seconds, float hz, float toneMix)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(rate * seconds));
            var clip = AudioClip.Create(name, n, 1, rate, false);
            var data = new float[n];
            var rng = new System.Random(name.GetHashCode());
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n;
                float env = (1f - u) * (1f - u);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                float tone = Mathf.Sin(i / (float)rate * hz * Mathf.PI * 2f);
                data[i] = (noise * (1f - toneMix) + tone * toneMix) * env * 0.55f;
            }
            clip.SetData(data, 0);
            return clip;
        }

        void BuildUi()
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();

            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            menu = Panel(canvasGo.transform, new Color(0f, 0f, 0f, 0.12f));
            menuDim = menu.GetComponent<Image>();
            titleScrim = Plate(menu.transform, new Vector2(500f, 900f), Vector2.zero, new Color(0f, 0f, 0f, 0.5f));
            var scrimRect = titleScrim.GetComponent<RectTransform>();
            scrimRect.anchorMin = new Vector2(0f, 0f);
            scrimRect.anchorMax = new Vector2(0f, 1f);
            scrimRect.pivot = new Vector2(0f, 0.5f);
            scrimRect.sizeDelta = new Vector2(500f, 0f);
            scrimRect.anchoredPosition = Vector2.zero;
            menuKicker = Label(menu.transform, "хоррор от первого лица", 18, new Vector2(0f, 180f), new Color(0.55f, 0.45f, 0.4f));
            menuTitle = Label(menu.transform, "ФИГУРА", 72, new Vector2(0f, 100f), new Color(0.9f, 0.84f, 0.74f));
            menuLead = Label(menu.transform, "", 22, new Vector2(0f, 20f), new Color(0.8f, 0.72f, 0.64f));
            menuLead.rectTransform.sizeDelta = new Vector2(760f, 80f);
            var play = Button(menu.transform, "Играть", new Vector2(0f, -80f), OnPlay);
            playLabel = play.GetComponentInChildren<Text>();
            playRect = play.GetComponent<RectTransform>();
            var settingsButton = Button(menu.transform, "Настройки", new Vector2(0f, -152f), OpenSettings);
            settingsRect = settingsButton.GetComponent<RectTransform>();
            homeButton = Button(menu.transform, "В главное меню", new Vector2(0f, -224f), ToMainMenu);
            homeButton.SetActive(false);
            quitButton = Button(menu.transform, "Выйти", new Vector2(56f, -154f), QuitGame);

            settings = Panel(canvasGo.transform, new Color(0f, 0f, 0f, 0.72f));
            Label(settings.transform, "настройки", 18, new Vector2(0f, 220f), new Color(0.55f, 0.45f, 0.4f));
            Label(settings.transform, "Чувствительность мыши", 28, new Vector2(0f, 150f), new Color(0.9f, 0.84f, 0.74f));
            lookSlider = MakeSlider(settings.transform, new Vector2(0f, 90f));
            lookSlider.minValue = 0.25f;
            lookSlider.maxValue = 2.5f;
            lookSlider.value = player.LookScale;
            lookSlider.onValueChanged.AddListener(OnLookChanged);
            lookValue = Label(settings.transform, LookLabel(player.LookScale), 22, new Vector2(0f, 40f), new Color(0.8f, 0.72f, 0.64f));
            Label(settings.transform, "Громкость", 28, new Vector2(0f, -30f), new Color(0.9f, 0.84f, 0.74f));
            volumeSlider = MakeSlider(settings.transform, new Vector2(0f, -90f));
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = AudioListener.volume;
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            volumeValue = Label(settings.transform, LookLabel(AudioListener.volume), 22, new Vector2(0f, -140f), new Color(0.8f, 0.72f, 0.64f));
            Button(settings.transform, "Назад", new Vector2(0f, -220f), CloseSettings);
            settings.SetActive(false);

            prologuePanel = Panel(canvasGo.transform, new Color(0f, 0f, 0f, 0.55f));
            Plate(prologuePanel.transform, new Vector2(980f, 420f), new Vector2(0f, -16f), new Color(0.03f, 0.02f, 0.018f, 0.94f));
            Label(prologuePanel.transform, "пролог", 18, new Vector2(0f, 80f), new Color(0.55f, 0.45f, 0.4f));
            prologueText = Label(prologuePanel.transform, "", 26, new Vector2(0f, 10f), new Color(0.9f, 0.84f, 0.74f));
            prologueText.rectTransform.sizeDelta = new Vector2(820f, 120f);
            var next = Button(prologuePanel.transform, "Дальше", new Vector2(0f, -90f), OnPrologue);
            prologueNext = next.GetComponentInChildren<Text>();
            prologuePanel.SetActive(false);

            ending = Panel(canvasGo.transform, new Color(0f, 0f, 0f, 0.78f));
            endingKicker = Label(ending.transform, "конец плёнки", 18, new Vector2(0f, 140f), new Color(0.55f, 0.45f, 0.4f));
            endingTitle = Label(ending.transform, "Ты вышел", 64, new Vector2(0f, 60f), new Color(0.9f, 0.84f, 0.74f));
            endingLead = Label(ending.transform, "", 24, new Vector2(0f, -20f), new Color(0.8f, 0.72f, 0.64f));
            endingLead.rectTransform.sizeDelta = new Vector2(780f, 100f);
            Button(ending.transform, "Ещё раз", new Vector2(0f, -120f), Begin);
            ending.SetActive(false);

            hud = new GameObject("HUD");
            hud.transform.SetParent(canvasGo.transform, false);
            var hudRect = hud.AddComponent<RectTransform>();
            hudRect.anchorMin = Vector2.zero;
            hudRect.anchorMax = Vector2.one;
            hudRect.offsetMin = Vector2.zero;
            hudRect.offsetMax = Vector2.zero;
            var topBar = Plate(hud.transform, new Vector2(1600f, 120f), new Vector2(0f, 390f), new Color(0.02f, 0.015f, 0.012f, 0.9f));
            var topRect = topBar.GetComponent<RectTransform>();
            topRect.anchorMin = new Vector2(0f, 1f);
            topRect.anchorMax = new Vector2(1f, 1f);
            topRect.pivot = new Vector2(0.5f, 1f);
            topRect.sizeDelta = new Vector2(0f, 120f);
            topRect.anchoredPosition = Vector2.zero;
            objective = Label(hud.transform, "Рычаг от подвала лежит в кладовой.", 22, new Vector2(0f, 390f), new Color(0.86f, 0.8f, 0.7f));
            location = Label(hud.transform, "", 18, new Vector2(-560f, 390f), new Color(0.6f, 0.5f, 0.45f));
            battery = Label(hud.transform, "фонарик", 18, new Vector2(560f, 390f), new Color(0.7f, 0.75f, 0.55f));
            note = Label(hud.transform, "", 22, new Vector2(0f, -300f), new Color(0.9f, 0.86f, 0.75f));
            note.rectTransform.sizeDelta = new Vector2(900f, 80f);
            prompt = Label(hud.transform, "", 22, new Vector2(0f, -360f), new Color(0.95f, 0.9f, 0.8f));
            scareRoot = new GameObject("Scare");
            scareRoot.transform.SetParent(canvasGo.transform, false);
            var scareRect = scareRoot.AddComponent<RectTransform>();
            scareRect.anchorMin = Vector2.zero;
            scareRect.anchorMax = Vector2.one;
            scareRect.offsetMin = Vector2.zero;
            scareRect.offsetMax = Vector2.zero;
            scareFlash = scareRoot.AddComponent<Image>();
            scareFlash.color = new Color(0.92f, 0.86f, 0.8f, 0f);
            scareFlash.raycastTarget = false;
            var faceGo = new GameObject("ScareFace");
            faceGo.transform.SetParent(scareRoot.transform, false);
            var faceRect = faceGo.AddComponent<RectTransform>();
            faceRect.sizeDelta = new Vector2(820f, 820f);
            var raw = faceGo.AddComponent<RawImage>();
            raw.texture = figure.FaceTex;
            raw.color = Color.white;
            raw.raycastTarget = false;
            scareRoot.SetActive(false);

            var cross = Label(hud.transform, "+", 28, Vector2.zero, new Color(1f, 1f, 1f, 0.8f));
            cross.alignment = TextAnchor.MiddleCenter;
            hud.SetActive(false);

            skipRoot = new GameObject("Skip");
            skipRoot.transform.SetParent(canvasGo.transform, false);
            var skipRect = skipRoot.AddComponent<RectTransform>();
            skipRect.anchorMin = new Vector2(0.5f, 0f);
            skipRect.anchorMax = new Vector2(0.5f, 0f);
            skipRect.pivot = new Vector2(0.5f, 0f);
            skipRect.anchoredPosition = new Vector2(0f, 36f);
            skipRect.sizeDelta = new Vector2(860f, 130f);
            cutsceneLine = Label(skipRoot.transform, "", 22, new Vector2(0f, 72f), new Color(0.9f, 0.84f, 0.74f));
            cutsceneLine.rectTransform.sizeDelta = new Vector2(820f, 64f);
            var hint = Label(skipRoot.transform, "Удерживайте E 3 секунды, чтобы пропустить", 20, new Vector2(0f, 22f), new Color(0.78f, 0.72f, 0.66f));
            hint.rectTransform.sizeDelta = new Vector2(700f, 36f);
            var track = Plate(skipRoot.transform, new Vector2(420f, 8f), new Vector2(0f, 4f), new Color(0.12f, 0.08f, 0.07f, 0.95f));
            var fill = Plate(track.transform, new Vector2(0f, 8f), Vector2.zero, new Color(0.72f, 0.42f, 0.26f, 1f));
            var fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(0f, 1f);
            fillRect.pivot = new Vector2(0f, 0.5f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            skipFill = fill.GetComponent<Image>();
            skipRoot.SetActive(false);
        }

        void OpenSettings()
        {
            menu.SetActive(false);
            settings.SetActive(true);
            lookSlider.SetValueWithoutNotify(player.LookScale);
            lookValue.text = LookLabel(player.LookScale);
            volumeSlider.SetValueWithoutNotify(AudioListener.volume);
            volumeValue.text = LookLabel(AudioListener.volume);
        }

        void CloseSettings()
        {
            settings.SetActive(false);
            ShowMenu(started && !won);
        }

        void OnLookChanged(float value)
        {
            player.LookScale = value;
            lookValue.text = LookLabel(value);
            PlayerPrefs.SetFloat("figura.look", value);
        }

        void OnVolumeChanged(float value)
        {
            AudioListener.volume = value;
            volumeValue.text = LookLabel(value);
            PlayerPrefs.SetFloat("figura.volume", value);
        }

        static string LookLabel(float value)
        {
            return Mathf.RoundToInt(value * 100f) + "%";
        }

        GameObject Panel(Transform parent, Color color)
        {
            var go = new GameObject("panel");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var image = go.AddComponent<Image>();
            image.color = color;
            return go;
        }

        GameObject Plate(Transform parent, Vector2 size, Vector2 pos, Color color)
        {
            var go = new GameObject("plate");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchoredPosition = pos;
            var image = go.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return go;
        }

        Slider MakeSlider(Transform parent, Vector2 pos)
        {
            var go = new GameObject("slider");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(460f, 22f);
            rect.anchoredPosition = pos;
            var track = go.AddComponent<Image>();
            track.color = new Color(0.1f, 0.07f, 0.06f, 1f);

            var fill = new GameObject("fill");
            fill.transform.SetParent(go.transform, false);
            var fillRect = fill.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(3f, 3f);
            fillRect.offsetMax = new Vector2(-3f, -3f);
            var fillImage = fill.AddComponent<Image>();
            fillImage.color = new Color(0.62f, 0.38f, 0.24f, 1f);

            var slider = go.AddComponent<Slider>();
            slider.fillRect = fillRect;
            slider.targetGraphic = track;
            slider.direction = Slider.Direction.LeftToRight;
            return slider;
        }

        Text Label(Transform parent, string value, int size, Vector2 pos, Color color)
        {
            var go = new GameObject("text");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(900f, 60f);
            rect.anchoredPosition = pos;
            var text = go.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            text.text = value;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        GameObject Button(Transform parent, string value, Vector2 pos, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(value);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(280f, 56f);
            rect.anchoredPosition = pos;
            var image = go.AddComponent<Image>();
            image.color = new Color(0.12f, 0.07f, 0.06f, 0.95f);
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);
            var text = Label(go.transform, value, 22, Vector2.zero, new Color(0.93f, 0.86f, 0.75f));
            text.rectTransform.sizeDelta = rect.sizeDelta;
            return go;
        }
    }
}
