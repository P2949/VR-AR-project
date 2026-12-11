using UnityEngine;

[DisallowMultipleComponent]
public class RoomPuzzleCoordinator : MonoBehaviour
{
    [Header("Required Puzzles")]
    [SerializeField]
    private PuzzleManager authorizationPuzzle;

    [Header("Room Progression")]
    [SerializeField]
    private ExitDoor exitDoor;

    private bool exitUnlocked;

    private void OnEnable()
    {
        if (authorizationPuzzle == null || exitDoor == null)
        {
            Debug.LogError("RoomPuzzleCoordinator references are incomplete.", this);

            return;
        }

        authorizationPuzzle.Solved += HandlePuzzleSolved;

        authorizationPuzzle.SetAvailable(true);

        EvaluateProgression();
    }

    private void OnDisable()
    {
        if (authorizationPuzzle != null)
        {
            authorizationPuzzle.Solved -= HandlePuzzleSolved;
        }
    }

    private void HandlePuzzleSolved(IPuzzle puzzle)
    {
        Debug.Log($"Room coordinator received puzzle completion: {puzzle.GetType().Name}");

        EvaluateProgression();
    }

    private void EvaluateProgression()
    {
        if (exitUnlocked || !authorizationPuzzle.IsSolved)
            return;

        exitUnlocked = true;

        exitDoor.Unlock();

        Debug.Log("All required room puzzles completed.");
    }
}
