using UnityEngine;
using Random = UnityEngine.Random;

public class CardController : MonoBehaviour
{
    //ほかのスクリプト呼び出し
    private BattleContollre battleController;

    [SerializeField] private Card cardData;

    //カード位置の保存変数
    private Vector3 offset;
    private bool isDragging = false;
    private GameObject obj;
    private Vector3 pos;


    //テスト用
    private bool isEnter = false;
    private string tagName = "";
    private int cost = 0;
    private int maxPower = 0;
    private int minPower = 0;
    private int level = 0;
    private string cardType = "";
    private string attackType = "";
    private const string pTag = "player";
    private const string eTag = "enemy";
    

    //カードイラストのリスト
    [SerializeField] private Sprite[] costSprite = new Sprite[9];
    [SerializeField] private Sprite[] damageMaxOneSprite = new Sprite[10];
    [SerializeField] private Sprite[] damageMaxTenSprite = new Sprite[10];
    [SerializeField] private Sprite[] damageMinOneSprite = new Sprite[10];
    [SerializeField] private Sprite[] damageMinTenSprite = new Sprite[10];
    [SerializeField] private Sprite[] attackSprite = new Sprite[3];
    [SerializeField] private Sprite[] guardSprite = new Sprite[3];
    [SerializeField] private Sprite[] substrateSprite = new Sprite[2];

    //各イラストのSpriteRenderer
    [SerializeField] private SpriteRenderer costSR = new SpriteRenderer();
    [SerializeField] private SpriteRenderer damageMaxOneSR = new SpriteRenderer();
    [SerializeField] private SpriteRenderer damageMaxTenSR = new SpriteRenderer();
    [SerializeField] private SpriteRenderer damageMinOneSR = new SpriteRenderer();
    [SerializeField] private SpriteRenderer damageMinTenSR = new SpriteRenderer();
    [SerializeField] private SpriteRenderer attackSR = new SpriteRenderer();
    [SerializeField] private SpriteRenderer substrateSR = new SpriteRenderer();

    //固定数値,固定TypeName
    private const string cardTypeATK = "ATK";
    private const string cardTypeDEF = "DEF";
    private const string cardSubTypeAll = "All";
    private const string cardSubTypeSingle = "Single";
    private const string cardSubTypeDouble = "Double";
    private const float test = 0.5f;
    private Vector2 baseSizeCollider2D = new Vector2(7, 10);
    private int sizeUpYCollider2D = 3;
    private Vector2 baseOffesetCollider2D = new Vector2(0, 0);
    private int offesetUpYCollider2D = -1;




    private void Awake()
    {
        //カードデータからランダムにカードを作る
        int s = Random.Range(0, 64);
        cost = cardData.dataArray[s].Cost;
        maxPower = cardData.dataArray[s].Maxattack;
        minPower = cardData.dataArray[s].Minattack;
        level = cardData.dataArray[s].Rhythmlevel;
        cardType = cardData.dataArray[s].Cardtype;
        attackType = cardData.dataArray[s].Subtype;
        //カードタイプごとにイラストを変化させる
        CardType(cardType);
    }

    //カードタイプごとのイラスト変化
    private void CardType(string type)
    {
        switch (type)
        {
            case cardTypeATK:
                substrateSR.sprite = substrateSprite[0];
                break;

            case cardTypeDEF:
                substrateSR.sprite = substrateSprite[1];
                break;

            default:
                Debug.Log("エラー");
                break;
        }

        //最大のアタックの数値と最小のアタックの数値、コストのイラストをスクリプトで管理
        MaxOneSprite();
        MaxTenSprite();
        MinOneSprite();
        MinTenSprite();
        CostSprite();
        AttackSprite();
    }

    //最大アタックの１の位のイラスト
    private void MaxOneSprite()
    {
        int surplus = maxPower % 10;

        damageMaxOneSR.sprite = damageMaxOneSprite[surplus];
    }

    //最大アタックの10の位のイラスト
    private void MaxTenSprite()
    {
        int maxDivide = maxPower / 10;

        damageMaxTenSR.sprite = damageMaxTenSprite[maxDivide];
    }

    //最小アタックの１の位のイラスト
    private void MinOneSprite()
    {
        int minSurplus = minPower % 10;

        damageMinOneSR.sprite = damageMinOneSprite[minSurplus];
    }

    //最小アタックの１０の位のイラスト
    private void MinTenSprite()
    {
        int minDivide = minPower / 10;

        damageMinTenSR.sprite = damageMinTenSprite[minDivide];
    }

    //コストのイラスト
    private void CostSprite()
    {
        costSR.sprite = costSprite[cost];
    }

    //カードの攻撃タイプごとにイラストを変化
    private void AttackSprite()
    {
        switch (attackType)
        {
            case cardSubTypeAll:
                attackSR.sprite = attackSprite[0];
                return;
            case cardSubTypeDouble:
                attackSR.sprite = attackSprite[1];
                return;
            case cardSubTypeSingle:
                attackSR.sprite = attackSprite[2];
                return;

        }
    }

    private void GuardSprite()
    {
        switch (attackType)
        {
            case cardSubTypeAll:
                attackSR.sprite = guardSprite[0];
                return;
            case cardSubTypeDouble:
                attackSR.sprite = guardSprite[1];
                return;
            case cardSubTypeSingle:
                attackSR.sprite = guardSprite[2];
                return;

        }
    }

    //マウスを重ねたらカードを上げる
    private void OnMouseEnter()
    {
        GetComponent<BoxCollider2D>().size = new Vector2(baseSizeCollider2D.x, baseSizeCollider2D.y + sizeUpYCollider2D); 
        GetComponent<BoxCollider2D>().offset = new Vector2(baseOffesetCollider2D.x, baseOffesetCollider2D.y + offesetUpYCollider2D); 
        this.transform.localPosition = new Vector3(pos.x, pos.y+test,pos.z);
        battleController.MenuActive(cost,level,attackType);
    }

    //マウスが離れたらもとに戻す
    private void OnMouseExit()
    {
        GetComponent<BoxCollider2D>().size = baseSizeCollider2D;
        GetComponent<BoxCollider2D>().offset = baseOffesetCollider2D;
        this.transform.localPosition = new Vector3(pos.x, pos.y, pos.z);
        battleController.MenuActive();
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

                ChangeCardImage();
                return;
            }

            //カードを持つ
            else
            {
                //現在地を保存
                //pos = transform.position;
                Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                offset = transform.position - mousePosition;
                isDragging = true;
                Debug.Log(cost);
                Debug.Log(maxPower);
                Debug.Log(minPower);

            }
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
        //カードを触っているかつコストが足りていたら
        if (isEnter && CostCheck())
        {
            //プレイヤーにカードを使用
            if(pTag == tagName && cardType == cardTypeDEF)
            {
                Debug.Log("バフ");
                BuffCardUse();
                CardDestroy();
            //敵にカードを使用
            }else if(eTag == tagName && cardType == cardTypeATK)
            {
                Debug.Log("攻撃");
                if (attackType == cardSubTypeAll)
                {
                    AttackAllCardUse();
                }
                else if (attackType == cardSubTypeSingle || attackType == cardSubTypeDouble)
                {
                    AttackCardUse();
                }
                else
                {
                    Debug.Log("エラー");
                }
                CardDestroy();
            }
            //エラー
            else
            {
                Debug.Log("エラー");
            }

        }
        //コストが足りてない
        else if (!CostCheck())
        {
            battleController.CostOverText();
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
        obj = collision.gameObject; 
    }

    //カードがキャラクターから離れた時
    private void OnTriggerExit2D(Collider2D collision)
    {
        isEnter = false;
        tagName = null;
        obj = null;
    }

    /*自分用(private)*/
    private void BuffCardUse()
    {
        //battleControllerのスクリプト呼び出し
        //バフカードの値を渡す
        battleController.BuffCardUse(cost, maxPower, minPower, level, attackType, cardType, this.gameObject);
    }

    //カード削除
    private void CardDestroy()
    {
        if (cardType == cardTypeDEF)
        {
            cardType = cardTypeATK;
        }
        Destroy(this.gameObject);
    }

    //コストチェック
    private bool CostCheck()
    {
        //コストが足りているか
        return battleController.CostChack(this.cost);
    }

    //コスト使用 カードの使用
    private void AttackAllCardUse()
    {
        //battleControllerのスクリプト呼び出し
        //アタックカードの値を渡す
        battleController.CardUse(cost, maxPower, minPower, level, attackType, cardType, this.gameObject);
    }

    //コスト使用 カードの使用
    private void AttackCardUse()
    {
        //battleControllerのスクリプト呼び出し
        //アタックカードの値を渡す
        battleController.CardUse(cost, maxPower, minPower, level, attackType, cardType, obj ,this.gameObject);
    }

    private void ChangeCardImage()
    {
        if(this.cardType == cardTypeATK)
        {
            this.cardType = cardTypeDEF;
            substrateSR.sprite = substrateSprite[1];
            GuardSprite();
            return;
        }
        else if(this.cardType == cardTypeDEF)
        {
            this.cardType = cardTypeATK;
            substrateSR.sprite = substrateSprite[0];
            AttackSprite();
            return;
        }
        

    }

   
    /*自分用ここまで*/

    public void StartSet(BattleContollre battleController)
    {
        this.battleController = battleController;
    }

    public void PositionSet(Vector3 vector3)
    {
        pos = vector3;
    }

}
