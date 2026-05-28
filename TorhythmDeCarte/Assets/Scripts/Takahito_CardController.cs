using UnityEngine;
using UnityEngine.UIElements;

public class Takahito_CardController : MonoBehaviour
{
    //ほかのスクリプト呼び出し
    private Takahito_HandController handController;
    private Takahito_PlayerController playerController;
    private Takahito_EnemyController enemyController;

    //親の情報を入れる変数
    Transform cardParent;
    private Vector3 offset;
    private bool isDragging = false;
    Vector3 pos;

    //テスト
    bool isEnter = false;
    string tagName = "";
    private int cost = 2;
    private string Ptag = "player";
    private string Etag = "enemy";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        handController = GameObject.Find("Hand").GetComponent<Takahito_HandController>();
        playerController = GameObject.Find("Player").GetComponent<Takahito_PlayerController>();
        enemyController = GameObject.Find("Enemy").GetComponent<Takahito_EnemyController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //マウスのドラッグ操作
    private void OnMouseDown()
    {
        //現在地を保存
        pos = transform.position;
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - mousePosition;
        isDragging = true;
    }

    private void OnMouseDrag()
    {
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
            if(Ptag == tagName)
            {
                Debug.Log("バフ");
                useCost();
                buff();
                handController.myListPosition(this.gameObject);
                cardDestroy();
            }else if(Etag == tagName)
            {
                Debug.Log("攻撃");
                useCost();
                attack();
                handController.myListPosition(this.gameObject);
                cardDestroy();
            }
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
    private bool costCheck()
    {
        if (playerController.costChack() <= 0)
        {
            return false;
        }
        return true;
    }

    //コスト使用
    private void useCost()
    {
        playerController.costDecrease(cost);
    }

    //カード削除
    private void cardDestroy()
    {
        Destroy(this.gameObject);
    }

    private void attack()
    {
        enemyController.HpDecrease(5);
    }

    private void buff()
    {
        playerController.DefenseUp(5);
    }
    /*自分用ここまで*/

}
