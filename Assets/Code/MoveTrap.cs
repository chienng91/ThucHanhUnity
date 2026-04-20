using UnityEngine;

public class MoveTrap : MonoBehaviour
{
    [Header("MoveTrap Config")]
    public Transform pointA;
    public Transform pointB;
    public float speed = 30f;

    private Vector3 target;

    void Start()
    {
        target = pointB.position; 
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            target = (target == pointA.position) ? pointB.position : pointA.position;
        }
    }

    private void OnCollisionEnter(Collision collision) 
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();

            if (player != null)
            {
                player.ResetToSpawn();
                Debug.Log("Player đã va phải MoveTrap!");
            }
        }
    }
}
