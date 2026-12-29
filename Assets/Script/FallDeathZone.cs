using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class FallDeathZone : MonoBehaviour
{
    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered || !collision.CompareTag("Player"))
        {
            return;
        }

        triggered = true;

        Damageable damageable = collision.GetComponentInParent<Damageable>();
        if (damageable != null && damageable.IsAlive)
        {
            damageable.isSlideInvincible = false;
            damageable.IsAlive = false;
        }

        PlayerController player = collision.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            player.TriggerInstantGameOver();
        }
    }
}