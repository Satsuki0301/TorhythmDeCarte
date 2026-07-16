using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Takahito_CardController : MonoBehaviour
{
    //ほかのスクリプト呼び出し
    private Takahito_BattleContollre battleController;

    [SerializeField] private Card cardData;

    private List<int> maxPowerCards = new List<int>();
    private List<int> minPowerCards = new List<int>();
    private List<int> levelCards = new List<int>(); 

    //カード位置の保存変数
    private Vector3 offset;
    private bool isDragging = false;
    private Vector3 pos;

    //テスト用
    private bool isEnter = false;
    private string tagName = "";
    private int cost = 0;
    private int maxPower = 0;
    private int minPower = 0;
    private int level = 0;
    private string Type = "";
    private const string Ptag = "player";
    private const string Etag = "enemy";
    

    //カードイラストのリスト
    [SerializeField] private Sprite[] sprite = new Sprite[3];
    [SerializeField] private Sprite[] costSprite = new Sprite[9];
    [SerializeField] private Sprite[] damageMaxOneSprite = new Sprite[10];
    [SerializeField] private Sprite[] damageMaxTenSprite = new Sprite[10];
    [SerializeField] private Sprite[] damageMinOneSprite = new Sprite[10];
    [SerializeField] private Sprite[] damageMinTenSprite = new Sprite[10];
    [SerializeField] private Sprite[] substrateSprite = new Sprite[2];

    [SerializeField] private SpriteRenderer costSR = new SpriteRenderer();
    [SerializeField] private SpriteRenderer damageMaxOneSR = new SpriteRenderer();
    [SerializeField] private SpriteRenderer damageMaxTenSR = new SpriteRenderer();
    [SerializeField] private SpriteRenderer damageMinOneSR = new SpriteRenderer();
    [SerializeField] private SpriteRenderer damageMinTenSR = new SpriteRenderer();
    [SerializeField] private SpriteRenderer substrateSR = new SpriteRenderer();

    private void Awake()
    {
        int s = Random.Range(0, 31);
        cost = cardData.dataArray[s].Cost;
        maxPower = cardData.dataArray[s].Maxattack;
        minPower = cardData.dataArray[s].Minattack;
        level = cardData.dataArray[s].Rhythmlevel;
        Type = cardData.dataArray[s].Cardtype;
        CardType(Type);
    }

    public void StartSet(Takahito_BattleContollre battleController)
    {
        this.battleController = battleController;
    }

    //マウスのドラッグ操作
    private void OnMouseDown()
    {
        //左クリックしたとき
        if (Input.GetMouseButtonDown(0))
        {
            //カードの種類がATKで、カードチェンジが可能な場合はカードを変更する
            if (battleController.IsChangeCard())
            {
                if (Type == "ATK")
                {
                    ChangeCardImage();
                    return;
                }
            }
            //カードを持つ
            else
            {
                //現在地を保存
                pos = transform.position;
                Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                offset = transform.position - mousePosition;
                isDragging = true;
                Debug.Log(cost);
                Debug.Log(maxPower);
                Debug.Log(minPower);

            }
        }
        //右クリックしたとき
        else if (Input.GetMouseButtonDown(1))
        {
        }
    }

    private void OnMouseDrag()
    {
        //マウスをドラックしている間
        if (isDragging)
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = mousePosition + offset;
        }
    }

    private void OnMouseUp()
    {
        if (isEnter && CostCheck())
        {
            //プレイヤーにカードを使用
            if(Ptag == tagName && Type == "DEF")
            {
                Debug.Log("バフ");
                AttackCardUse();
                DefenseUp();
                //handController.MyListPosition(this.gameObject);
                CardDestroy();
            //敵にカードを使用
            }else if(Etag == tagName && Type == "ATK")
            {
                Debug.Log("攻撃");
                //test();
                AttackCardUse();
                //Attack();
                //handController.MyListPosition(this.gameObject);
                CardDestroy();
            }
            //エラー
            else
            {
                Debug.Log("Error");
                Debug.Log(tagName);
            }

        }
        //カードを元の位置に戻す
        transform.position = pos;
        isDragging = false;
    }

    //カードがキャラクターに当たっているか
    private void OnTriggerEnter2D(Collider2D collision)
    {
        isEnter = true;
        //当たったオブジェクトのタグを取得
        tagName = collision.gameObject.tag;
    }

    //カードがキャラクターから離れた時
    private void OnTriggerExit2D(Collider2D collision)
    {
        isEnter = false;
    }

    /*自分用(private)*/
    //コストチェック
    private bool CostCheck()
    {
        //コストが足りているか
        return battleController.CostChack();
    }

    //コスト使用 カードの使用
    private void AttackCardUse()
    {
        //battleControllerのスクリプト呼び出し
        battleController.CardUse(cost, maxPower, minPower, level, this.gameObject);
    }

    private void BuffCardUse()
    {
        //battleControllerのスクリプト呼び出し
        battleController.CardUse(cost, maxPower, minPower, level, this.gameObject);
    }

    //カード削除
    private void CardDestroy()
    {
        if (Type == "DEF")
        {
            Type = "ATK";
        }
        Destroy(this.gameObject);
    }

    private void CardType(string type)
    {
        switch (type)
        {
            case "ATK":
                substrateSR.sprite = substrateSprite[0];
                break;

            case "DEF":
                substrateSR.sprite = substrateSprite[1];
                break;

            default:
                Debug.Log("エラー");
                break;
        }
        //Debug.Log(maxPower);

        MaxOneSprite();
        MaxTenSprite();
        MinOneSprite();
        MinTenSprite();
        CostSprite();
    }
    private void ChangeCardImage()
    {
        this.Type = "DEF";
        SpriteRenderer image = this.GetComponent<SpriteRenderer>();
        image.sprite = sprite[1];
        Invoke("CardArrangeCards", 0.5f);

    }

    //マックスパワーの１の位のイラスト
    private void MaxOneSprite()
    {
        int surplus = maxPower % 10;

        damageMaxOneSR.sprite = damageMaxOneSprite[surplus];

        //switch (surplus)
        //{
        //    case 0:
        //        damageMaxOneSR.sprite = damageMaxOneSprite[surplus];
        //        break;
        //    case 1:
        //        damageMaxOneSR.sprite = damageMaxOneSprite[surplus];
        //        break;
        //    case 2:
        //        damageMaxOneSR.sprite = damageMaxOneSprite[surplus];
        //        break;
        //    case 3:
        //        damageMaxOneSR.sprite = damageMaxOneSprite[surplus];
        //        break;
        //    case 4:
        //        damageMaxOneSR.sprite = damageMaxOneSprite[surplus];
        //        break;
        //    case 5:
        //        damageMaxOneSR.sprite = damageMaxOneSprite[surplus];
        //        break;
        //    case 6:
        //        damageMaxOneSR.sprite = damageMaxOneSprite[surplus];
        //        break;
        //    case 7:
        //        damageMaxOneSR.sprite = damageMaxOneSprite[surplus];
        //        break;
        //    case 8:
        //        damageMaxOneSR.sprite = damageMaxOneSprite[surplus];
        //        break;
        //    case 9:
        //        damageMaxOneSR.sprite = damageMaxOneSprite[surplus];
        //        break;
        //    default:
        //        Debug.Log("エラー");
        //        break;
        //}
    }

    //マックスパワーの10の位のイラスト
    private void MaxTenSprite()
    {
        int maxDivide = maxPower / 10;

        damageMaxTenSR.sprite = damageMaxTenSprite[maxDivide];
    }

    //最小パワーの１の位のイラスト
    private void MinOneSprite()
    {
        int minSurplus = minPower % 10;

        damageMinOneSR.sprite = damageMinOneSprite[minSurplus];
    }

    //最小パワーの１０の位のイラスト
    private void MinTenSprite()
    {
        int minDivide = minPower / 10;

        damageMinTenSR.sprite = damageMinTenSprite[minDivide];
    }

    private void CostSprite()
    {
        costSR.sprite = costSprite[cost];
    }

    /*テスト用*/
    private void CardArrangeCards()
    {
        battleController.CollArrangeCards();
    }

    private void Attack()
    {
        //Debug.Log(enemyController);

        //int s = enemyController.test2();
        //Debug.Log(s);
        //enemyController.HpDecrease(power);

        //このターン使ったカードの攻撃力とリズムレベルをリストにする
        maxPowerCards.Add(this.maxPower);
        minPowerCards.Add(this.minPower);
        levelCards.Add(this.level);
        Debug.Log(maxPowerCards.Count);
    }

    private void DefenseUp()
    {
        battleController.DefenseUp(this.maxPower);
    }

    private void ListReset()
    {
        maxPowerCards.Clear();
        minPowerCards.Clear();
        levelCards.Clear();
    }
    /*テスト用ここまで*/
    /*自分用ここまで*/

}
