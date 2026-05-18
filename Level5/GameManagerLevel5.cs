using UnityEngine;
using TMPro;

public class GameManagerLevel5 : MonoBehaviour
{
    public TextMeshProUGUI winText;

    private int coinsCollected = 0;

    void Start()
    {
        winText.gameObject.SetActive(false);
    }

    public void AddCoin()
    {
        coinsCollected++;

        if (coinsCollected >= 5)
        {
            winText.gameObject.SetActive(true);
            winText.text = "You Win!";
        }
    }
}