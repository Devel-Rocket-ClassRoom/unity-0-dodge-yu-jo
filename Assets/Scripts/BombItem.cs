using UnityEngine;

public class BombItem : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();

            player.BombUp();
            Destroy(gameObject);
        }
    }
}
