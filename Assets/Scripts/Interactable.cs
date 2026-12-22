using System;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private string promptRu = "[E] Взаимодействовать";
    [SerializeField] private string promptEn = "[E] Interact";

    public bool CanInteract = true;
    public string PromptText => Loc.T(promptRu, promptEn);
    public event Action OnInteract;

    public void SetPrompt(string ru, string en)
    {
        promptRu = ru;
        promptEn = en;
    }

    public void Interact()
    {
        if (CanInteract)
        {
            OnInteract?.Invoke();
        }
    }
}
