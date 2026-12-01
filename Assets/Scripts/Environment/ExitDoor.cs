using UnityEngine;

public class ExitDoor : MonoBehaviour, IInteractable
{
    [SerializeField]
    private Vector3 openOffset = new Vector3(0f, 3f, 0f);

    private Vector3 closedPosition;

    private bool unlocked;
    private bool opened;

    [SerializeField]
    private AudioSource openingAudio;

    [SerializeField]
    private AudioClip openingClip;

    private void Awake()
    {
        closedPosition = transform.localPosition;
    }

    public void Unlock()
    {
        unlocked = true;

        Debug.Log("Exit door unlocked.");
    }

    public void Interact()
    {
        if (opened)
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
