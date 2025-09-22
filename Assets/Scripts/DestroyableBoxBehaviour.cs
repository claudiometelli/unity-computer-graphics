using UnityEngine;

public class DestroyableBoxBehaviour : MonoBehaviour
{
    public GameObject destructionEffectPrefab;
    private BoxCollider boxCollider;
    private bool isPlayerContact = false;

    public void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
    }

    public void TakeHit()
    {
        GameObject destructionEffect = Instantiate(destructionEffectPrefab, transform.position, Quaternion.identity);
        ParticleSystem particleSystem = destructionEffect.GetComponent<ParticleSystem>();
        particleSystem.Play();
        Destroy(destructionEffect, particleSystem.main.duration + 0.1f);
        if (isPlayerContact)
        {
            FindFirstObjectByType<PlayerController>().ExitBoxCollision();
        }
        Destroy(gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerContact = true;
        }
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerContact = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerContact = false;
        }
    }
}

    

