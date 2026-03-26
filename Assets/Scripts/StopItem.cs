using UnityEngine;

public class StopItem : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameObject go = GameObject.FindWithTag("GameManager");
            go.GetComponent<GameManager>().StopItem();
            Destroy(gameObject);
        }
    }
}
