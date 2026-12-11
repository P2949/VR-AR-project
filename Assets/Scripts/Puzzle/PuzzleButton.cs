using UnityEngine;

[DisallowMultipleComponent]
public class PuzzleButton : MonoBehaviour, IInteractable
{
    [Header("Puzzle")]
    [SerializeField]
    private PuzzleManager puzzleManager;

    [Header("Press Animation")]
    [SerializeField, Range(0.05f, 0.9f)]
    private float pressDepthFraction = 0.35f;

    [SerializeField, Min(0.01f)]
    private float pressDuration = 0.12f;

    [Header("Audio")]
    [SerializeField]
    private AudioSource interactionAudio;

    [SerializeField]
    private AudioClip pressClip;

    public PuzzleManager Owner => puzzleManager;

    private Vector3 originalPosition;
    private Vector3 originalScale;

    private float releaseTime = -1f;

    private void Awake()
    {
        originalPosition = transform.localPosition;
        originalScale = transform.localScale;
    }

    private void Update()
    {
        if (releaseTime >= 0f && Time.time >= releaseTime)
        {
            RestoreButton();
        }
    }

    public void Interact()
    {
        if (puzzleManager == null)
        {
            Debug.LogWarning($"{name} has no PuzzleManager assigned.", this);

            return;
        }

        if (!puzzleManager.PressButton(this))
            return;

        AnimatePress();

        if (interactionAudio != null && pressClip != null)
        {
            interactionAudio.PlayOneShot(pressClip);
        }
    }

    private void AnimatePress()
    {
        Vector3 pressedScale = originalScale;

        pressedScale.z *= 1f - pressDepthFraction;

        float depthChange = originalScale.z - pressedScale.z;

        Vector3 displacement = transform.localRotation * Vector3.forward * (depthChange * 0.5f);

        transform.localScale = pressedScale;

        transform.localPosition = originalPosition + displacement;

        releaseTime = Time.time + pressDuration;
    }

    private void RestoreButton()
    {
        transform.localPosition = originalPosition;
        transform.localScale = originalScale;

        releaseTime = -1f;
    }

    private void OnDisable()
    {
        if (releaseTime >= 0f)
        {
            RestoreButton();
        }
    }
}
