using System;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class EmergencyReleasePuzzle : MonoBehaviour, IPuzzle
{
    [SerializeField]
    private RoutingSelector[] selectors;

    [SerializeField]
    private RoutingSubmitControl submitControl;

    [SerializeField]
    private TMP_Text statusText;

    [SerializeField, Min(0.1f)]
    private float rejectionDuration = 1.2f;

    [SerializeField]
    private Color neutralColor = Color.white;

    [SerializeField]
    private Color acceptedColor = new(0.4f, 1f, 0.6f);

    [SerializeField]
    private Color rejectedColor = new(1f, 0.35f, 0.35f);

    public bool IsSolved { get; private set; }
    public bool IsAvailable { get; private set; }
    public event Action<IPuzzle> Solved;

    private float rejectionEndTime = -1f;
    private bool IsPlaying =>
        GameManager.Instance != null && GameManager.Instance.State == GameState.Playing;
    private bool CanInteract => IsPlaying && isActiveAndEnabled && IsAvailable && !IsSolved;
    public bool CanSubmit => CanInteract && rejectionEndTime < 0f;
    public string SubmitPrompt =>
        IsSolved ? "Configuration accepted"
        : !IsAvailable ? "Emergency release offline"
        : rejectionEndTime >= 0f ? "Wait to resubmit"
        : "Submit routing configuration";

    private void Awake()
    {
        ShowOffline();
    }

    private void Update()
    {
        if (!CanInteract || rejectionEndTime < 0f || Time.time < rejectionEndTime)
            return;

        rejectionEndTime = -1f;
        ShowReady();
        submitControl.RefreshPrompt();
    }

    public void SetAvailable(bool available)
    {
        if (IsSolved)
            return;

        if (!available)
        {
            IsAvailable = false;
            rejectionEndTime = -1f;
            ShowOffline();
            RefreshPrompts();
            return;
        }

        if (IsAvailable)
            return;

        if (!ValidateConfiguration())
        {
            IsAvailable = false;
            SetStatus("SYSTEM ERROR", rejectedColor);
            RefreshPrompts();
            return;
        }

        IsAvailable = true;
        ShowReady();
        RefreshPrompts();
        Debug.Log("Emergency release routing available.");
    }

    public bool CanAdjust(RoutingSelector selector) =>
        CanInteract
        && selector != null
        && selector.isActiveAndEnabled
        && Array.IndexOf(selectors, selector) >= 0;

    public bool Submit(RoutingSubmitControl control)
    {
        if (
            !CanSubmit
            || control == null
            || control != submitControl
            || !control.isActiveAndEnabled
        )
            return false;

        if (
            !IsCorrectConfiguration(
                selectors[0].CurrentSetting,
                selectors[1].CurrentSetting,
                selectors[2].CurrentSetting
            )
        )
        {
            rejectionEndTime = Time.time + rejectionDuration;
            SetStatus("CONFIGURATION REJECTED\nADJUST AND RETRY", rejectedColor);
            submitControl.RefreshPrompt();
            Debug.Log("Emergency release configuration rejected.");
            return true;
        }

        IsSolved = true;
        SetStatus("CONFIGURATION ACCEPTED\nEXIT LOCK RELEASED", acceptedColor);
        RefreshPrompts();
        Debug.Log("Emergency release puzzle solved.");
        Solved?.Invoke(this);
        return true;
    }

    public static bool IsCorrectConfiguration(
        RoutingSetting k1,
        RoutingSetting k2,
        RoutingSetting k3
    ) => k1 == RoutingSetting.B && k2 == RoutingSetting.C && k3 == RoutingSetting.B;

    public void ShowAccessRequirements(bool authorized)
    {
        if (IsAvailable || IsSolved)
            return;

        if (authorized)
            SetStatus("AUTHORIZATION ACCEPTED\nOPEN MAINTENANCE COMPARTMENT", neutralColor);
        else
            ShowOffline();
    }
    public void ShowPowerRequired()
{
    if (IsAvailable || IsSolved)
        return;

    SetStatus(
        "POWER SUPPLY OFFLINE\nCONNECT ALL FOUR WIRES",
        neutralColor
    );
}
    private void ShowOffline() =>
        SetStatus("AUTHORIZATION REQUIRED\nOPEN MAINTENANCE COMPARTMENT", neutralColor);

    private void ShowReady() => SetStatus("CONFIGURE CIRCUITS\nSUBMIT WHEN READY", neutralColor);

    private void SetStatus(string message, Color color)
    {
        if (statusText == null)
            return;
        statusText.text = message;
        statusText.color = color;
    }

    private void RefreshPrompts()
    {
        if (selectors != null)
        {
            foreach (RoutingSelector selector in selectors)
            {
                if (selector != null)
                    selector.RefreshPrompt();
            }
        }
        if (submitControl != null)
            submitControl.RefreshPrompt();
    }

    private bool ValidateConfiguration()
    {
        if (
            statusText == null
            || submitControl == null
            || submitControl.Owner != this
            || !submitControl.IsConfigured
            || selectors == null
            || selectors.Length != 3
            || rejectionDuration <= 0f
        )
        {
            Debug.LogError("Emergency release puzzle references are incomplete.", this);
            return false;
        }
        for (int i = 0; i < selectors.Length; i++)
        {
            RoutingSelector selector = selectors[i];
            if (
                selector == null
                || selector.Owner != this
                || !selector.IsConfigured
                || selector.Circuit != (RoutingCircuit)i
            )
            {
                Debug.LogError(
                    "Emergency release selectors must be configured in K1, K2, K3 order, with distinct circuit IDs.",
                    this
                );
                return false;
            }
        }
        return true;
    }
}
