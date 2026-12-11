using System;
using UnityEngine;

public class PuzzleManager : MonoBehaviour, IPuzzle
{
    [SerializeField]
    private PuzzleButton[] correctSequence;

    public bool IsSolved { get; private set; }

    public bool IsAvailable { get; private set; }

    public event Action<IPuzzle> Solved;

    private int progress;

    public void SetAvailable(bool available)
    {
        IsAvailable = available;
    }

    public void PressButton(PuzzleButton button)
    {
        if (!IsAvailable || IsSolved || button == null)
            return;

        if (correctSequence == null || correctSequence.Length == 0)
        {
            Debug.LogWarning("Puzzle has no correct sequence configured.");
            return;
        }

        PuzzleButton expectedButton = correctSequence[progress];

        if (button == expectedButton)
        {
            button.SetPressed(true);

            progress++;

            Debug.Log($"Correct button. Progress: {progress}/{correctSequence.Length}");

            if (progress >= correctSequence.Length)
            {
                SolvePuzzle();
            }

            return;
        }

        Debug.Log("Wrong button. Puzzle reset.");

        ResetPuzzle();
    }

    private void ResetPuzzle()
    {
        progress = 0;

        foreach (PuzzleButton button in correctSequence)
        {
            if (button != null)
            {
                button.SetPressed(false);
            }
        }
    }

    private void SolvePuzzle()
    {
        if (IsSolved)
            return;

        IsSolved = true;

        Debug.Log("Puzzle solved.");

        Solved?.Invoke(this);
    }
}
