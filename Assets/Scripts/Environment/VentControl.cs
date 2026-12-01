
using UnityEngine;

public class VentControl : MonoBehaviour, IInteractable
{
    [SerializeField] private ThreatManager threatManager;

    public void Interact()
    {
        if (threatManager == null)
        {
            Debug.LogWarning(
                "VentControl has no ThreatManager assigned."
            );

            return;
        }

        threatManager.RepelVentAttack();
    }
}
