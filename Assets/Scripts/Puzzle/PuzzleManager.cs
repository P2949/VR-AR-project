using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class PuzzleManager : MonoBehaviour, IPuzzle
{
    [Header("Puzzle Configuration")]
    [SerializeField]
    private PuzzleButton[] correctSequence;

    [SerializeField]
    private PuzzleButton[] availableButtons;

    [SerializeField, Min(0f)]
    private float rejectionDuration = 1.2f;

    [Header("Status Display")]
    [SerializeField]
    private PuzzleStatusDisplay statusDisplay;

    [SerializeField]
    private Color neutralColor = Color.white;

    [SerializeField]
    private Color acceptedColor = new Color(0.4f, 1f, 0.6f);

    [SerializeField]
    private Color rejectedColor = new Color(1f, 0.35f, 0.35f);

    public bool IsSolved { get; private set; }

    public bool IsAvailable { get; private set; }

    public event Action<IPuzzle> Solved;

    private readonly List<PuzzleButton> enteredSequence = new();

    private float rejectionEndTime = -1f;

    private int RequiredInputs => correctSequence == null ? 0 : correctSequence.Length;

    private bool IsPlaying =>
        GameManager.Instance != null && GameManager.Instance.State == GameState.Playing;

    private void Update()
    {
        if (!IsPlaying || !IsAvailable || IsSolved || rejectionEndTime < 0f)
        {
            return;
        }

        if (Time.time >= rejectionEndTime)
        {
            ResetAttempt();
        }
    }

    public void SetAvailable(bool available)
    {
        if (!available)
        {
            IsAvailable = false;

            if (!IsSolved)
            {
                enteredSequence.Clear();
                rejectionEndTime = -1f;

                ShowStatus("AUTHORIZATION OFFLINE", neutralColor);
            }

            return;
        }

        if (IsAvailable)
            return;

        if (!ValidateConfiguration())
        {
            IsAvailable = false;

            ShowStatus("SYSTEM ERROR", rejectedColor);

            return;
        }

        IsAvailable = true;

        if (IsSolved)
        {
            ShowStatus("AUTHORIZATION ACCEPTED", acceptedColor);
        }
        else
        {
            ResetAttempt();
        }
    }

    public bool PressButton(PuzzleButton button)
    {
        if (
            !IsPlaying
            || !isActiveAndEnabled
            || !IsAvailable
            || IsSolved
            || button == null
            || rejectionEndTime >= 0f
        )
        {
            return false;
        }

        if (Array.IndexOf(availableButtons, button) < 0)
            return false;

        enteredSequence.Add(button);

        Debug.Log(
            $"Authorization input registered: " + $"{enteredSequence.Count}/{RequiredInputs}."
        );

        ShowStatus("ENTER AUTHORIZATION SEQUENCE", neutralColor);

        if (enteredSequence.Count == RequiredInputs)
        {
            EvaluateSequence();
        }

        return true;
    }

    private void EvaluateSequence()
    {
        for (int i = 0; i < correctSequence.Length; i++)
        {
            if (enteredSequence[i] != correctSequence[i])
            {
                RejectSequence();

                return;
            }
        }

        SolvePuzzle();
    }

    private void RejectSequence()
    {
        rejectionEndTime = Time.time + rejectionDuration;

        ShowStatus("AUTHORIZATION REJECTED", rejectedColor);

        Debug.Log("Authorization sequence rejected.");
    }

    private void ResetAttempt()
    {
        enteredSequence.Clear();

        rejectionEndTime = -1f;

        ShowStatus("ENTER AUTHORIZATION SEQUENCE", neutralColor);

        Debug.Log("Authorization input buffer cleared.");
    }

    private void SolvePuzzle()
    {
        if (IsSolved)
            return;

        IsSolved = true;

        ShowStatus("AUTHORIZATION ACCEPTED", acceptedColor);

        Debug.Log("Puzzle solved.");

        Solved?.Invoke(this);
    }

    private void ShowStatus(string message, Color color)
    {
        if (statusDisplay == null)
            return;

        statusDisplay.ShowStatus(message, enteredSequence.Count, RequiredInputs, color);
    }

    private bool ValidateConfiguration()
    {
        if (correctSequence == null || correctSequence.Length == 0)
        {
            Debug.LogError("Authorization puzzle has no sequence configured.", this);

            return false;
        }

        if (availableButtons == null || availableButtons.Length == 0)
        {
            Debug.LogError("Authorization puzzle has no available buttons.", this);

            return false;
        }

        var uniqueButtons = new HashSet<PuzzleButton>();

        foreach (PuzzleButton button in availableButtons)
        {
            if (button == null || button.Owner != this || !uniqueButtons.Add(button))
            {
                Debug.LogError(
                    "Authorization puzzle contains an invalid " + "or duplicated available button.",
                    this
                );

                return false;
            }
        }

        foreach (PuzzleButton button in correctSequence)
        {
            if (button == null || !uniqueButtons.Contains(button))
            {
                Debug.LogError("Authorization sequence contains an invalid button.", this);

                return false;
            }
        }

        if (statusDisplay == null || !statusDisplay.IsConfigured)
        {
            Debug.LogError("Authorization puzzle status display is incomplete.", this);

            return false;
        }

        return true;
    }
}
