using UnityEngine;

public class CastSound : MonoBehaviour
{
    public float radius = 5f;
    public LayerMask listenerMask;
    public int maxValue = 100;
    public bool danger;

    private Vector3 lastPos;
    private float lastRadius;
    private bool hasLast;

    private void OnCollisionEnter(Collision collision)
    {
        Vector3 pos = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;
        
        lastPos = pos;
        lastRadius = radius;
        hasLast = true;
        
        Collider[] hits = Physics.OverlapSphere(pos, radius, listenerMask);
        foreach (var h in hits)
        {
            if (h.TryGetComponent(out Brain brain))
            {
                brain.GetSound(this, 1, 0, 5);
            }
        }
             
    }

    private void OnDrawGizmos()
    {
        if (!hasLast) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(lastPos, lastRadius);
        Gizmos.DrawSphere(lastPos, 0.05f);
    }
}