using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class CoinBehaviour : MonoBehaviour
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
            CollectCoin();
        }
    }

    public void CollectCoin()
    {
        if (collected) return;
        collected = true;
        animator.SetTrigger("Collected");
        ScoreManager.GetInstance().AddScore(1);
        StartCoroutine(DestroyParent());
    }

    private IEnumerator DestroyParent()
    {
        yield return new WaitForSeconds(2.0f);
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
