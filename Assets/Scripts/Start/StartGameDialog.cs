using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SheepSheepBurger.Start
{
    internal sealed class StartGameDialog
    {
        private static readonly Color32 Ink = new Color32(66, 41, 30, 255);
        private static readonly Color32 Cream = new Color32(255, 243, 211, 255);
        private static readonly Color32 Orange = new Color32(255, 171, 67, 255);
        private static readonly Color32 Sand = new Color32(242, 213, 166, 255);

        private readonly Button start;
        private readonly TMP_FontAsset font;
        private readonly RectTransform overlay;
        private readonly RectTransform choices;
        private readonly RectTransform confirmation;
        private readonly RectTransform error;
        private readonly Button resume;
        private readonly Button back;
        private readonly Button dismiss;

        public bool IsOpen => overlay.gameObject.activeSelf;

        public StartGameDialog(Button start, TMP_FontAsset font, UnityAction onResume, UnityAction onRestart)
        {
            this.start = start;
            this.font = font;
            overlay = Box(start.GetComponentInParent<Canvas>().rootCanvas.transform, "StartDialog",
                Vector2.zero, Vector2.zero, new Color32(32, 20, 14, 175));
            overlay.anchorMin = Vector2.zero;
            overlay.anchorMax = Vector2.one;

            choices = Panel("Choices", 470);
            Label(choices, "게임 시작", 154, 46, Ink);
            resume = ActionButton(choices, "이어하기", 42, Orange, onResume);
            ActionButton(choices, "처음부터 시작", -57, Sand, () => Show(confirmation, back));
            ActionButton(choices, "취소", -156, Cream, Close);

            confirmation = Panel("ConfirmRestart", 390);
            Label(confirmation, "처음부터 시작하시겠습니까?", 114, 40, Ink);
            Label(confirmation, "저장된 진행 상황이 모두 삭제됩니다.", 27, 31, Ink);
            back = ActionButton(confirmation, "취소", -94, Sand, ShowChoices, -146);
            ActionButton(confirmation, "처음부터 시작", -94, new Color32(166, 55, 37, 255),
                onRestart, 146, Color.white);

            error = Panel("SaveError", 350);
            Label(error, "저장할 수 없습니다", 99, 40, Ink);
            Label(error, "저장 공간과 폴더 권한을 확인해 주세요.", 20, 30, Ink);
            dismiss = ActionButton(error, "돌아가기", -83, Sand, ShowChoices);
            overlay.gameObject.SetActive(false);
        }

        public void ShowChoices(int day)
        {
            resume.GetComponentInChildren<TMP_Text>(true).text = $"이어하기  ({day}일 차)";
            ShowChoices();
        }

        private void ShowChoices() => Show(choices, resume);
        public void ShowSaveError() => Show(error, dismiss);

        private void Show(RectTransform view, Button focus)
        {
            start.interactable = false;
            choices.gameObject.SetActive(view == choices);
            confirmation.gameObject.SetActive(view == confirmation);
            error.gameObject.SetActive(view == error);
            overlay.gameObject.SetActive(true);
            focus.Select();
        }

        public void Close()
        {
            overlay.gameObject.SetActive(false);
            start.interactable = true;
            start.Select();
        }

        private RectTransform Panel(string name, float height)
        {
            var panel = Box(overlay, name, new Vector2(700, height), Vector2.zero, Ink);
            Box(panel, "Paper", panel.sizeDelta - Vector2.one * 16, Vector2.zero, Cream);
            return panel;
        }

        private Button ActionButton(RectTransform parent, string caption, float y, Color fill,
            UnityAction action, float x = 0, Color? textColor = null)
        {
            var size = new Vector2(x == 0 ? 520 : 274, 82);
            var frame = Box(parent, caption, size, new Vector2(x, y), Ink);
            var face = Box(frame, "Face", size - Vector2.one * 8, Vector2.zero, fill);
            var button = frame.gameObject.AddComponent<Button>();
            button.targetGraphic = face.GetComponent<Image>();
            var colors = button.colors;
            colors.highlightedColor = colors.selectedColor = new Color(1f, .88f, .74f);
            colors.pressedColor = new Color(.82f, .71f, .62f);
            button.colors = colors;
            button.onClick.AddListener(action);
            Label(face, caption, 0, 33, textColor ?? Ink);
            return button;
        }

        private void Label(RectTransform parent, string caption, float y, int size, Color color)
        {
            var label = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            label.rectTransform.SetParent(parent, false);
            label.rectTransform.sizeDelta = new Vector2(parent.sizeDelta.x - 24, 70);
            label.rectTransform.anchoredPosition = new Vector2(0, y);
            label.font = font;
            label.fontSize = size;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = color;
            label.raycastTarget = false;
            label.text = caption;
        }

        private static RectTransform Box(Transform parent, string name, Vector2 size, Vector2 pos, Color color)
        {
            var image = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
            var rect = image.rectTransform;
            rect.SetParent(parent, false);
            rect.sizeDelta = size;
            rect.anchoredPosition = pos;
            image.color = color;
            return rect;
        }
    }
}
