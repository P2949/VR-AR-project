using System;
using UnityEngine;
using UnityEngine.Events;

public class WirePuzzle : MonoBehaviour, IPuzzle
{
    [Header("Puzzle Settings")]
    [SerializeField] private bool availableOnStart = true;
    [SerializeField] private int requiredConnections = 4;

    [Header("Wire Visuals")]
    [SerializeField] private Material wireMaterial;
    [SerializeField] private Transform connectionsParent;
    [SerializeField] private float wireWidth = 0.025f;
    [SerializeField] private float curveAmount = 0.05f;

    [Header("Events")]
    [SerializeField] private UnityEvent onPuzzleSolved;

    public bool IsSolved { get; private set; }
    public bool IsAvailable { get; private set; }

    public event Action<IPuzzle> Solved;

    private WireEndpoint selectedWire;
    private int connectedWires = 0;

    private void Start()
    {
        SetAvailable(availableOnStart);
    }

    public void SetAvailable(bool available)
    {
        IsAvailable = available;

        if (!available)
        {
            ClearSelection();
        }
    }

    public void SelectWire(WireEndpoint wire)
    {
        if (!IsAvailable || IsSolved || wire.IsConnected)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.State != GameState.Playing)
            return;

        // Select the first wire.
        if (selectedWire == null)
        {
            if (wire.Side == WireSide.Left)
            {
                selectedWire = wire;
                selectedWire.SetSelected(true);
            }

            return;
        }

        // Clicking the same wire deselects it.
        if (selectedWire == wire)
        {
            ClearSelection();
            return;
        }

        // Clicking another left wire changes the selection.
        if (wire.Side == WireSide.Left)
        {
            ClearSelection();

            selectedWire = wire;
            selectedWire.SetSelected(true);

            return;
        }

        // Check whether the colours match.
        if (selectedWire.ColorID == wire.ColorID)
        {
            ConnectWires(selectedWire, wire);
        }
        else
        {
            Debug.Log("Incorrect wire colour!");
        }
    }

    private void ConnectWires(
        WireEndpoint left,
        WireEndpoint right)
    {
        if (left.ConnectionPoint == null ||
            right.ConnectionPoint == null ||
            wireMaterial == null)
        {
            Debug.LogError("Wire references are missing.");
            return;
        }

        CreateConnection(left, right);

        left.SetConnected();
        right.SetConnected();

        ClearSelection();

        connectedWires++;

        Debug.Log(
            "Wires connected: " +
            connectedWires + "/" + requiredConnections
        );

        if (connectedWires >= requiredConnections)
        {
            CompletePuzzle();
        }
    }

    private void CreateConnection(
        WireEndpoint left,
        WireEndpoint right)
    {
        GameObject connection = new GameObject(
            left.ColorID + "_Connection"
        );

        Transform parent = connectionsParent != null
            ? connectionsParent
            : transform;

        connection.transform.SetParent(parent, false);

        LineRenderer line =
            connection.AddComponent<LineRenderer>();

        line.material = wireMaterial;

        line.startColor = left.GetWireColor();
        line.endColor = left.GetWireColor();

        line.startWidth = wireWidth;
        line.endWidth = wireWidth;

        line.useWorldSpace = false;
        line.numCapVertices = 8;
        line.numCornerVertices = 8;

        Vector3 start = connection.transform.InverseTransformPoint(
            left.ConnectionPoint.position
        );

        Vector3 end = connection.transform.InverseTransformPoint(
            right.ConnectionPoint.position
        );

        Vector3 middle = (start + end) / 2f;

        // Adds a slight downward curve.
        middle += Vector3.down * curveAmount;

        int segments = 20;

        line.positionCount = segments + 1;

        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;

            Vector3 position =
                (1 - t) * (1 - t) * start +
                2 * (1 - t) * t * middle +
                t * t * end;

            line.SetPosition(i, position);
        }
    }

    private void ClearSelection()
    {
        if (selectedWire != null)
        {
            selectedWire.SetSelected(false);
        }

        selectedWire = null;
    }

    private void CompletePuzzle()
    {
        if (IsSolved)
            return;

        IsSolved = true;

        Debug.Log("Wire puzzle completed!");

        Solved?.Invoke(this);
        onPuzzleSolved?.Invoke();
    }
}