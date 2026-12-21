using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class FlyingDetectionZone : MonoBehaviour
{
    [SerializeField] private string targetTag = "Player"; // il nemico cosi non spara anche ad altri oggetti
    public List<Collider2D> detectedColliders = new List<Collider2D>();

    public UnityEvent noCollider;
    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag(targetTag))
        {
            return;
        }

        CleanupInvalidColliders();

        if (!detectedColliders.Contains(collision))
        {
            detectedColliders.Add(collision);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        detectedColliders.Remove(collision);
        CleanupInvalidColliders();

        if (detectedColliders.Count <= 0)
        {
            noCollider?.Invoke();
        }
    }

    private void CleanupInvalidColliders()
    {
        for (int i = detectedColliders.Count - 1; i >= 0; i--)
        {
            if (detectedColliders[i] == null || !detectedColliders[i].gameObject.activeInHierarchy)
            {
                detectedColliders.RemoveAt(i);
            }
        }
    }
}