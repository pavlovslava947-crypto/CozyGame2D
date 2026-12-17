using Unity.VisualScripting;
using UnityEngine;

public class JarDeleter : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(collision.gameObject);
    }
}
