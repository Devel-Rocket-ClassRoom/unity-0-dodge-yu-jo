using UnityEngine;

public class Rotator : MonoBehaviour
{
    public float rotationSpeed = 60f;

    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        GameManager.StopBuffTimer = 0;
    }
    void Update()    
    {
        if (GameManager.StopBuffTimer <= 0)
        {
            transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
        }
    }
    public void ChangeRotationApply()
    {
        rotationSpeed *= -1f;
    }
}
