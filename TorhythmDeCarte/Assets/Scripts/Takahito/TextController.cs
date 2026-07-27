using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using UnityEngine.XR;

public class TextController : MonoBehaviour
{
    public class RelicList
    {
        public int relicId { get; }
        public string relicName { get; }
        public Sprite sprite { get; }
        public string relicEffect { get; }

        public RelicList(int relicId, string relicName, Sprite sprite, string relicEffect)
        {
            this.relicName = relicName;
            this.sprite = sprite;
            this.relicEffect = relicEffect;
        }
    }

    //テキストのオブジェクト
    [SerializeField] private TextMeshProUGUI playerHPText;
    [SerializeField] private TextMeshProUGUI playerDefenseText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI deckLogText;
    [SerializeField] private TextMeshProUGUI useCardText;
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private Canvas relicList;
    [SerializeField] private Image relicImage;
    [SerializeField] private GameObject menu;
    [SerializeField] private TextMeshProUGUI menuText;
    //[SerializeField] private TMP_SpriteAsset test;

    [SerializeField] private RelicController relicController;

    //テキストに表示する変数
    private int playerHP = 0;　//プレイヤーのHP
    private int playerDefense = 0; //プレイヤーの防御力
    private int cost = 0;　//プレイヤーのコスト
    private int deckLogNumber = 0; //使ったカードの枚数
    private int gold = 0;

    //テキストに表示する文字
    private string hpTemplateText = "HP:"; //HPのテキスト 
    private string defenseTemplateText = "防御力:"; //防御力のテキスト
    private string goldTemplateText = "<sprite=0>"; //所持金のテキスト
    private string templateText = "<sprite=0>";

    private float useCardtime = 2.0f; //カードを使ったことをテキストに表示する時間
    private string cardMessage = ""; //カードを使ったこと表示するテキスト
    //固定のテキスト
    private string useCardMessage = "カードを使用した"; //カードを使った時に表示するテキストの変数

    private int spriteIndex = 1;

    /*呼び出し用*/
    //スタートのプレイヤーのHP、防御、コスト、ゴールドの更新
    public void StartSetText(int Hp,  int df, int cs, int gl)
    {
        this.playerHP = Hp;
        this.cost = cs;
        this.playerDefense = df;
        this.gold = gl;
        //playerHPText.spriteAsset = test;
        playerHPText.text = templateText + playerHP;
        playerDefenseText.text = templateText + playerDefense;
        costText.text = cs.ToString();
        goldText.text = templateText + gold;
    }

    //HPの更新
    public void PlayerHp(int HP)
    {
        this.playerHP = HP;
        playerHPText.text = hpTemplateText + playerHP;
    }

    //防御の更新
    public void PlayerDefense(int defense)
    {
        this.playerDefense = defense;
        playerDefenseText.text = defenseTemplateText + playerDefense;
    }

    //コストの更新
    public void PlayerCost(int cost)
    {
        this.cost = cost;
        costText.text = cost.ToString();
    }

    //ゴールドの更新
    public void GoldUp(int gl)
    {
        this.gold = gl;
        goldText.text = goldTemplateText + gold;
    }

    public void GetRelic(Sprite relicImage, string relicName ,string relicEffect, int relicCount, BattleContollre battleContollre)
    {
        Image relic = Instantiate(this.relicImage, new Vector3(110*relicCount, 860, 0), Quaternion.identity, relicList.transform);
        this.relicImage.sprite = relicImage;
        relicController.SetRelic(relicName, relicEffect, battleContollre);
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

    public void MenuSet(int maxpower, int minpower)
    {
        menu.SetActive(true);
        menuText.text = "max" + maxpower +"min" +minpower;
    }

    public void MenuSet(string Effect)
    {
        menu.SetActive(true);
        menuText.text = Effect;
    }

    public void MenuSet()
    {
        menu.SetActive(false);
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
