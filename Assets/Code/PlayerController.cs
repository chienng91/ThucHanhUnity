using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Config")]
    public float speed = 20.0f;
    public float turnSpeed = 10.0f;

    private Rigidbody rb;
    private Vector3 spawnPoint;
    private float currentSpeed;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        spawnPoint = transform.position;
        currentSpeed = speed;
    }

    void FixedUpdate()
    {
        float moveVertical = Input.GetAxis("Vertical");
        float moveHorizontal = Input.GetAxis("Horizontal");

        if (moveVertical != 0)
        {
            float rotation = moveHorizontal * turnSpeed * Time.fixedDeltaTime;
            Quaternion turnRotation = Quaternion.Euler(0f, rotation, 0f);
            rb.MoveRotation(rb.rotation * turnRotation);
        }
            
        Vector3 moveDirection = transform.forward * moveVertical;
        rb.AddForce(moveDirection * speed, ForceMode.Acceleration);
    }

    public void ResetToSpawn()
    {
        transform.position = spawnPoint;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}