using System;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHitboxMgmt : MonoBehaviour
{
    [SerializeField] private PlayerMvmtParams mvmtParams;
    [SerializeField, ReadOnlyInspector] public int iframeTimer;
    [SerializeField, ReadOnlyInspector] public bool isExposed = false;
    [SerializeField, ReadOnlyInspector] public bool wasExposed = false;

    public event Action<Collider> OnTriggerEntered;
    public event Action<Collider> OnTriggerExited;

    public UnityEvent onPlayerHit;

    private void OnTriggerEnter(Collider other)
    {
        OnTriggerEntered?.Invoke(other);
    }
    private void OnTriggerExit(Collider other)
    {
        OnTriggerExited?.Invoke(other);
    }

    public void OnHit()
    {
        iframeTimer = mvmtParams.iframeTime;
        onPlayerHit.Invoke();
    }

    public void Disable()
    {
        foreach (var col in GetComponents<Collider>())
        {
            if (col is CharacterController) continue;
            col.enabled = false;
        }
    }

    void FixedUpdate()
    {
        if (iframeTimer > 0)
        {
            iframeTimer--;
        }
        else
        {
            iframeTimer = 0;
        }
    }
}
