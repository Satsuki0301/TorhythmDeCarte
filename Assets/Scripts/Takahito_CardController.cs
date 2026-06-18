using UnityEngine;
using UnityEngine.UIElements;

public class Takahito_CardController : MonoBehaviour
{
    //ほかのスクリプト呼び出し
    private Takahito_HandController handController;
    private Takahito_PlayerController playerController;
    private Takahito_EnemyController enemyController;

    [SerializeField] private Card cardData;

    //カード位置の保存変数
    private Vector3 offset;
    private bool isDragging = false;
    Vector3 pos;

    //テスト用
    bool isEnter = false;
    string tagName = "";
    private int cost = 0;
    private int maxPower = 0;
    private int minPower = 0;
    private string Type = "";
    private string Ptag = "player";
    private string Etag = "enemy";

    //カードイラストのリスト
    [SerializeField] Sprite[] sprite = new Sprite[3];
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //他スクリプトを宣言
        handController = GameObject.Find("Hand").GetComponent<Takahito_HandController>();
        playerController = GameObject.Find("Player").GetComponent<Takahito_PlayerController>();
        enemyController = GameObject.Find("Enemy").GetComponent<Takahito_EnemyController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Awake()
    {
        int s = Random.Range(1, 32);
        cost = cardData.dataArray[s].Cost;
        maxPower = cardData.dataArray[s].Maxattack;
        minPower = cardData.dataArray[s].Minattack;
        Type = cardData.dataArray[s].Cardtype;
        //リストからランダムにカードイラストを選ぶ
        //SpriteRenderer image = this.GetComponent<SpriteRenderer>();
        //image.sprite = sprite[Random.Range(0, sprite.Length)];
        cardType(Type);
    }

    //マウスのドラッグ操作
    private void OnMouseDown()
    {
        //現在地を保存
        pos = transform.position;
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - mousePosition;
        isDragging = true;
        Debug.Log(cost);
        Debug.Log(maxPower);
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
        if (isEnter && costCheck())
        {
            //プレイヤーにカードを使用
            if(Ptag == tagName && Type == "DEF")
            {
                Debug.Log("バフ");
                useCost();
                buff();
                handController.myListPosition(this.gameObject);
                cardDestroy();
            //敵にカードを使用
            }else if(Etag == tagName && Type == "ATK")
            {
                Debug.Log("攻撃");
                useCost();
                attack(this.maxPower);
                handController.myListPosition(this.gameObject);
                cardDestroy();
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
    private bool costCheck()
    {
        //コストが足りているか
        if (playerController.costChack() <= 0)
        {
            return false;
        }
        return true;
    }

    //コスト使用
    private void useCost()
    {
        //playerControllerのスクリプト呼び出し
        playerController.costDecrease(cost);
    }

    //カード削除
    private void cardDestroy()
    {
        Destroy(this.gameObject);
    }

    private void cardType(string type)
    {
        SpriteRenderer image = this.GetComponent<SpriteRenderer>();
        switch (type) {
            case "ATK":
                image.sprite = sprite[0];
                break;
            case "DEF":
                image.sprite = sprite[1];
                break;
        }
    }

    /*テスト用*/
    private void attack(int power)
    {
        enemyController.HpDecrease(power);
    }

    private void buff()
    {
        playerController.DefenseUp(5);
    }
    /*テスト用ここまで*/
    /*自分用ここまで*/

}
