using UnityEngine;

public class ArrowPickup : MonoBehaviour
{
    public int arrowAmount = 5;

    public Vector3 spinRotation = new Vector3(0, 180, 0);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();
        if (player)
        {
            bool wasAdded = player.AddArrows(arrowAmount);
            if (wasAdded)
                Destroy(gameObject);
        }
    }

    void Update()
    {
        transform.eulerAngles += spinRotation * Time.deltaTime;
    }
}