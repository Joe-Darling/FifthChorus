using System.Collections;
using FifthChorus.Util;
using FifthChorus.Systems;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FifthChorus.UI
{
    public class FifthChorusMenu : MonoBehaviour
    {
        public static bool MenuVisible { get; private set; }

        private GameObject _canvas;
        private GameObject _panel;
        private Text _description;
        private Button _startBtn;

        private FifthChorusDifficulty? _selected;

        private void Awake()
        {
            CreateMenu();
            ToggleMenu(false);

            // Hide the menu after any scene load
            SceneManager.sceneLoaded += (_, __) => ToggleMenu(false);
        }

        private void Update()
        {
            var toggle = Plugin.PracticeMenuKey.Value;
            if (toggle.IsDown() && GameManager.instance?.hero_ctrl != null)
            {
                ToggleMenu(!MenuVisible);
                if (MenuVisible)
                {
                    UIManager.instance.inputModule.allowMouseInput = true;
                }
            }

            if (MenuVisible)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        private void CreateMenu()
        {
            _canvas = new GameObject("BossPracticeCanvas");
            DontDestroyOnLoad(_canvas);
            var cv = _canvas.AddComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.AddComponent<CanvasScaler>();
            _canvas.AddComponent<GraphicRaycaster>();

            // Ensure EventSystem
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                DontDestroyOnLoad(es);
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            // Panel
            _panel = new GameObject("BossPracticePanel");
            _panel.transform.SetParent(_canvas.transform, false);
            var bg = _panel.AddComponent<Image>();
            bg.color = new Color(0f, 0f, 0f, 0.75f);
            var rt = _panel.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(480, 300);
            rt.anchoredPosition = Vector2.zero;
            _panel.transform.localScale = new Vector3(1.15f, 1.15f, 1f);

            // Title
            AddLabel(_panel.transform, "Fifth Chorus Config", 22, new Vector2(0, 110), TextAnchor.MiddleCenter);

            // Difficulty buttons row (4): Free Play, Easy, Medium, Hard
            var freeBtn = CreateButton(_panel.transform, "Free Play", new Vector2(-165, 50));
            var easyBtn = CreateButton(_panel.transform, "Easy", new Vector2(-55, 50));
            var medBtn = CreateButton(_panel.transform, "Normal", new Vector2(55, 50));
            var hardBtn = CreateButton(_panel.transform, "Hard", new Vector2(165, 50));

            freeBtn.onClick.AddListener(() => SelectDifficulty(FifthChorusDifficulty.FreePlay));
            easyBtn.onClick.AddListener(() => SelectDifficulty(FifthChorusDifficulty.Easy));
            medBtn.onClick.AddListener(() => SelectDifficulty(FifthChorusDifficulty.Normal));
            hardBtn.onClick.AddListener(() => SelectDifficulty(FifthChorusDifficulty.Hard));

            // Description box
            _description = AddMultiline(_panel.transform,
                "Select a difficulty to see details.\nThen press Start to begin.",
                16, new Vector2(0, -30), new Vector2(420, 110));

            // Start button
            _startBtn = CreateButton(_panel.transform, "Start", new Vector2(0, -90));
            // in CreateMenu, after _startBtn is created
            _startBtn.onClick.AddListener(() =>
            {
                if (!_selected.HasValue)
                    return;

                var mode = _selected.Value;
                ModLog.Info(typeof(FifthChorusMenu), $"Start button clicked, selected={mode}");

                StartCoroutine(StartSelected(mode));
            });

            _startBtn.interactable = false;

            // Close hint
            AddLabel(_panel.transform, $"Toggle: {Plugin.PracticeMenuKey.Value}", 12, new Vector2(0, -125), TextAnchor.MiddleCenter);
        }

        private void SelectDifficulty(FifthChorusDifficulty diff)
        {
            _selected = diff;
            _description.text = DifficultyDescription(diff);
            _startBtn.interactable = true;
        }

        private IEnumerator StartSelected(FifthChorusDifficulty diff)
        {
            ToggleMenu(false);
            ModLog.Info(typeof(FifthChorusMenu), $"Start selected. Beginning bossfight: {diff}");
            yield return FifthChorusDifficultyConfig.TeleportToFourthChorus(diff);
        }


        private void ToggleMenu(bool visible)
        {
            MenuVisible = visible;
            if (_panel != null) _panel.SetActive(visible);
            if (_canvas != null) _canvas.SetActive(visible);

            if (!visible)
            {
                _selected = null;
                if (_description != null)
                    _description.text = "Select a difficulty to see details.\nThen press Start to begin.";
                if (_startBtn != null)
                    _startBtn.interactable = false;
            }
        }

        private static Button CreateButton(Transform parent, string text, Vector2 pos)
        {
            var go = new GameObject($"{text}Button");
            go.transform.SetParent(parent, false);

            var img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);

            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(110, 40);
            rt.anchoredPosition = pos;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);

            var btn = go.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = img.color;
            colors.highlightedColor = new Color(0.4f, 0.4f, 0.4f, 0.95f);
            colors.pressedColor = new Color(0.12f, 0.12f, 0.12f, 1f);
            btn.colors = colors;

            var labelGo = new GameObject("Text");
            labelGo.transform.SetParent(go.transform, false);
            var t = labelGo.AddComponent<Text>();
            t.text = text;
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;

            var tr = labelGo.GetComponent<RectTransform>();
            tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one;
            tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;

            return btn;
        }

        private static Text AddLabel(Transform parent, string text, int fontSize, Vector2 pos, TextAnchor align)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = fontSize;
            t.alignment = align;
            t.color = Color.white;

            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(440, 30);
            rt.anchoredPosition = pos;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);

            return t;
        }

        private static Text AddMultiline(Transform parent, string text, int fontSize, Vector2 pos, Vector2 size)
        {
            var go = new GameObject("Description");
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = fontSize;
            t.alignment = TextAnchor.UpperLeft;
            t.color = Color.white;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;

            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);

            return t;
        }

        private static string DifficultyDescription(FifthChorusDifficulty d)
        {
            switch (d)
            {
                case FifthChorusDifficulty.FreePlay:
                    return "Free Play:\n• Use your current save’s gear, tools, masks, and silk.\n• No changes applied.";
                case FifthChorusDifficulty.Easy:
                    return "Easy:\n• 7 masks, 9 silk\n• No upgrades";
                case FifthChorusDifficulty.Normal:
                    return "Normal:\n• 6 masks, 9 silk\n• No upgrades, no extra silk skills";
                case FifthChorusDifficulty.Hard:
                    return "Hard:\n• 5 masks, 9 silk\n• No tools, no upgrades, no extra silk skills";
                default:
                    return "";
            }
        }
    }
}
