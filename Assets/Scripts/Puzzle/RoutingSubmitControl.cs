using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider), typeof(InteractionPrompt))]
public class RoutingSubmitControl : MonoBehaviour, IInteractable
{
    [SerializeField]
    private EmergencyReleasePuzzle owner;

    [SerializeField]
    private AudioSource interactionAudio;

    [SerializeField]
    private AudioClip interactionClip;

    public EmergencyReleasePuzzle Owner => owner;
    public bool IsConfigured =>
        GetComponent<BoxCollider>() != null && GetComponent<InteractionPrompt>() != null;
    private InteractionPrompt interactionPrompt;

    private void Awake()
    {
        RefreshPrompt();
    }

    public void Interact()
    {
        if (owner == null || !owner.Submit(this))
            return;
        if (interactionAudio != null && interactionClip != null)
            interactionAudio.PlayOneShot(interactionClip);
    }

    public void RefreshPrompt()
    {
        if (interactionPrompt == null)
            interactionPrompt = GetComponent<InteractionPrompt>();
        if (interactionPrompt != null)
            interactionPrompt.SetPrompt(
                owner == null ? "Emergency release offline" : owner.SubmitPrompt
            );
    }
}
