using UnityEngine;

[DisallowMultipleComponent]
public class InspectableObject : MonoBehaviour, IInteractable
{
    [Header("Inspection")]
    [SerializeField]
    private InspectionController inspectionController;

    [SerializeField]
    private string inspectionTitle = "Unknown Object";

    [SerializeField, TextArea(3, 10)]
    private string inspectionDescription;

    public void Interact()
    {
        if (inspectionController == null)
        {
            Debug.LogWarning($"{name} has no InspectionController assigned.");

            return;
        }

        inspectionController.OpenInspection(inspectionTitle, inspectionDescription);
    }
}
