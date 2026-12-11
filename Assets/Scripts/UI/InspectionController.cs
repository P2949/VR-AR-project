using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class InspectionController : MonoBehaviour
{
    [Header("Inspection UI")]
    [SerializeField]
    private GameObject inspectionPanel;

    [SerializeField]
    private TMP_Text titleText;

    [SerializeField]
    private TMP_Text descriptionText;

    [SerializeField]
    private ScrollRect descriptionScrollRect;

    public bool IsOpen { get; private set; }

    private int closedFrame = -1;

    public bool BlocksGameplayInput => IsOpen || Time.frameCount == closedFrame;

    private bool IsPlaying =>
        GameManager.Instance != null && GameManager.Instance.State == GameState.Playing;

    private void Awake()
    {
        if (inspectionPanel != null)
        {
            inspectionPanel.SetActive(false);
        }
    }

    public void OpenInspection(string title, string description)
    {
        if (!IsPlaying || IsOpen || !isActiveAndEnabled)
            return;

        if (
            inspectionPanel == null
            || titleText == null
            || descriptionText == null
            || descriptionScrollRect == null
        )
        {
            Debug.LogWarning("Inspection UI references are incomplete.", this);
            return;
        }

        titleText.text = title;
        descriptionText.text = description;

        IsOpen = true;

        inspectionPanel.SetActive(true);

        ResetDescriptionScroll();

        Debug.Log($"Inspection opened: {title}");
    }

    private void ResetDescriptionScroll()
    {
        descriptionScrollRect.StopMovement();

        Canvas.ForceUpdateCanvases();

        LayoutRebuilder.ForceRebuildLayoutImmediate(descriptionText.rectTransform);

        Canvas.ForceUpdateCanvases();

        descriptionScrollRect.verticalNormalizedPosition = 1f;
    }

    public void CloseInspection()
    {
        if (!IsOpen)
            return;

        IsOpen = false;
        closedFrame = Time.frameCount;

        if (inspectionPanel != null)
        {
            inspectionPanel.SetActive(false);
        }

        Debug.Log("Inspection closed.");
    }

    private void LateUpdate()
    {
        if (IsOpen && !IsPlaying)
        {
            CloseInspection();
        }
    }

    private void OnDisable()
    {
        CloseInspection();
    }
}
