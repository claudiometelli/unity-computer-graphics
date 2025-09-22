using UnityEngine;

public class PlayerAttackTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("TurtleEnemy"))
        {
            HandleEnemyCollision(other);
        }
        else if (other.CompareTag("DestroyableBox"))
        {
            HandleBoxCollision(other);
        }
        else if (other.CompareTag("Coin"))
        {
            HandleCoinCollision(other);
        }
    }

    void HandleBoxCollision(Collider boxCollider)
    {
        DestroyableBoxBehaviour box = boxCollider.GetComponent<DestroyableBoxBehaviour>();
        if (box != null)
        {
            box.TakeHit();
        }
    }

    void HandleEnemyCollision(Collider enemyCollider)
    {
        TurtleEnemyBehaviour enemy = enemyCollider.GetComponent<TurtleEnemyBehaviour>();
        if (enemy != null)
        {
            enemy.TakeHit();
        }
    }

    void HandleCoinCollision(Collider coinCollider)
    {
        CoinBehaviour coin = coinCollider.GetComponent<CoinBehaviour>();
        if (coin != null)
        {
            coin.CollectCoin();
        }
    }
}
