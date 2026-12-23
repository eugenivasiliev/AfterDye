using UnityEngine;

public class Temporary : MonoBehaviour
{
    [SerializeField] private float duration;

    void Update()
    {
        duration -= Time.deltaTime;

        if(duration < 0.0f) Destroy(gameObject);
    }
}
