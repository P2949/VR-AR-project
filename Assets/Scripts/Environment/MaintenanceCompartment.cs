using System;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider), typeof(InteractionPrompt))]
public class MaintenanceCompartment : MonoBehaviour, IInteractable
{
    public enum CompartmentState
    {
        Locked,
        Unlocked,
        Opening,
        Opened,
        Closing
    }

    [Header("Compartment Geometry")]
    [SerializeField]
    private Transform doorHinge;

    [SerializeField]
    private GameObject compartmentContents;

    [Header("Opening Animation")]
    [SerializeField]
    private float openingAngle = -110f;

    [SerializeField, Min(1f)]
    private float openingSpeed = 180f;

    [Header("Status Feedback")]
    [SerializeField]
    private TMP_Text statusText;

    [SerializeField]
    private Color lockedColor = new Color(1f, 0.35f, 0.35f);

    [SerializeField]
    private Color unlockedColor = new Color(0.4f, 1f, 0.6f);

    [SerializeField]
    private Color openingColor = new Color(1f, 0.8f, 0.3f);

    [SerializeField, Min(0f)]
    private float denialDuration = 1.2f;

    [Header("Audio")]
    [SerializeField]
    private AudioSource interactionAudio;

    [SerializeField]
    private AudioClip lockedClip;

    [SerializeField]
    private AudioClip openingClip;

    public CompartmentState State { get; private set; }

    public bool IsOpened => State == CompartmentState.Opened;

    public bool HasBeenOpened { get; private set; }

    public event Action Opened;

    private Quaternion closedRotation;
    private Quaternion openedRotation;

    private InteractionPrompt interactionPrompt;

    private bool configured;
    private float denialEndTime = -1f;

    private bool IsPlaying =>
        GameManager.Instance != null &&
        GameManager.Instance.State == GameState.Playing;

    private void Awake()
    {
        interactionPrompt = GetComponent<InteractionPrompt>();

        if (compartmentContents != null)
        {
            compartmentContents.SetActive(false);
        }

        configured = ValidateConfiguration();

        if (!configured)
            return;

        closedRotation = doorHinge.localRotation;

        openedRotation = closedRotation *
            Quaternion.Euler(0f, openingAngle, 0f);

        SetState(CompartmentState.Locked);
    }

    private void Update()
    {
        if (!configured)
            return;

        if (!IsPlaying)
        {
            if (interactionAudio != null &&
                interactionAudio.isPlaying)
            {
                interactionAudio.Stop();
            }

            return;
        }

        if (State == CompartmentState.Locked &&
            denialEndTime >= 0f)
        {
            if (Time.time >= denialEndTime)
            {
                denialEndTime = -1f;
                RefreshFeedback();
            }
        }

        if (State == CompartmentState.Opening)
        {
            UpdateOpening();
        }
        else if (State == CompartmentState.Closing)
        {
            UpdateClosing();
        }
    }

    public void Unlock()
    {
        if (!configured ||
            !isActiveAndEnabled ||
            State != CompartmentState.Locked)
        {
            return;
        }

        denialEndTime = -1f;

        SetState(CompartmentState.Unlocked);

        Debug.Log("Maintenance compartment unlocked.");
    }

    public void Interact()
    {
        if (!configured || !IsPlaying || !isActiveAndEnabled)
            return;

        switch (State)
        {
            case CompartmentState.Locked:
                RejectInteraction();
                break;

            case CompartmentState.Unlocked:
                BeginOpening();
                break;

            case CompartmentState.Opened:
                BeginClosing();
                break;

            case CompartmentState.Opening:
                BeginClosing();
                break;

            case CompartmentState.Closing:
                BeginOpening();
                break;
        }
    }

    private void RejectInteraction()
    {
        if (denialEndTime >= 0f)
            return;

        denialEndTime = Time.time + denialDuration;

        SetStatus("ACCESS DENIED", lockedColor);

        PlayClip(lockedClip);

        Debug.Log("Maintenance compartment is locked.");
    }

    private void BeginOpening()
    {
        SetState(CompartmentState.Opening);

        PlayClip(openingClip);

        Debug.Log("Maintenance compartment opening.");
    }

    private void UpdateOpening()
    {
        doorHinge.localRotation = Quaternion.RotateTowards(
            doorHinge.localRotation,
            openedRotation,
            openingSpeed * Time.deltaTime
        );

        if (Quaternion.Angle(
            doorHinge.localRotation,
            openedRotation) > 0.1f)
        {
            return;
        }

        doorHinge.localRotation = openedRotation;

        compartmentContents.SetActive(true);

        HasBeenOpened = true;

        Physics.SyncTransforms();

        SetState(CompartmentState.Opened);

        Debug.Log("Maintenance compartment opened.");

        Opened?.Invoke();
    }

    private void BeginClosing()
    {
        SetState(CompartmentState.Closing);

        PlayClip(openingClip);

        Debug.Log("Maintenance compartment closing.");
    }

    private void UpdateClosing()
    {
        doorHinge.localRotation = Quaternion.RotateTowards(
            doorHinge.localRotation,
            closedRotation,
            openingSpeed * Time.deltaTime
        );

        if (Quaternion.Angle(
            doorHinge.localRotation,
            closedRotation) > 0.1f)
        {
            return;
        }

        doorHinge.localRotation = closedRotation;

        Physics.SyncTransforms();

        SetState(CompartmentState.Unlocked);

        Debug.Log("Maintenance compartment closed.");
    }

    private void SetState(CompartmentState newState)
    {
        State = newState;

        RefreshFeedback();
    }

    private void RefreshFeedback()
    {
        switch (State)
        {
            case CompartmentState.Locked:
                interactionPrompt.SetPrompt(
                    "Maintenance compartment locked"
                );

                SetStatus("LOCKED", lockedColor);
                break;

            case CompartmentState.Unlocked:
                interactionPrompt.SetPrompt(
                    "Open maintenance compartment"
                );

                SetStatus("UNLOCKED", unlockedColor);
                break;

            case CompartmentState.Opening:
                interactionPrompt.SetPrompt(
                    "Close maintenance compartment"
                );

                SetStatus("OPENING", openingColor);
                break;

            case CompartmentState.Opened:
                interactionPrompt.SetPrompt(
                    "Close maintenance compartment"
                );

                SetStatus("OPEN", unlockedColor);
                break;

            case CompartmentState.Closing:
                interactionPrompt.SetPrompt(
                    "Open maintenance compartment"
                );

                SetStatus("CLOSING", openingColor);
                break;
        }
    }

    private void SetStatus(string message, Color color)
    {
        statusText.text = $"MAINTENANCE\n{message}";
        statusText.color = color;
    }

    private void PlayClip(AudioClip clip)
    {
        if (interactionAudio != null && clip != null)
        {
            interactionAudio.PlayOneShot(clip);
        }
    }

    private bool ValidateConfiguration()
    {
        if (
            doorHinge == null
            || compartmentContents == null
            || statusText == null
            || interactionPrompt == null
        )
        {
            Debug.LogError(
                "Maintenance compartment references are incomplete.",
                this
            );

            return false;
        }

        if (
            transform.parent != doorHinge
            || transform.IsChildOf(compartmentContents.transform)
            || compartmentContents.transform.IsChildOf(doorHinge)
        )
        {
            Debug.LogError(
                "Maintenance compartment hierarchy is invalid.",
                this
            );

            return false;
        }

        return true;
    }

    private void OnDisable()
    {
        if (interactionAudio != null)
        {
            interactionAudio.Stop();
        }
    }
}