using System.Collections.Generic;
using NUnit.Framework.Interfaces;
using UnityEngine;

public class TurtleEnemyBehaviour : MonoBehaviour
{
    public float moveSpeed;
    public float rotationSpeed;
    public int moveMode;

    public List<Vector3> intrestPoints;
    private float intrestPointDistanceThreshold = 0.3f;
    private int currentTargetIndex = 0;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float distanceToTarget = Vector3.Distance(transform.position, intrestPoints[GetActualTargetIndex()]);
        if (distanceToTarget < intrestPointDistanceThreshold)
        {
            currentTargetIndex++;
        }
        Move(intrestPoints[GetActualTargetIndex()]);
    }

    private void Move(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        direction.y = 0;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }

    private int GetActualTargetIndex()
    {
        int result = 0;
        switch(moveMode){
            case 0:
                result = currentTargetIndex % intrestPoints.Count;
                break;
            case 1:
                if (currentTargetIndex < intrestPoints.Count)
                {
                    result = currentTargetIndex;
                }
                else
                {
                    // count how many rounds the enemy did as for now
                    // the first one is the entire length of the path
                    // the following round has (path length - 1) length
                    int rounds = ((currentTargetIndex - intrestPoints.Count) / (intrestPoints.Count - 1)) + 1;
                    bool forward = rounds % 2 == 0;
                    int actualRoundIndex = (currentTargetIndex - intrestPoints.Count) % (intrestPoints.Count - 1);
                    if (forward)
                    {
                        result = 1 + actualRoundIndex;
                    }
                    else
                    {
                        result = intrestPoints.Count - 2 - actualRoundIndex;
                    }
                }
                break;
        }
        return result;
    }

    public void TakeHit()
    {
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerController>()?.TakeDamage(1);
        }
    }
}
