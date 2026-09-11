using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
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
    private string AType = "";
    private string SType = "";
    private const string Ptag = "player";
    private const string Etag = "enemy";
    

    //カードイラストのリスト
    [SerializeField] private Sprite[] costSprite = new Sprite[9];
    [SerializeField] private Sprite[] damageMaxOneSprite = new Sprite[10];
    [SerializeField] private Sprite[] damageMaxTenSprite = new Sprite[10];
    [SerializeField] private Sprite[] damageMinOneSprite = new Sprite[10];
    [SerializeField] private Sprite[] damageMinTenSprite = new Sprite[10];
    [SerializeField] private Sprite[] attackSprite = new Sprite[3];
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
    private const float invokeDelay = 0.5f;
    private const string cardTypeATK = "ATK";
    private const string cardTypeDEF = "DEF";
    private const string cardSubTypeAll = "All";
    private const string cardSubTypeSingle = "Single";
    private const string cardSubTypeDouble = "Double";
    private const string scriptName = "CardArrangeCards";
    private const float test = 0.5f;

    private void Awake()
    {
        int s = Random.Range(0, 31);
        cost = cardData.dataArray[s].Cost;
        maxPower = cardData.dataArray[s].Maxattack;
        minPower = cardData.dataArray[s].Minattack;
        level = cardData.dataArray[s].Rhythmlevel;
        AType = cardData.dataArray[s].Cardtype;
        SType = cardData.dataArray[s].Subtype;
        CardType(AType);
    }

    public void StartSet(BattleContollre battleController)
    {
        this.battleController = battleController;
    }

    public void PositionSet(Vector3 vector3)
    {
        pos = vector3;
    }

    //マウスを重ねたらカードを上げる
    private void OnMouseEnter()
    {
        this.transform.localPosition = new Vector3(pos.x, pos.y+test,pos.z);
        battleController.MenuActive(level,SType);
    }

    //マウスが離れたらもとに戻す
    private void OnMouseExit()
    {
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
                if (AType == cardTypeATK)
                {
                    ChangeCardImage();
                    battleController.BackChangeCard();
                    return;
                }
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
            if(Ptag == tagName && AType == cardTypeDEF)
            {
                Debug.Log("バフ");
                AttackCardUse(obj);
                DefenseUp();
                CardDestroy();
            //敵にカードを使用
            }else if(Etag == tagName && AType == cardTypeATK)
            {
                Debug.Log("攻撃");
                //AttackCardUse(obj);
                if (SType == cardSubTypeAll)
                {
                    AttackCardUse();
                }
                else if (SType == cardSubTypeSingle || SType == cardSubTypeDouble)
                {
                    AttackCardUse(obj);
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
        obj = collision.gameObject;
        Debug.Log(collision.gameObject + "付いた");
        
    }

    //カードがキャラクターから離れた時
    private void OnTriggerExit2D(Collider2D collision)
    {
        isEnter = false;
        tagName = null;
        obj = null;
        Debug.Log("離れた");
    }

    /*自分用(private)*/
    //コストチェック
    private bool CostCheck()
    {
        //コストが足りているか
        return battleController.CostChack();
    }

    //コスト使用 カードの使用
    private void AttackCardUse(GameObject Obj)
    {
        //battleControllerのスクリプト呼び出し
        //アタックカードの値を渡す
        battleController.CardUse(cost, maxPower, minPower, level, SType, AType, obj ,this.gameObject);
    }
    //コスト使用 カードの使用
    private void AttackCardUse()
    {
        //battleControllerのスクリプト呼び出し
        //アタックカードの値を渡す
        battleController.CardUse(cost, maxPower, minPower, level, SType, AType, this.gameObject);
    }

    private void BuffCardUse()
    {
        //battleControllerのスクリプト呼び出し
        //バフカードの値を渡す
        battleController.BuffCardUse(cost, maxPower, minPower, level, SType, AType, this.gameObject);
    }

    private void CardArrangeCards()
    {
        battleController.CollArrangeCards();
    }

    //カード削除
    private void CardDestroy()
    {
        if (AType == cardTypeDEF)
        {
            AType = cardTypeATK;
        }
        Destroy(this.gameObject);
    }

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
    private void ChangeCardImage()
    {
        if(this.AType == cardTypeATK)
        {
            this.AType = cardTypeDEF;
            substrateSR.sprite = substrateSprite[1];
            Invoke(scriptName, invokeDelay);
            return;
        }
        else if(this.AType == cardTypeDEF)
        {
            this.AType = cardTypeATK;
            substrateSR.sprite = substrateSprite[0];
            Invoke(scriptName, invokeDelay);
            return;
        }
        

    }

    //最大アタックの１の位のイラスト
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
    private void AttackSprite()
    {
        switch (SType)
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

    /*テスト用*/
    private void DefenseUp()
    {
        battleController.DefenseUp(this.maxPower);
    }
    /*テスト用ここまで*/
    /*自分用ここまで*/

}
