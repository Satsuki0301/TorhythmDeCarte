using NUnit.Framework;
using UnityEngine;

public class Takahito_HandController : Takahito_BattleContolre
{
    /*
     * やること
     * カードを固定
     * カードを整理
     * 使う判定
     */

    //int childCanvase = 0;
    Transform parent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //parent = this.transform;
        //childCanvase = parent.childCount;
        //Debug.Log(parent.childCount);
        //ArrangeCards();
    }

    //手札の整理
    //public void ArrangeCards()
    //{
    //    //Debug.Log(childCanvase);
    //    for (int i = 0; i < parent.childCount; i++)
    //    {
    //        Transform child = parent.GetChild(i);
    //        //中心を0
    //        float center = (parent.childCount - 1) / 2.0f;
    //        //カードの間隔
    //        float interval = 150.0f;
    //        //カードの位置
    //        float x = (i - center) + interval;
    //        child.transform.localPosition = new Vector3(x, 0, 0);
    //    }
    //}


}
