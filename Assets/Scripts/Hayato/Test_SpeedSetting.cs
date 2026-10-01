using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test_SpeedSetting : MonoBehaviour
{
    private float notesSpeed = 8.0f;
    [SerializeField] TextMeshProUGUI speed;

    void Update()
    {

        if (notesSpeed > 12.0f)
        {
            notesSpeed = 12.0f;
        }
        else if (notesSpeed < 4.0f)
        {
            notesSpeed = 4.0f;
        }
        speed.text = notesSpeed.ToString("F1");
    }

    public void SpeedUp()
    {
        notesSpeed += 0.2f;
    }
    public void SpeedDown()
    {
        notesSpeed -= 0.2f;
    }

    public float Speed()
    {
        return notesSpeed;
    }
}
