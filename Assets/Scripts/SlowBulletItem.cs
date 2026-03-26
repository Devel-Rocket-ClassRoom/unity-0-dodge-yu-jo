 using UnityEngine;

public class SlowBulletItem : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameObject go = GameObject.FindWithTag("GameManager");
            go.GetComponent<GameManager>().SlowBullet();
            Destroy(gameObject);
        }
    }
}
