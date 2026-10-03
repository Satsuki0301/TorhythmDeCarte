using UnityEngine;

public class RelicController : MonoBehaviour
{
    private BattleContollre battleContoller;
    private string Name;
    private string Effect;
    private int relicInt;

    public void SetRelic(string getName, string getEffect, int relicInt, BattleContollre battleContoller)
    {
        this.Name = getName;
        this.Effect = getEffect;
        this.relicInt = relicInt;
        this.battleContoller = battleContoller;
    }

    //マウスを重ねたらカードを上げる
    private void OnMouseEnter()
    {
        battleContoller.MenuActive(Effect);
    }

    //マウスが離れたらもとに戻す
    private void OnMouseExit()
    {
        battleContoller.MenuActive();
    }
}
