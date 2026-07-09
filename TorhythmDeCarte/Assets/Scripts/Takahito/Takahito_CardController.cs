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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //他スクリプトを宣言
        //battleContolre = GameObject.Find("BattleSystem").GetComponent<Takahito_BattleContolre>();
        //enemyController = battleContolre.test();
        //playerController = battleContolre.test2();
        //handController = GameObject.Find("Hand").GetComponent<Takahito_HandController>();
        //playerController = GameObject.Find("Player").GetComponent<Takahito_PlayerController>();
        //enemyController = GameObject.Find("Enemy").GetComponent<Takahito_EnemyController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Awake()
    {
        int s = Random.Range(0, 32);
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
        SpriteRenderer image = this.GetComponent<SpriteRenderer>();
        switch (type) {
            case "ATK":
                image.sprite = sprite[0];
                break;

            case "DEF":
                image.sprite = sprite[1];
                break;

            default:
                image.sprite = sprite[2];
                break;
        }
    }
    private void ChangeCardImage()
    {
        this.Type = "DEF";
        SpriteRenderer image = this.GetComponent<SpriteRenderer>();
        image.sprite = sprite[1];
        Invoke("CardArrangeCards", 0.5f);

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
