using System.Collections;
using UnityEngine;

public class SpearBehaviour : MonoBehaviour
{
    public int spearType;
    private static Vector3 direction = new Vector3(0f, 1f, 0f);
    private float speed = 10.0f;

    void Update()
    {
        transform.Translate(direction * Time.deltaTime * speed);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(DestroySpear());
        }
    }

    private IEnumerator DestroySpear()
    {
        yield return new WaitForSeconds(0.1f);
        Destroy(gameObject);
    }
}
