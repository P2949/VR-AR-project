
using TMPro;
using UnityEngine;

public class ResourceTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField, Min(1f)] private float duration = 180f;

    [Header("UI")]
    [SerializeField] private TMP_Text timerText;

    public float RemainingTime { get; private set; }

    private int lastDisplayedSecond = -1;

    private void Start()
    {
        RemainingTime = duration;
        UpdateTimerDisplay();
    }

    private void Update()
    {
        ConsumeOxygen(Time.deltaTime);
    }

    public void ConsumeOxygen(float seconds)
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.State != GameState.Playing)
            return;

        if (seconds <= 0f)
            return;

        RemainingTime = Mathf.Max(
            0f,
            RemainingTime - seconds
        );

        UpdateTimerDisplay();

        if (RemainingTime <= 0f)
        {
            GameManager.Instance.LoseGame();
        }
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int totalSeconds = Mathf.CeilToInt(RemainingTime);

        if (totalSeconds == lastDisplayedSecond)
            return;

        lastDisplayedSecond = totalSeconds;

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = $"OXYGEN: {minutes:00}:{seconds:00}";
    }
}
