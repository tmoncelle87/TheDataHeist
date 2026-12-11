using UnityEngine;

public class CoinScript : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Coin touched by: " + collision.name);

        PlayerController player = collision.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            Debug.Log("Coin collected!");

            player.AddScore(1);
            AudioManager.Instance?.PlayCoinCollect();
            Destroy(gameObject);
        }
    }


}