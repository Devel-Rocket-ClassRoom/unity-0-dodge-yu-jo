using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class GuidedBullet : MonoBehaviour
{
    public float speed = 4f;
    private Rigidbody rigidBody;
    private Transform target;
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        GameObject go = GameObject.FindWithTag("Player");
        target = go.transform;

        Destroy(gameObject, 3f);
    }
    void Update()
    {
        this.transform.LookAt(target);
        rigidBody.linearVelocity = transform.forward * speed * GameManager.slowBulletSpeedMultiplier;

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            player.TakeDamaged();
            Destroy(gameObject);
        }
    }
}
