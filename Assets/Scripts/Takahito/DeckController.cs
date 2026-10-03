using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

public class DeckController : MonoBehaviour
{
    //ほかのスクリプト呼び出し
    [SerializeField] private EnemyController enemyController;
    [SerializeField] private HandController handController;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private BattleContollre battleController;

    //カードコントローラーの宣言
    private CardController cardController;

    //保存用変数
    private GameObject drawCard;

    //オブジェクト
    [SerializeField] private GameObject cardObj;
    [SerializeField] private GameObject hand;

    //Excelデータ
    //[SerializeField] private ExcelExample excelExample;
    [SerializeField] private Card cardDate;

    //スタートに必要な変数
    private int startHands = 4;
    private const float cardSize = 0.2f;

    //カードの位置の変数
    private Vector3 cardPosition = new Vector3(100, 0, 0);

    //遅延をかける変数
    private float interval = 0.05f;
    private Sequence seq;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Debug.Log(tempmaster.dataArray[1].Hp);
        //deckList.Add();
        for (int i = 0; i < startHands; i++)
        {
            //カード生成
            drawCard = Spawn(i);
            drawCard.transform.localScale = new Vector2(cardSize, cardSize);
            //HandControllerのListに追加
            AddCard(drawCard);
        }
        //手札整理
        seq?.Kill();
        seq = DOTween.Sequence();
        seq.AppendInterval(interval);
        seq.AppendCallback(() =>ArrangeCards());
        seq.Play();
    }

    /*自分用(private)*/
    //カード生成
    private GameObject Spawn(int i)
    {
        GameObject card = Instantiate(cardObj, cardPosition, Quaternion.identity, hand.transform);
        //カードコントローラーに他スクリプトを渡す
        cardController = card.GetComponent<CardController>();
        cardController.StartSet(battleController);
        return card;
    }

    //HandControllerのListに追加の関数
    private void AddCard(GameObject cardObj)
    {
        handController.AddCards(cardObj);
    }

    //手札整理の関数
    private void ArrangeCards()
    {
        handController.CallArrangeCards();
    }
    /*自分用ここまで*/

    /*呼び出し用(public)*/
    //ターン開始時の手札配り
    public void TurnStartHand(int drawInt)
    {
        //Debug.Log("配る");
        for (int i = 0; i < drawInt; i++)
        {
            //カード生成
            drawCard = Spawn(i);
            drawCard.transform.localScale = new Vector2(cardSize, cardSize);
            //HandControllerのListに追加
            AddCard(drawCard);
        }

        //手札整理
        seq?.Kill();
        seq = DOTween.Sequence();
        seq.AppendInterval(interval);
        seq.AppendCallback(() => ArrangeCards());
        seq.Play();
    }
    /*呼び出し用ここまで*/
}
