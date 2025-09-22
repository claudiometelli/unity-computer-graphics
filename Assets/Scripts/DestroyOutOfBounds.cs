using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float topXBound = 15.0f;
    private float lowerXBound = -15.0f;
    private float topYBound = 10.0f;

    void Update()
    {
        bool conditions = transform.position.x < lowerXBound || transform.position.x > topXBound || transform.position.y > topYBound;
        if (conditions)
        {
            Destroy(gameObject);
        }
    }
}
