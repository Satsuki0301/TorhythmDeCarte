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
        //Debug.Log(Effect);

        //EffectSwitch(Effect);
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

    private void EffectSwitch(string effect)
    {
        switch (effect)
        {
            case "HpUp":
                HpUp();
                break;
            case "AttackUp":
                AttackUp();
                break;
            case "CostUp":
                CostUp();
                break;
            case "GuardUp":
                GuardUp();
                break;

        }
    }

    private void HpUp()
    {
        RunManager.Instance.PlayerHp += relicInt;
    }

    private void AttackUp()
    {
        RunManager.Instance.PlayerAttackReset += relicInt;
    }

    private void CostUp()
    {
        RunManager.Instance.CostReset += relicInt;
    }

    private void GuardUp()
    {
        RunManager.Instance.PlayerGuardReset += relicInt;
    }
}
