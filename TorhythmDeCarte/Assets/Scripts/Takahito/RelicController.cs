using Assets.Scripts;
using UnityEngine;
using UnityEngine.UI;

public class RelicController : MonoBehaviour
{
    private string Name;
    private string Effect;

    private Button relicButton;
    private void Awake()
    {
        relicButton = GetComponent<Button>();
        //Debug.Log(relicButton);
        relicButton.onClick.AddListener(HpUp);
    }

    public void SetRelic(string getName, string getEffect)
    {
        this.Name = getName;
        this.Effect = getEffect;

        //relicButton.onClick.RemoveAllListeners();
        

        //relicButton.onClick.AddListener(() => { SendMessage(Effect, null, SendMessageOptions.DontRequireReceiver); });
        //Debug.Log(relicButton.onClick.GetType());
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
