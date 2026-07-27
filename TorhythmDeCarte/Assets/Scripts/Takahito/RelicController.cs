using Assets.Scripts;
using UnityEngine;
using UnityEngine.UI;

public class RelicController : MonoBehaviour
{
    private string Name;
    private string Effect;

    public void SetRelic(string getName, string getEffect)
    {
        this.Name = getName;
        this.Effect = getEffect;
        Debug.Log(Effect);

        EffectSwitch(Effect);

        //relicButton.onClick.RemoveAllListeners();
        

         //SendMessage(getEffect, null, SendMessageOptions.DontRequireReceiver);
        //Debug.Log(relicButton.onClick.GetType());
    }

    private void OnMouseEnter()
    {
        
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
        Debug.Log("HP‚ªã‚ª‚Á‚½‹C‚ª‚·‚é");
    }

    private void AttackUp()
    {
        Debug.Log("UŒ‚—Í‚ª‚ ‚ª‚Á‚½‹C‚ª‚·‚é");
    }
}
