using UnityEngine;

public class HealthPickUp : MonoBehaviour
{

    public int healthRestore = 20;

    public Vector3 spinRotation = new Vector3(0, 180, 0);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Damageable damageable = collision.GetComponent<Damageable>();
        if (damageable)
        {
            //per capire se è player o meno useremo poi il layer
           bool wasHealed= damageable.Heal(healthRestore);
            if(wasHealed)
                Destroy(gameObject);
        }

        
    }
    void Update()
    {
        transform.eulerAngles += spinRotation * Time.deltaTime;

    }
}
