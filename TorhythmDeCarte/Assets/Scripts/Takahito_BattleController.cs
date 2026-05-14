using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Takahito_BattleContolre : MonoBehaviour
{
    /*
     * ‚â‚é‚±‚Æ
     * ƒ^[ƒ“‚Ì”»’è
     * HP‚Ì‘Œ¸
     * 
     */
    [SerializeField] Button turnButton;
    private Takahito_DeckController deckController;
    private Takahito_HandController handController;

    private Takahito_EnemyController enemyController;
    private int drawInt; 



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        turnButton.onClick.AddListener(turnManagement);
        deckController = GameObject.Find("Deck").GetComponent<Takahito_DeckController>();
        handController = GameObject.Find("Hand").GetComponent<Takahito_HandController>();
        enemyController = GameObject.Find("Enemy").GetComponent<Takahito_EnemyController>();
        //DeckController = GetComponent<Takahito_DeckController>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            deckController.TurnStartHand(1);
            //handController.CallArrangeCards();
        }
    }

    private void turnManagement()
    {
        Debug.Log("ƒ^[ƒ“I—¹");
        Debug.Log("©•ª‚ÌUŒ‚");
        Debug.Log("èD‚Ì”jŠü");
        handController.TurnEnd();
        Debug.Log("‘Šè‚ÌUŒ‚");
        enemyController.Attack();
        drawInt = 4;
        deckController.TurnStartHand(drawInt);
        
        
    }


}
