using NUnit.Framework.Internal;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public class Takahito_EnemyController : MonoBehaviour, IDropHandler
{
    //呼び出し用
    private Takahito_PlayerController playerController;

    private int enemyHp = 0;
    private int enemyAttack = 5;

    //タグ
    private string tagName = "card";

    //テスト用
    private int intattack = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<Takahito_PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log("攻撃された");
        if (costCheck())
        {
            searchCard();
        }
        else
        {
            Debug.Log("コスト超過");
        }
       
    }

    //呼び出し用
    //敵の攻撃
    public void Attack()
    {
        if(playerController.defenseChack() <= 0)
        {
            playerController.HpDecrease(intattack);
        }
        else
        {
            playerController.defenseDecrease(intattack);
        }
        
    }

    /*自分用*/
    //ドロップされたカードを探す
    private void searchCard()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(tagName);

        GameObject searchTargetObj = objs
        .OrderBy(obj => Vector3.Distance(obj.transform.position, transform.position))
        .FirstOrDefault();

        //Debug.Log(searchTargetObj);
        searchTargetObj.GetComponent<Takahito_CardController>().useCard();
    }

    private bool costCheck()
    {
        if(playerController.costChack() <= 0)
        {
            return false;
        }
        return true;
    }
}
