using UnityEngine;

public class EnemyTopBounce : MonoBehaviour
{
    public float slideSpeedX = 8f; // spinta laterale decisa
    public float hopSpeedY = 3f;   // micro-stacco verso l'alto per sbloccare i piedi

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryPushOff(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryPushOff(collision);
    }

    private void TryPushOff(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if (collision.contacts.Length > 0 && collision.contacts[0].normal.y < -0.5f)
        {
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                float dirX = collision.transform.position.x >= transform.position.x ? 1f : -1f;

                // piccolo spostamento istantaneo laterale per evitare che il player resti incastrato
                playerRb.position += new Vector2(dirX * 0.15f, 0.05f);

                // spinta secca laterale + micro-stacco verticale
                playerRb.linearVelocity = new Vector2(dirX * slideSpeedX, hopSpeedY);
            }
        }
    }
}