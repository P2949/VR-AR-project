using UnityEngine;

[DisallowMultipleComponent]
public class InteractionPrompt : MonoBehaviour
{
    [SerializeField]
    private string prompt = "Interact";

    public string Prompt => string.IsNullOrWhiteSpace(prompt) ? "Interact" : prompt;

    public void SetPrompt(string newPrompt)
    {
        prompt = newPrompt;
    }
}
