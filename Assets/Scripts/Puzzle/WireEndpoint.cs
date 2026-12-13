using UnityEngine;

public enum WireColor
{
    Red,
    Blue,
    Yellow,
    Purple
}

public enum WireSide
{
    Left,
    Right
}

public class WireEndpoint : MonoBehaviour, IInteractable
{
    [Header("Puzzle")]
    [SerializeField] private WirePuzzle puzzle;

    [Header("Wire Settings")]
    [SerializeField] private WireColor wireColor;
    [SerializeField] private WireSide side;

    [Header("Visuals")]
    [SerializeField] private GameObject selectionOutline;
    [SerializeField] private Transform connectionPoint;

    public WireColor ColorID => wireColor;
    public WireSide Side => side;
    public Transform ConnectionPoint => connectionPoint;

    public bool IsConnected { get; private set; }

    private void Awake()
    {
        SetSelected(false);
    }

    public void Interact()
    {
        if (puzzle != null && !IsConnected)
        {
            puzzle.SelectWire(this);
        }
    }

    public void SetSelected(bool selected)
    {
        if (selectionOutline != null)
        {
            selectionOutline.SetActive(selected);
        }
    }

    public void SetConnected()
    {
        IsConnected = true;
        SetSelected(false);
    }

    public Color GetWireColor()
    {
        switch (wireColor)
        {
            case WireColor.Red:
                return Color.red;

            case WireColor.Blue:
                return Color.blue;

            case WireColor.Yellow:
                return Color.yellow;

            case WireColor.Purple:
                return new Color(0.65f, 0.2f, 0.9f);

            default:
                return Color.white;
        }
    }
}