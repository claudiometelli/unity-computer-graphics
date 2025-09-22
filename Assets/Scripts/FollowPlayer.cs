using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset = new Vector3(0, 4, -5);

    void Start()
    {
        gameObject.transform.rotation = Quaternion.Euler(15, 0, 0);
    }

    
    void LateUpdate()
    {
        gameObject.transform.position = player.transform.position + offset;
    }
}
