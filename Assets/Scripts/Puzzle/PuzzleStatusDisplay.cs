using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class PuzzleStatusDisplay : MonoBehaviour
{
    [SerializeField]
    private TMP_Text statusText;

    public bool IsConfigured => statusText != null;

    public void ShowStatus(string message, int enteredInputs, int requiredInputs, Color color)
    {
        if (statusText == null)
            return;

        statusText.text = $"{message}\nINPUTS: {enteredInputs}/{requiredInputs}";

        statusText.color = color;
    }
}
