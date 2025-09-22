using System;
using UnityEngine;

public class CrownBehaviour : MonoBehaviour
{
    private bool collected = false;

    private Animator animator;
    private AudioSource audioSource;
    public AudioClip rewardSound;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CollectCrown();
        }
    }

    public void CollectCrown()
    {
        if (collected) return;
        collected = true;
        animator.SetTrigger("Collected");
        PlayRewardSound();
        FindFirstObjectByType<PlayerController>().Win();
    }

    public void DestroyParent()
    {
        Destroy(transform.parent.gameObject);
    }

    public void PlayRewardSound()
    {
        if (audioSource != null && rewardSound != null)
        {
            audioSource.PlayOneShot(rewardSound);
        }
    }
}
