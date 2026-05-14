using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Takahito_StatusController : MonoBehaviour
{
    //テキストのオブジェクト
    [SerializeField] private TextMeshProUGUI playerHPText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI deckLogText;

    //テキストに表示する変数
    private int playerHP = 0;
    private int cost = 0;
    private int deckLogNumber = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        playerHPText.text = "HP: " + playerHP;
        costText.text = cost.ToString();
        deckLogText.text = deckLogNumber.ToString();
    }

    //呼び出し用
    //プレイヤーのHPとコストの更新
    public void PlayerStatus(int HP, int cost)
    {
        this.playerHP = HP;
        this.cost = cost;
    }

    //使ったカード(捨てた)の枚数の更新
    public void DeckLog(int deckLogNumber)
    {
        this.deckLogNumber = deckLogNumber;
    }
}
