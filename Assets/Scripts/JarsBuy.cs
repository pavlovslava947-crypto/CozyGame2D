using System;
using UnityEngine;

public class JarsBuy : MonoBehaviour
{
    [SerializeField] private float _radius;
    [SerializeField] private LayerMask _jarMask;
    private Collider2D[] _jars;
    public event Action<bool> TryBuyJars;

    public void Buy()
    {
        _jars = Physics2D.OverlapCircleAll(transform.position, _radius, _jarMask);

        if (_jars.Length <= 0)
        {
            TryBuyJars?.Invoke(false);
            return;
        }
        

        foreach (Collider2D col in _jars)
        {
            if (!col.gameObject.CompareTag("Shelf")) Destroy(col.gameObject);
        }

        TryBuyJars?.Invoke(true);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}
