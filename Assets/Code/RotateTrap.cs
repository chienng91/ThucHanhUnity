using UnityEngine;

public class RotateTrap : MonoBehaviour
{
    [Header("RotateTrap Config")]
    public Vector3 rotationSpeed = new Vector3(0, 30, 0); 

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.Self);
    }

    private void OnCollisionEnter(Collision collision) //OnCollisionEnter là hàm event funcion để phát hiện và xử lý va chạm
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();

            if (player != null)
            {
                player.ResetToSpawn(); 
                Debug.Log("Player đã va phải RotateTrap!");
            }
        }
    }
}

