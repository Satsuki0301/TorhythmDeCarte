using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test_SpeedSetting : MonoBehaviour
{
    private float notesSpeed = 8.0f;
    [SerializeField] TextMeshProUGUI speed;

    void Update()
    {

        if (notesSpeed > 14.0f)
        {
            notesSpeed = 14.0f;
        }
        else if (notesSpeed < 6.0f)
        {
            notesSpeed = 6.0f;
        }
        speed.text = notesSpeed.ToString("F1");
    }

    public void Decide()
    {
        //RunManager.Instance.NotesSpeed = notesSpeed;
        Debug.Log("RunManager‚Ö‚Ì“o˜^‚ªŠ®—¹‚µ‚Ü‚µ‚½I notesSpeed‚Í" + notesSpeed);
    }

    public void SpeedUpS()
    {
        notesSpeed += 0.1f;
    }

    public void SpeedUpL()
    {
        notesSpeed += 1.0f;
    }

    public void SpeedDownS()
    {
        notesSpeed -= 0.1f;
    }

    public void SpeedDownL()
    {
        notesSpeed -= 1.0f;
    }

    //public float Speed()
    //{

    //    return notesSpeed;
    //}
}
