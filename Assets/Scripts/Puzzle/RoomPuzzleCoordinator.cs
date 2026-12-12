using UnityEngine;

[DisallowMultipleComponent]
public class RoomPuzzleCoordinator : MonoBehaviour
{
    [Header("Required Puzzles")]
    [SerializeField]
    private PuzzleManager authorizationPuzzle;

    [Header("Room Progression")]
    [SerializeField]
    private MaintenanceCompartment maintenanceCompartment;

    [SerializeField]
    private ExitDoor exitDoor;

    private bool initialized;

    private void Start()
    {
        if (authorizationPuzzle == null || maintenanceCompartment == null || exitDoor == null)
        {
            Debug.LogError("RoomPuzzleCoordinator references are incomplete.", this);

            return;
        }

        initialized = true;

        SubscribeToEvents();

        authorizationPuzzle.SetAvailable(true);

        EvaluateProgression();
    }

    private void OnEnable()
    {
        if (!initialized)
            return;

        SubscribeToEvents();

        EvaluateProgression();
    }

    private void OnDisable()
    {
        if (!initialized)
            return;

        authorizationPuzzle.Solved -= HandlePuzzleSolved;

        maintenanceCompartment.Opened -= HandleCompartmentOpened;
    }

    private void SubscribeToEvents()
    {
        authorizationPuzzle.Solved += HandlePuzzleSolved;

        maintenanceCompartment.Opened += HandleCompartmentOpened;
    }

    private void HandlePuzzleSolved(IPuzzle puzzle)
    {
        Debug.Log($"Room coordinator received puzzle completion: {puzzle.GetType().Name}");

        EvaluateProgression();
    }

    private void HandleCompartmentOpened()
    {
        Debug.Log("Room coordinator received maintenance compartment opening.");

        EvaluateProgression();
    }

    private void EvaluateProgression()
    {
        if (authorizationPuzzle.IsSolved)
        {
            maintenanceCompartment.Unlock();
        }

        // Stage 4 intentionally does not unlock the exit.
        // Emergency release routing will be integrated in Stage 5.
    }
}
