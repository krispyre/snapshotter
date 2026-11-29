using UnityEngine;
using UnityEngine.Events;

public class PlayerHitboxMgmt : MonoBehaviour
{
    [SerializeField] private PlayerMvmtParams mvmtParams;
    [SerializeField, ReadOnlyInspector] public int iframeTimer;
    [SerializeField, ReadOnlyInspector] public bool isExposed = false;
    [SerializeField, ReadOnlyInspector] public bool wasExposed = false;

    public UnityEvent onPlayerHit;

    public void OnHit()
    {
        iframeTimer = mvmtParams.iframeTime;
        onPlayerHit.Invoke();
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
