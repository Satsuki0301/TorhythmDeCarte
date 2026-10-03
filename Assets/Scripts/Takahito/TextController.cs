using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    [SerializeField] private TextMeshProUGUI playerGuardText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI useCardText;
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private Canvas relicList;
    [SerializeField] private Image relicImage;
    [SerializeField] private GameObject cardEffect;
    [SerializeField] private TextMeshProUGUI cardEffectText;
    //[SerializeField] private TMP_SpriteAsset test;

    [SerializeField] private RelicController relicController;

    //テキストに表示する変数
    private int playerHP = 0;　//プレイヤーのHP
    private int playerDefense = 0; //プレイヤーの防御力
    private int cost = 0;　//プレイヤーのコスト
    private int gold = 0;

    //テキストに表示する文字
    private string templateText = "<sprite=0>";

    private string cardMessage = ""; //カードを使ったこと表示するテキスト
    //固定のテキスト
    private string useCardMessage = "カードを使用した"; //カードを使った時に表示するテキストの変数
    private string costOverMessage = "コストが足りない"; //カードを使った時に表示するテキストの変数

    //遅延に関する変数
    private Sequence seq;
    private float interval = 2f;

    /*呼び出し用*/
    //スタートのプレイヤーのHP、防御、コスト、ゴールドの更新
    public void StartSetText(int Hp,  int gd, int cs, int gl)
    {
        this.playerHP = Hp;
        this.cost = cs;
        this.playerDefense = gd;
        this.gold = gl;
        //playerHPText.spriteAsset = test;
        playerHPText.text = templateText + playerHP;
        playerGuardText.text = templateText + playerDefense;
        costText.text = cs.ToString() + "/8";
        goldText.text = templateText + gold;
    }

    //HPの更新
    public void PlayerHp(int Hp)
    {
        this.playerHP = Hp;
        playerHPText.text = templateText + playerHP;
    }

    //防御の更新
    public void PlayerGurad(int guard)
    {
        this.playerDefense = guard;
        playerGuardText.text = templateText + playerDefense;
    }

    //コストの更新
    public void PlayerCost(int cost)
    {
        this.cost = cost;
        costText.text = cost.ToString()+"/8";
    }

    //ゴールドの更新
    public void GoldUpdete(int gl)
    {
        this.gold = gl;
        goldText.text = templateText + gold;
    }

    public void GetRelic(Sprite relicImage, string relicName ,string relicEffect,int relicInt, int relicCount, BattleContollre battleContollre)
    {
        Image relic = Instantiate(this.relicImage, new Vector3(110 * (relicCount + 1), 850, 0), Quaternion.identity, relicList.transform);
        relic.sprite = relicImage;
        relicController.SetRelic(relicName, relicEffect,relicInt, battleContollre);
    }

    //使ったカードの効果を一定時間で空白に戻す
    public void UseCardNull()
    {
        //カードを使ったことを表示2秒後に空白にする
        cardMessage = useCardMessage;
        useCardText.text = cardMessage;
        seq?.Kill();
        seq = DOTween.Sequence();
        seq.AppendInterval(interval);
        seq.AppendCallback(() => MessageTextReset());
        seq.Play();
    }

    public void CostOverText()
    {
        cardMessage = costOverMessage;
        useCardText.text = cardMessage;
        seq?.Kill();
        seq = DOTween.Sequence();
        seq.AppendInterval(interval);
        seq.AppendCallback(() => MessageTextReset());
        seq.Play();
    }

    //カードにカーソルが乗っている時にコスト、レベル、攻撃パターンを表示
    public void MenuSet(int cost ,int level, string SType)
    {
        cardEffect.SetActive(true);
        switch (SType)
        {
            case "All":
                cardEffectText.text = "cost" + cost + "\n" + "level" + level + "\n" + "全体攻撃";
                return;
            case "Single":
                cardEffectText.text = "cost" + cost + "\n" + "level" + level + "\n" + "単体攻撃";
                return;
            case "Double":
                cardEffectText.text = "cost" + cost + "\n" + "level" + level + "\n" + "2回攻撃";
                return;
        }
        

    }

    //レリックの効果を表示
    public void MenuSet(string Effect)
    {
        cardEffect.SetActive(true);
        cardEffectText.text = Effect;
    }

    //カードにカーソルが外れた時にコスト、レベル、攻撃パターンを非表示
    public void MenuSet()
    {
        cardEffect.SetActive(false);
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
