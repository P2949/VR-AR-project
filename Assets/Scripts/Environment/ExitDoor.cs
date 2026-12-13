using UnityEngine;

public class ExitDoor : MonoBehaviour, IInteractable
{
    [SerializeField]
    private Vector3 openOffset = new Vector3(0f, 3f, 0f);

    private Vector3 closedPosition;

    private bool unlocked;
    private bool opened;
    private InteractionPrompt interactionPrompt;

    public bool IsUnlocked => unlocked;

    [SerializeField]
    private AudioSource openingAudio;

    [SerializeField]
    private AudioClip openingClip;

    private void Awake()
    {
        closedPosition = transform.localPosition;
        interactionPrompt = GetComponent<InteractionPrompt>();
        RefreshPrompt();
    }

    public void Unlock()
    {
        if (unlocked)
            return;

        unlocked = true;
        RefreshPrompt();

        Debug.Log("Exit door unlocked.");
    }

    private void RefreshPrompt()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetPrompt(unlocked ? "Open exit door" : "Exit door locked");
    }

    public void Interact()
    {
        if (
            opened
            || GameManager.Instance == null
            || GameManager.Instance.State != GameState.Playing
        )
            return;

        if (!unlocked)
        {
            Debug.Log("Exit door is locked.");
            return;
        }

        opened = true;

        if (openingAudio != null && openingClip != null)
        {
            openingAudio.PlayOneShot(openingClip);
        }

        transform.localPosition = closedPosition + openOffset;

        Debug.Log("Exit door opened.");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.WinGame();
        }
    }
}
