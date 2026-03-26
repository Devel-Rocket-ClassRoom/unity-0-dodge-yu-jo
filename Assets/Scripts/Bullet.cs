using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 8f;
    private Rigidbody rigidBody;
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();

        Destroy(gameObject, 3f);
    }
    private void Update()
    {
        rigidBody.linearVelocity = transform.forward * speed * GameManager.slowBulletSpeedMultiplier;

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            player.TakeDamaged();
        }
    }
}
