using UnityEngine;

public class Takahito_PlayerController : MonoBehaviour
{
    //ほかのスクリプト呼び出し
    private Takahito_StatusController statusController;

    //プレイヤーステータス
    private int playerHp = 100;
    private int cost = 8;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        statusController = GameObject.Find("StatusSystem").GetComponent<Takahito_StatusController>();
    }

    // Update is called once per frame
    void Update()
    {
        statusController.PlayerStatus(playerHp, cost);
    }

    public void HpDecrease(int attack)
    {
        playerHp -= attack;
    }

    public void costDecrease(int useCost)
    {
        cost -= useCost;
    }

    public void costReset()
    {
        cost = 8;
    }

    public int costChack()
    {
        return cost;
    }
}
