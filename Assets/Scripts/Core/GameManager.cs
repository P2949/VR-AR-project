
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; } = GameState.Playing;

    [Header("UI")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject interactionReticle;
    [SerializeField] private GameObject oxygenText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        State = GameState.Playing;

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        if (losePanel != null)
        {
            losePanel.SetActive(false);
        }

        SetGameplayUIVisible(true);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void WinGame()
    {
        if (State != GameState.Playing)
            return;

        State = GameState.Won;

        Debug.Log("Game won.");

        SetGameplayUIVisible(false);

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
    }

    public void LoseGame()
    {
        if (State != GameState.Playing)
            return;

        State = GameState.Lost;

        Debug.Log("Game lost.");

        SetGameplayUIVisible(false);

        if (losePanel != null)
        {
            losePanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    private void SetGameplayUIVisible(bool visible)
    {
        if (interactionReticle != null)
        {
            interactionReticle.SetActive(visible);
        }

        if (oxygenText != null)
        {
            oxygenText.SetActive(visible);
        }
    }
}
