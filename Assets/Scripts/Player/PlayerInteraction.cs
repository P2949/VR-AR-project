using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DefaultExecutionOrder(100)]
public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField]
    private Camera playerCamera;

    [SerializeField, Min(0.1f)]
    private float interactionDistance = 6f;

    [SerializeField]
    private InspectionController inspectionController;

    [Header("Focus Feedback")]
    [SerializeField]
    private Image focusReticle;

    [SerializeField]
    private TMP_Text interactionPromptText;

    [SerializeField]
    private Color neutralColor = Color.white;

    [SerializeField]
    private Color focusedColor = new Color(0.4f, 1f, 0.6f);

    [SerializeField, Min(1f)]
    private float neutralReticleSize = 8f;

    [SerializeField, Min(1f)]
    private float focusedReticleSize = 12f;

    [Header("Debugging")]
    [SerializeField]
    private bool logFocusChanges;

    public MonoBehaviour CurrentTarget { get; private set; }

    public float FocusDuration { get; private set; }

    private InteractionPrompt currentPrompt;

    public event Action<MonoBehaviour> FocusEntered;
    public event Action<MonoBehaviour> FocusExited;

    private bool IsPlaying =>
        GameManager.Instance == null || GameManager.Instance.State == GameState.Playing;

    private bool IsInspectionBlockingInput =>
        inspectionController != null && inspectionController.BlocksGameplayInput;

    private void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        UpdateFocusFeedback();
    }

    private void Update()
    {
        if (!IsPlaying || playerCamera == null || IsInspectionBlockingInput)
        {
            SetFocus(null);
            return;
        }

        UpdateFocus();

        if (!WasInteractionPressed())
            return;

        TryInteract();

        if (!IsPlaying || IsInspectionBlockingInput)
        {
            SetFocus(null);
        }
    }

    private void UpdateFocus()
    {
        MonoBehaviour target = FindTarget();

        if (!ReferenceEquals(CurrentTarget, target))
        {
            SetFocus(target);
        }
        else if (CurrentTarget != null)
        {
            FocusDuration += Time.deltaTime;
            RefreshInteractionPrompt();
        }
    }

    private MonoBehaviour FindTarget()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            return null;
        }

        MonoBehaviour target = hit.collider.GetComponent<IInteractable>() as MonoBehaviour;

        if (target == null || !target.isActiveAndEnabled)
        {
            return null;
        }

        return target;
    }

    private void SetFocus(MonoBehaviour target)
    {
        if (ReferenceEquals(CurrentTarget, target))
            return;

        MonoBehaviour previousTarget = CurrentTarget;

        CurrentTarget = target;
        currentPrompt = target != null ? target.GetComponent<InteractionPrompt>() : null;

        FocusDuration = 0f;

        UpdateFocusFeedback();

        if (!ReferenceEquals(previousTarget, null))
        {
            if (logFocusChanges && previousTarget != null)
            {
                Debug.Log($"Focus exited: {previousTarget.name}");
            }

            FocusExited?.Invoke(previousTarget);
        }

        if (CurrentTarget != null)
        {
            if (logFocusChanges)
            {
                Debug.Log($"Focus entered: {CurrentTarget.name}");
            }

            FocusEntered?.Invoke(CurrentTarget);
        }
    }

    private void UpdateFocusFeedback()
    {
        bool hasTarget = CurrentTarget != null;

        if (focusReticle != null)
        {
            focusReticle.color = hasTarget ? focusedColor : neutralColor;

            float size = hasTarget ? focusedReticleSize : neutralReticleSize;

            focusReticle.rectTransform.sizeDelta = new Vector2(size, size);
        }

        if (interactionPromptText == null)
            return;

        if (hasTarget)
        {
            RefreshInteractionPrompt();

            interactionPromptText.gameObject.SetActive(true);
        }
        else
        {
            interactionPromptText.text = string.Empty;
            interactionPromptText.gameObject.SetActive(false);
        }
    }

    private void RefreshInteractionPrompt()
    {
        if (interactionPromptText == null)
            return;

        string promptText = currentPrompt != null ? currentPrompt.Prompt : "Interact";

        if (interactionPromptText.text != promptText)
        {
            interactionPromptText.text = promptText;
        }
    }

    private bool WasInteractionPressed()
    {
        // Explicit Android/mobile touchscreen input.
        if (
            Touchscreen.current != null
            && Touchscreen.current.primaryTouch.press.wasPressedThisFrame
        )
        {
            return true;
        }

        // Desktop/editor testing.
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }

    private void TryInteract()
    {
        Debug.Log("Interaction press detected.");

        if (
            CurrentTarget == null
            || !CurrentTarget.isActiveAndEnabled
            || !(CurrentTarget is IInteractable interactable)
        )
        {
            Debug.Log("No interactable in focus.");
            return;
        }

        Debug.Log($"Interaction ray hit: {CurrentTarget.name}");

        interactable.Interact();
    }

    private void OnDisable()
    {
        SetFocus(null);
    }
}
