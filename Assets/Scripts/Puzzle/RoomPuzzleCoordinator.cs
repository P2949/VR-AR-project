using UnityEngine;

[DisallowMultipleComponent]
public class RoomPuzzleCoordinator : MonoBehaviour
{
    [Header("Required Puzzles")]
    [SerializeField]
    private PuzzleManager authorizationPuzzle;

    [SerializeField]
    private WirePuzzle wirePuzzle;

    [SerializeField]
    private EmergencyReleasePuzzle emergencyReleasePuzzle;

    [Header("Room Progression")]
    [SerializeField]
    private MaintenanceCompartment maintenanceCompartment;

    [SerializeField]
    private ExitDoor exitDoor;

    private bool initialized;

    private void Start()
    {
        if (
            authorizationPuzzle == null
            || wirePuzzle == null
            || emergencyReleasePuzzle == null
            || maintenanceCompartment == null
            || exitDoor == null
        )
        {
            Debug.LogError(
                "RoomPuzzleCoordinator references are incomplete.",
                this
            );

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
        wirePuzzle.Solved -= HandlePuzzleSolved;
        emergencyReleasePuzzle.Solved -= HandlePuzzleSolved;

        maintenanceCompartment.Opened -= HandleCompartmentOpened;
    }

    private void SubscribeToEvents()
    {
        authorizationPuzzle.Solved += HandlePuzzleSolved;
        wirePuzzle.Solved += HandlePuzzleSolved;
        emergencyReleasePuzzle.Solved += HandlePuzzleSolved;

        maintenanceCompartment.Opened += HandleCompartmentOpened;
    }

    private void HandlePuzzleSolved(IPuzzle puzzle)
    {
        Debug.Log(
            $"Room coordinator received puzzle completion: " +
            $"{puzzle.GetType().Name}"
        );

        EvaluateProgression();
    }

    private void HandleCompartmentOpened()
    {
        Debug.Log(
            "Room coordinator received maintenance compartment opening."
        );

        EvaluateProgression();
    }

    private void EvaluateProgression()
    {
        if (
            GameManager.Instance == null
            || GameManager.Instance.State != GameState.Playing
        )
            return;

        bool authorized = authorizationPuzzle.IsSolved;

        if (authorized)
        {
            maintenanceCompartment.Unlock();
        }

        bool maintenanceAccess =
        authorized && maintenanceCompartment.HasBeenOpened;

        wirePuzzle.SetAvailable(maintenanceAccess);

        bool powerRestored = wirePuzzle.IsSolved;

        bool emergencyAccess =
            maintenanceAccess && powerRestored;

        emergencyReleasePuzzle.SetAvailable(emergencyAccess);

        if (!maintenanceAccess)
        {
            emergencyReleasePuzzle.ShowAccessRequirements(authorized);
        }
        else if (!powerRestored)
        {
            emergencyReleasePuzzle.ShowPowerRequired();
        }

        if (
            maintenanceAccess
            && powerRestored
            && emergencyReleasePuzzle.IsSolved
            && !exitDoor.IsUnlocked
        )
        {
            exitDoor.Unlock();

            Debug.Log(
                "All required room puzzles solved; exit released."
            );
        }
    }
}