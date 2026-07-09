using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class Takahito_TextController : MonoBehaviour
{
    //テキストのオブジェクト
    [SerializeField] private TextMeshProUGUI playerHPText;
    [SerializeField] private TextMeshProUGUI playerDefenseText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI deckLogText;
    [SerializeField] private TextMeshProUGUI useCardText;
    [SerializeField] private TextMeshProUGUI goldText;

    //テキストに表示する変数
    private int playerHP = 0;　//プレイヤーのHP
    private int playerDefense = 0; //プレイヤーの防御力
    private int cost = 0;　//プレイヤーのコスト
    private int deckLogNumber = 0; //使ったカードの枚数
    private int gold = 0;

    //テキストに表示する文字
    private string hpTemplateText = "HP:"; //HPのテキスト 
    private string defenseTemplateText = "防御力:"; //防御力のテキスト
    private string goldTemplateText = "所持金:"; //所持金のテキスト

    private float useCardtime = 2.0f; //カードを使ったことをテキストに表示する時間
    private string cardMessage = ""; //カードを使ったこと表示するテキスト
    //固定のテキスト
    private string useCardMessage = "カードを使用した"; //カードを使った時に表示するテキストの変数

    /*呼び出し用*/
    //プレイヤーのHPとコストの更新
    public void PlayerStatus(int HP, int cost, int defense)
    {
        this.playerHP = HP;
        this.cost = cost;
        this.playerDefense = defense;
        playerHPText.text = hpTemplateText + playerHP;
        playerDefenseText.text = defenseTemplateText + playerDefense;
        costText.text = cost.ToString();
    }

    public void PlayerHp(int HP)
    {
        this.playerHP = HP;
        playerHPText.text = hpTemplateText + playerHP;
    }

    public void PlayerDefense(int defense)
    {
        this.playerDefense = defense;
        playerDefenseText.text = defenseTemplateText + playerDefense;
    }

    public void PlayerCost(int cost)
    {
        this.cost = cost;
        costText.text = cost.ToString();
    }

    //使ったカード(捨てた)の枚数の更新
    public void DeckLog(int deckLogNumber)
    {
        this.deckLogNumber = deckLogNumber;
        deckLogText.text = deckLogNumber.ToString();
        //カードを使ったことを表示2秒後に空白にする
        cardMessage = useCardMessage;
        useCardText.text = cardMessage;
        Invoke("MessageTextReset", useCardtime);
    }

    public void GoldUp(int gl)
    {
        gold = gl;
        goldText.text = goldTemplateText + gold;
    }
    /*呼び出し用ここまで*/

    /*自分用*/
    //メッセージのリセット
    private void MessageTextReset()
    {
        cardMessage = "";
        useCardText.text = cardMessage;
    }
    /*自分用ここまで*/
}
