using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class Takahito_StatusController : MonoBehaviour
{
    //テキストのオブジェクト
    [SerializeField] private TextMeshProUGUI playerHPText;
    [SerializeField] private TextMeshProUGUI playerDefenseText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI deckLogText;
    [SerializeField] private TextMeshProUGUI useCardText;
    [SerializeField] private Slider enemyHpUI;

    //テキストに表示する変数
    private int playerHP = 0;
    private int playerDefense = 0;
    private int cost = 0;
    private int deckLogNumber = 0;

    private float useCardtime = 2.0f;
    private string CardMessage = "";
    private string usedCardMessage = "";
    private string useCardMessage = "カードを使用した";

    private int enemyHp = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    //テキストの更新
    void Update()
    {
        playerHPText.text = "HP: " + playerHP;
        playerDefenseText.text = playerDefense.ToString();
        costText.text = cost.ToString();
        deckLogText.text = deckLogNumber.ToString();
        useCardText.text = CardMessage;
        enemyHpUI.value = enemyHp;
    }

    /*呼び出し用*/
    //プレイヤーのHPとコストの更新
    public void PlayerStatus(int HP, int cost, int defense)
    {
        this.playerHP = HP;
        this.cost = cost;
        this.playerDefense = defense;
    }

    public void EnemyHp(int enemyMaxHp, int enemyHp)
    {
        this.enemyHp = enemyHp;
        enemyHpUI.maxValue = enemyMaxHp;
    }

    //使ったカード(捨てた)の枚数の更新
    public void DeckLog(int deckLogNumber)
    {
        this.deckLogNumber = deckLogNumber;
        //カードを使ったことを表示2秒後に空白にする
        CardMessage = useCardMessage;
        Invoke("MessageTextReset", useCardtime);
    }


    /*呼び出し用ここまで*/

    /*自分用*/
    //メッセージのリセット
    private void MessageTextReset()
    {
        CardMessage = usedCardMessage;
    }
    /*自分用ここまで*/
}
