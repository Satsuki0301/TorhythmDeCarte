using Assets.Scripts;
using NUnit.Framework.Internal;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;

public class RelicController : MonoBehaviour
{
    private BattleContollre battleContoller;
    private string Name;
    private string Effect;

    public void SetRelic(string getName, string getEffect, BattleContollre battleContoller)
    {
        this.Name = getName;
        this.Effect = getEffect;
        this.battleContoller = battleContoller;
        Debug.Log(Effect);

        EffectSwitch(Effect);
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

        }
    }

    private void HpUp()
    {
        Debug.Log("HPが上がった気がする");
    }

    private void AttackUp()
    {
        Debug.Log("攻撃力があがった気がする");
    }
}
