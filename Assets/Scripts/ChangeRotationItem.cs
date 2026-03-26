 using UnityEngine;

public class ChangeRotationItem : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameObject go = GameObject.FindWithTag("Level");
            go.GetComponent<Rotator>().ChangeRotationApply();
            Destroy(gameObject);
        }
    }
}
