using UnityEngine;
using UnityEngine.UI;

namespace IteraQuest
{
    public static class UiFactory
    {
        public static Font Font
        {
            get
            {
                Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                return font;
            }
        }

        public static Text Label(Transform parent, string name, Vector2 anchored, Vector2 size, int fontSize, TextAnchor anchor)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchored;
            rect.sizeDelta = size;
            Text text = go.AddComponent<Text>();
            text.font = Font;
            text.fontSize = fontSize;
            text.color = new Color(0.95f, 0.9f, 0.75f);
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        public static Image Panel(Transform parent, string name, Vector2 anchored, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchored;
            rect.sizeDelta = size;
            Image image = go.AddComponent<Image>();
            image.color = color;
            return image;
        }

        public static Button MakeButton(Transform parent, string name, string caption, Vector2 anchored, Vector2 size, UnityEngine.Events.UnityAction click)
        {
            Image image = Panel(parent, name, anchored, size, new Color(0.28f, 0.18f, 0.1f, 0.95f));
            Outline outline = image.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.72f, 0.58f, 0.32f);
            outline.effectDistance = new Vector2(2f, -2f);
            Text text = Label(image.transform, "Label", Vector2.zero, size, 18, TextAnchor.MiddleCenter);
            text.text = caption;
            text.color = new Color(1f, 0.93f, 0.75f);
            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(click);
            return button;
        }
    }
}
