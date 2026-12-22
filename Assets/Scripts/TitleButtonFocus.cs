using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(Outline))]
public sealed class TitleButtonFocus : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
{
    private Button button;
    private TMP_Text label;
    private Outline outline;
    private Color normal;

    private void Awake()
    {
        button = GetComponent<Button>();
        label = GetComponentInChildren<TMP_Text>();
        outline = GetComponent<Outline>();
        normal = button.image.color;
    }

    public void OnPointerEnter(PointerEventData data)
    {
        if (button.IsInteractable()) button.Select();
    }

    public void OnSelect(BaseEventData data) => Highlight(true);
    public void OnDeselect(BaseEventData data) => Highlight(false);

    private void Highlight(bool active)
    {
        button.image.color = active ? new Color32(175, 175, 175, 255) : normal;
        button.image.rectTransform.sizeDelta = active ? new Vector2(364, 124) : new Vector2(364, 80);
        outline.enabled = active;
        label.fontSize = active ? 64 : 48;
    }
}
