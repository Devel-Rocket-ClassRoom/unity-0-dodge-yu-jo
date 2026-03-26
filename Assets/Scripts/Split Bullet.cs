using UnityEngine;

public class SplitBullet : MonoBehaviour
{
    public float speed = 8f;
    private const float k_splitTime = 1f;
    private float splitTimer;
    public GameObject bulletPrefab;
    private Rigidbody rigidBody;
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        splitTimer = 0f;
    }
    private void Update()
    {
        rigidBody.linearVelocity = transform.forward * speed * GameManager.slowBulletSpeedMultiplier;

        splitTimer += Time.deltaTime;
        if(splitTimer > k_splitTime)
        {
            Instantiate(bulletPrefab, transform.position, transform.rotation);
            Instantiate(bulletPrefab, transform.position, transform.rotation * Quaternion.Euler(0, 30, 0));
            Instantiate(bulletPrefab, transform.position, transform.rotation * Quaternion.Euler(0, -30, 0));
            Destroy(gameObject);
        }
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
