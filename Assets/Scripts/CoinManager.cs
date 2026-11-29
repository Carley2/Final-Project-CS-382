using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public TMP_Text coinText;

    private int coinsCollected = 0;

    public int totalCoins = 3;

    void Start()
    {
        UpdateCoinText();
    }

    public void CollectCoin()
    {
        coinsCollected++;

        UpdateCoinText();

        Debug.Log("Coins Collected: " +
            coinsCollected + "/" + totalCoins);
    }

    void UpdateCoinText()
    {
        if (coinText != null)
        {
            coinText.text = coinsCollected +
                " / " + totalCoins;
        }
    }
}
