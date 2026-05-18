using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI winText;

    void Start()
    {
        winText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (GameObject.FindGameObjectsWithTag("Coin").Length == 0)
        {
            winText.gameObject.SetActive(true);
            winText.text = "You Win!";
        }
    }
}