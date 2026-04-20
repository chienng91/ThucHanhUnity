using UnityEngine;
using System.Collections;

public class BounceTrap : MonoBehaviour
{
    [Header("BouncesTrap Config")]
    public float bounceForce = 100f;
    public float delayBeforeReset = 3f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();
            PlayerController playerScript = collision.gameObject.GetComponent<PlayerController>();

            if (playerRb != null)
            {

                playerRb.AddForce(transform.up * bounceForce, ForceMode.Impulse);

                Debug.Log(" Đã hất tung Player!");
                StartCoroutine(DelayedReset(playerScript));
            }
        }
    }
    IEnumerator DelayedReset(PlayerController player) //IEnumerator  là 1 interface kết hợp với Coroutine để thực hiện tác vụ không đồ bộ trì hoãn
    {
        // Đợi trong X giây
        yield return new WaitForSeconds(delayBeforeReset);

        player.ResetToSpawn();
        Debug.Log("Đã hất lên và đưa về điểm xuất phát!");
    }

}
