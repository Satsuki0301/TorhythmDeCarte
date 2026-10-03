using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextController : MonoBehaviour
{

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
    private int playerGuard = 0; //プレイヤーの防御力
    private int playerAttack = 0; //プレイヤーの攻撃力
    private int cost = 0;　//プレイヤーのコスト
    private int costMax = 0;　//プレイヤーの最大コスト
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
    public void StartSetText(int hp,  int gd, int atk, int cs, int gl)
    {
        this.playerHP = hp;
        this.playerGuard = gd;
        this.playerAttack = atk;
        this.cost = cs;
        this.costMax = cs;
        this.gold = gl;
        playerHPText.text = templateText + playerHP;
        playerGuardText.text = templateText + playerGuard;
        costText.text = cs.ToString() + "/" + costMax;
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
        this.playerGuard = guard;
        playerGuardText.text = templateText + playerGuard;
    }

    //コストの更新
    public void PlayerCost(int cost)
    {
        this.cost = cost;
        costText.text = cost.ToString()+ "/" + costMax;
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
        if(playerAttack > 0)
        {
            switch (SType)
            {
                case "All":
                    cardEffectText.text = "cost" + cost + "\n" + "level" + level + "\n" + "全体攻撃" + "\n" + "ダメージUP" + playerAttack;
                    return;
                case "Single":
                    cardEffectText.text = "cost" + cost + "\n" + "level" + level + "\n" + "単体攻撃" + "\n" + "ダメージUP" + playerAttack;
                    return;
                case "Double":
                    cardEffectText.text = "cost" + cost + "\n" + "level" + level + "\n" + "2回攻撃" + "\n" + "ダメージUP" + playerAttack;
                    return;
            }
        }
        else
        {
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
