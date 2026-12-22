using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class TitleButtonFocus : MonoBehaviour, IPointerEnterHandler
{
    private Button button;

    private void Awake() => button = GetComponent<Button>();

    public void OnPointerEnter(PointerEventData data)
    {
        if (button.IsInteractable()) button.Select();
    }
}
