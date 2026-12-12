using TMPro;
using UnityEngine;

public enum RoutingCircuit
{
    K1,
    K2,
    K3,
}

public enum RoutingSetting
{
    A,
    B,
    C,
}

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider), typeof(InteractionPrompt))]
public class RoutingSelector : MonoBehaviour, IInteractable
{
    [SerializeField]
    private EmergencyReleasePuzzle owner;

    [SerializeField]
    private RoutingCircuit circuit;

    [SerializeField]
    private Transform handle;

    [SerializeField]
    private TMP_Text settingText;

    [SerializeField, Min(1f)]
    private float rotationSpeed = 900f;

    [SerializeField]
    private AudioSource interactionAudio;

    [SerializeField]
    private AudioClip interactionClip;

    public EmergencyReleasePuzzle Owner => owner;
    public RoutingCircuit Circuit => circuit;
    public RoutingSetting CurrentSetting { get; private set; } = RoutingSetting.A;
    public bool IsConfigured =>
        handle != null
        && handle != transform
        && handle.IsChildOf(transform)
        && settingText != null
        && GetComponent<BoxCollider>() != null
        && GetComponent<InteractionPrompt>() != null
        && rotationSpeed > 0f;

    private InteractionPrompt interactionPrompt;
    private Quaternion targetRotation;
    private bool IsPlaying =>
        GameManager.Instance != null && GameManager.Instance.State == GameState.Playing;

    private void Awake()
    {
        interactionPrompt = GetComponent<InteractionPrompt>();
        CurrentSetting = RoutingSetting.A;
        RefreshVisuals(true);
        RefreshPrompt();
    }

    private void Update()
    {
        if (!IsPlaying || handle == null)
            return;
        handle.localRotation = Quaternion.RotateTowards(
            handle.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    public void Interact()
    {
        if (owner == null || !owner.CanAdjust(this))
            return;

        CurrentSetting = (RoutingSetting)(((int)CurrentSetting + 1) % 3);
        RefreshVisuals(false);
        RefreshPrompt();
        if (interactionAudio != null && interactionClip != null)
            interactionAudio.PlayOneShot(interactionClip);
        Debug.Log($"Routing {circuit} set to {CurrentSetting}.");
    }

    private void RefreshVisuals(bool immediate)
    {
        targetRotation = Quaternion.Euler(0f, 0f, 120f - 120f * (int)CurrentSetting);
        if (immediate && handle != null)
            handle.localRotation = targetRotation;
        if (settingText != null)
            settingText.text = $"SET: {CurrentSetting}";
    }

    public void RefreshPrompt()
    {
        if (interactionPrompt == null)
            interactionPrompt = GetComponent<InteractionPrompt>();
        if (interactionPrompt == null)
            return;

        if (owner != null && owner.IsSolved)
            interactionPrompt.SetPrompt($"{circuit}: {CurrentSetting} (locked)");
        else if (owner == null || !owner.IsAvailable)
            interactionPrompt.SetPrompt($"{circuit}: routing offline");
        else
            interactionPrompt.SetPrompt($"Rotate {circuit} (current: {CurrentSetting})");
    }
}
