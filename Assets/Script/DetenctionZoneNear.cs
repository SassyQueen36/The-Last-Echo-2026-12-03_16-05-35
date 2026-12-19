using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DetenctionZoneNear : MonoBehaviour
{   public List<Collider2D> detectedColliders = new List<Collider2D>();




    public UnityEvent noCollider;
    // prenidamo un riferimento ad un collider
    Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // se stiamo entrando della detenction zone, aggiungiamo un collider
        detectedColliders.Add(collision);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        // se stiamo uscendo dalla detenzion zone, rimuoviamo un collider
        detectedColliders.Remove(collision);

        // nel caso in cui i collider sono minori o ugale a 0 allora chiama il noCollider
        if (detectedColliders.Count <= 0)
        {
            noCollider.Invoke();
        }
    }
}
