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
    [SerializeField] Takahito_DeckController deckController;
    [SerializeField] Takahito_HandController handController;
    private int drawInt; 



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //DeckController = GetComponent<Takahito_DeckController>();
        turnButton.onClick.AddListener(turnManagement);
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

    void turnManagement()
    {
        Debug.Log("ƒ^[ƒ“I—¹");
        Debug.Log("©•ª‚ÌUŒ‚");
        Debug.Log("èD‚Ì”jŠü");
        Debug.Log("‘Šè‚ÌUŒ‚");
        drawInt = 4;
        deckController.TurnStartHand(drawInt);
        
        
    }


}
