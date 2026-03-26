using UnityEngine;

public class SpeedItem : MonoBehaviour
{
    void Start()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();

            player.SpeedUp();
            Destroy(gameObject);
        }
    }
}
