using UnityEngine;
using Unity.Cinemachine;
using System.Collections.Generic;
// todo gonna rewrite this after presetn
public class CamConfinerSetter : MonoBehaviour
{
    public PlayerHitboxMgmt playerHb;
    private void OnEnable()
    {
        if (playerHb != null) playerHb.OnTriggerEntered += PushBoundedVcam;
        if (playerHb != null) playerHb.OnTriggerExited += PopBoundedVcam;
    }

    private void OnDisable()
    {
        if (playerHb != null) playerHb.OnTriggerEntered -= PushBoundedVcam;
        if (playerHb != null) playerHb.OnTriggerExited -= PopBoundedVcam;
    }
    [SerializeField, ReadOnlyInspector] private List<Collider> active = new();
    private CinemachineCamera currentVcam;

    void Start()
    {
        Vector3 p = transform.position;
        foreach (var cbt in FindObjectsByType<CameraBoundTrigger>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            foreach (var col in cbt.GetComponents<Collider>())
            {
                if (col.isTrigger && (col.ClosestPoint(p) - p).sqrMagnitude < 0.0001f)
                    PushBoundedVcam(col);
            }
        }
    }

    private void PushBoundedVcam(Collider trigger)
    {
        if (!trigger.TryGetComponent<CameraBoundTrigger>(out _)) return;
        if (!active.Contains(trigger)) active.Add(trigger);
        RefreshVcam();
    }

    private void PopBoundedVcam(Collider trigger)
    {
        if (active.Remove(trigger)) RefreshVcam();
    }

    private void RefreshVcam()
    {
        active.RemoveAll(c => c == null);

        var next = active.Count > 0 ? active[^1].GetComponent<CameraBoundTrigger>().vcam : null;
        if (next == currentVcam) return;

        if (currentVcam != null) currentVcam.Priority = 0;
        currentVcam = next;
        if (currentVcam != null) SetBoundedVcam(currentVcam);
    }

    [ExecuteAlways]
    public void SetBoundedVcam(CinemachineCamera boundedVcam)
    {
        boundedVcam.Priority = 10;
        boundedVcam.Target.TrackingTarget = transform;

    }
}
