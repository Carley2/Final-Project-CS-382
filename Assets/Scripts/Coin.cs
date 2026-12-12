
using UnityEngine;

public class Coin : MonoBehaviour
{
    private bool collected = false;

    public AudioClip coinSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return;

        if (collision.CompareTag("Player"))
        {
            collected = true;

            // Play coin collection sound
            if (coinSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    coinSound,
                    transform.position
                );
            }

            CoinManager coinManager =
                FindObjectOfType<CoinManager>();

            if (coinManager != null)
            {
                coinManager.CollectCoin();
            }

            Destroy(gameObject);
        }
    }
}
