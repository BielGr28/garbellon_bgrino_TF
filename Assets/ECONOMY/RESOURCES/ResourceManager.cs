using TMPro;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// MANAGES LOGIC for both resources (XP & Coins)
/// </summary>

public class ResourceManager : MonoBehaviour
{
    private int playerXP; //saves player run xp amount
    private int playerCoins; //saves player run coins amount.
    [SerializeField] private int maxCoins = 30;

    [Header("Text Display")]
    [SerializeField] private TextMeshProUGUI[] resourceFlowPrefab; //XP-Coin
    private Transform flowXPSlot, flowCoinSlot;
    [SerializeField] private TextMeshProUGUI gameCoinText;
    [SerializeField] private TextMeshProUGUI maxCoinText;


    void Awake()
    {
        flowXPSlot = GameObject.Find("FlowXPSlot").transform;
        flowCoinSlot = GameObject.Find("FlowCoinSlot").transform;
        maxCoinText.gameObject.SetActive(false);
        playerCoins = 0; playerXP = 0;
    }
    void Update()
    {
        gameCoinText.text = TotalRunCoins().ToString();
        DisplayMaxCoinText();
    }

    public void AddXP(int amount) //Called when player gain xp
    {
        playerXP += amount;
    }
    public void AddCoins(int amount) //Called when player loot coins
    {
        playerCoins += amount;
        playerCoins = Mathf.Clamp(playerCoins, 0, maxCoins);
    }


    public int TotalRunXP() //Returns total XP value from current run
    {
        return playerXP;
    }
    public int TotalRunCoins() //Returns total coins value from current run
    {
        return playerCoins;
    }


    public void ResetXP(int amount) //Decreases xp total (can be used in lvl-up)
    {
        playerXP -= amount;
    }
    public void ResetCoins(int amount) //decreases coin total (can be used for buying)
    {
        playerCoins -= amount;
    }
    

    public void EventResetCoins(int amount) //Called on event failed, used to reset previous coins
    {
        playerCoins = amount;
    }


    public void XpFlowDisplayer(int income) //Displays xp gained by player in text
    {
        TextMeshProUGUI incomeDisplay1 = Instantiate(resourceFlowPrefab[0]);
        incomeDisplay1.transform.SetParent(flowXPSlot, false);
        incomeDisplay1.text = "+" + income.ToString();
    }
    public void CoinFlowDisplayer(int income) //Displays coins gained by player in text
    {
        if(playerCoins < maxCoins)
        {
            TextMeshProUGUI incomeDisplay1 = Instantiate(resourceFlowPrefab[1]);
            incomeDisplay1.transform.SetParent(flowCoinSlot, false);
            incomeDisplay1.text = "+" + income.ToString();
        }
        else if (playerCoins == maxCoins)
        {
            TextMeshProUGUI incomeDisplay1 = Instantiate(resourceFlowPrefab[1]);
            incomeDisplay1.transform.SetParent(flowCoinSlot, false);
            incomeDisplay1.text = "+0";
        }
    }
    private void DisplayMaxCoinText()
    {
        if(playerCoins == maxCoins)
        {
            maxCoinText.gameObject.SetActive(true);
        }
        else
        {
            maxCoinText.gameObject.SetActive(false);
        }
    }
}
