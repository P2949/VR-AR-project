using UnityEngine;

public class ThreatManager : MonoBehaviour
{
    [Header("Atmospheric Event")]
    [SerializeField]
    private Vector2 atmosphereDelayRange = new Vector2(6f, 12f);

    [SerializeField, Min(0.1f)]
    private float atmosphereDuration = 3f;

    [SerializeField, Range(0f, 1f)]
    private float minimumLightMultiplier = 0.25f;

    [SerializeField]
    private AnimationCurve disturbanceCurve = new AnimationCurve(
        new Keyframe(0f, 0f),
        new Keyframe(0.10f, 1f),
        new Keyframe(0.34f, 0.95f),
        new Keyframe(0.52f, 0.5f),
        new Keyframe(0.70f, 0.45f),
        new Keyframe(1f, 0f)
    );

    [SerializeField]
    private Light roomLight;

    [SerializeField]
    private AudioSource atmosphereAudio;

    [Header("Ventilation Threat")]
    [SerializeField]
    private bool enableVentEncounter = false;

    [SerializeField]
    private Vector2 ventDelayRange = new Vector2(4f, 10f);

    [SerializeField, Min(1f)]
    private float responseWindow = 10f;

    [SerializeField, Min(0f)]
    private float oxygenPenalty = 15f;

    [SerializeField]
    private ResourceTimer resourceTimer;

    [SerializeField]
    private GameObject ventWarningIndicator;

    [SerializeField]
    private GameObject ventWarningUI;

    [Header("Ventilation Audio")]
    [SerializeField]
    private AudioSource ventAttackAudio;

    [SerializeField]
    private AudioSource ventFeedbackAudio;

    [SerializeField]
    private AudioClip ventSealClip;

    [SerializeField]
    private AudioClip ventFailureClip;

    [Header("Recovery")]
    [SerializeField, Min(0f)]
    private float cooldownDuration = 8f;

    [SerializeField, Range(0f, 1f)]
    private float atmosphereBetweenAttacksChance = 0.5f;

    public ThreatState State { get; private set; }

    private float elapsedTime;
    private float stateStartTime;
    private float originalLightIntensity;
    private float nextEventDelay;

    private bool IsPlaying =>
        GameManager.Instance != null && GameManager.Instance.State == GameState.Playing;

    private float StateElapsed => elapsedTime - stateStartTime;

    private void Awake()
    {
        if (roomLight != null)
        {
            originalLightIntensity = roomLight.intensity;
        }

        SetVentWarning(false);
        ScheduleAtmosphericEvent();
    }

    private void Update()
    {
        if (State == ThreatState.Finished)
            return;

        if (GameManager.Instance == null)
            return;

        if (!IsPlaying)
        {
            FinishThreats();
            return;
        }

        elapsedTime += Time.deltaTime;

        switch (State)
        {
            case ThreatState.WaitingForAtmosphere:
                if (StateElapsed >= nextEventDelay)
                {
                    BeginAtmosphericEvent();
                }
                break;

            case ThreatState.Atmospheric:
                UpdateAtmosphericEvent();
                break;

            case ThreatState.WaitingForVent:
                if (StateElapsed >= nextEventDelay)
                {
                    BeginVentAttack();
                }
                break;

            case ThreatState.VentWarning:
                if (StateElapsed >= responseWindow)
                {
                    ResolveVentAttack(false);
                }
                break;

            case ThreatState.Cooldown:
                if (StateElapsed >= cooldownDuration)
                {
                    ScheduleNextEncounter();
                }
                break;
        }
    }

    private void SetState(ThreatState newState)
    {
        State = newState;
        stateStartTime = elapsedTime;

        Debug.Log($"Threat state: {State}");
    }

    private float GetRandomDelay(Vector2 range)
    {
        float minimum = Mathf.Max(0f, Mathf.Min(range.x, range.y));

        float maximum = Mathf.Max(minimum, Mathf.Max(range.x, range.y));

        return Random.Range(minimum, maximum);
    }

    private void ScheduleAtmosphericEvent()
    {
        nextEventDelay = GetRandomDelay(atmosphereDelayRange);

        SetState(ThreatState.WaitingForAtmosphere);

        Debug.Log($"Next atmospheric event scheduled in {nextEventDelay:F2}s.");
    }

    private void ScheduleVentAttack()
    {
        nextEventDelay = GetRandomDelay(ventDelayRange);

        SetState(ThreatState.WaitingForVent);

        Debug.Log($"Next ventilation attack scheduled in {nextEventDelay:F2}s.");
    }

    private void ScheduleNextEncounter()
    {
        if (!enableVentEncounter || Random.value < atmosphereBetweenAttacksChance)
        {
            ScheduleAtmosphericEvent();
        }
        else
        {
            ScheduleVentAttack();
        }
    }

    private void BeginAtmosphericEvent()
    {
        SetState(ThreatState.Atmospheric);

        if (atmosphereAudio != null)
        {
            atmosphereAudio.Play();
        }
    }

    private void UpdateAtmosphericEvent()
    {
        float progress = Mathf.Clamp01(StateElapsed / atmosphereDuration);

        float dimAmount = Mathf.Clamp01(disturbanceCurve.Evaluate(progress));

        if (roomLight != null)
        {
            roomLight.intensity = Mathf.Lerp(
                originalLightIntensity,
                originalLightIntensity * minimumLightMultiplier,
                dimAmount
            );
        }

        if (progress >= 1f)
        {
            RestoreAtmosphere();

            if (enableVentEncounter)
            {
                ScheduleVentAttack();
            }
            else
            {
                ScheduleAtmosphericEvent();
            }
        }
    }

    private void StopVentAttackAudio()
    {
        if (ventAttackAudio != null)
        {
            ventAttackAudio.Stop();
        }
    }

    private void PlayVentFeedback(AudioClip clip)
    {
        if (ventFeedbackAudio != null && clip != null)
        {
            ventFeedbackAudio.PlayOneShot(clip);
        }
    }

    private void BeginVentAttack()
    {
        if (resourceTimer == null || ventWarningIndicator == null || ventWarningUI == null)
        {
            Debug.LogWarning("Vent encounter references are incomplete.");

            FinishThreats();
            return;
        }

        SetState(ThreatState.VentWarning);
        SetVentWarning(true);

        if (ventAttackAudio != null)
        {
            ventAttackAudio.Play();
        }

        Debug.Log("Monster is attacking the ventilation system.");
    }

    public void RepelVentAttack()
    {
        if (!IsPlaying || State != ThreatState.VentWarning)
            return;

        ResolveVentAttack(true);
    }

    private void ResolveVentAttack(bool defended)
    {
        SetVentWarning(false);
        StopVentAttackAudio();
        SetState(ThreatState.Cooldown);

        if (defended)
        {
            PlayVentFeedback(ventSealClip);

            Debug.Log("Ventilation attack repelled.");
        }
        else
        {
            PlayVentFeedback(ventFailureClip);

            Debug.Log($"Ventilation defence failed. " + $"Oxygen lost: {oxygenPenalty}s.");

            resourceTimer.ConsumeOxygen(oxygenPenalty);
        }
    }

    private void SetVentWarning(bool active)
    {
        if (ventWarningIndicator != null)
        {
            ventWarningIndicator.SetActive(active);
        }

        if (ventWarningUI != null)
        {
            ventWarningUI.SetActive(active);
        }
    }

    private void RestoreAtmosphere()
    {
        if (roomLight != null)
        {
            roomLight.intensity = originalLightIntensity;
        }

        if (atmosphereAudio != null)
        {
            atmosphereAudio.Stop();
        }
    }

    private void FinishThreats()
    {
        RestoreAtmosphere();
        StopVentAttackAudio();

        if (ventFeedbackAudio != null)
        {
            ventFeedbackAudio.Stop();
        }

        SetVentWarning(false);
        SetState(ThreatState.Finished);
    }

    private void OnDisable()
    {
        RestoreAtmosphere();
        StopVentAttackAudio();

        if (ventFeedbackAudio != null)
        {
            ventFeedbackAudio.Stop();
        }

        SetVentWarning(false);
        State = ThreatState.Finished;
    }

    [ContextMenu("Test Atmospheric Event")]
    private void TestAtmosphericEvent()
    {
        if (Application.isPlaying && IsPlaying && State == ThreatState.WaitingForAtmosphere)
        {
            BeginAtmosphericEvent();
        }
    }

    [ContextMenu("Test Vent Attack")]
    private void TestVentAttack()
    {
        if (Application.isPlaying && IsPlaying && State == ThreatState.WaitingForVent)
        {
            BeginVentAttack();
        }
    }
}
