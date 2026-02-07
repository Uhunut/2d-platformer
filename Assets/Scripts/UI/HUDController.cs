using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    public TMP_Text hpText;
    public TMP_Text coinText;

    public void SetHP(int hp)
    {
        hpText.text = "HP: " + hp;
    }

    public void SetCoins(int coins)
    {
        coinText.text = "Coins: " + coins;
    }
}
