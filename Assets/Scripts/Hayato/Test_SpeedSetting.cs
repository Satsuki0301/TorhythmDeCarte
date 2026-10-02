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
        speed.text = RunManager.Instance.NotesSpeed.ToString("F1");
    }

    public void SpeedUpS()
    {
        notesSpeed += 0.1f;
        RunManager.Instance.NotesSpeed = notesSpeed;
    }

    public void SpeedUpL()
    {
        notesSpeed += 1.0f;
        RunManager.Instance.NotesSpeed = notesSpeed;
    }

    public void SpeedDownS()
    {
        notesSpeed -= 0.1f;
        RunManager.Instance.NotesSpeed = notesSpeed;
    }

    public void SpeedDownL()
    {
        notesSpeed -= 1.0f;
        RunManager.Instance.NotesSpeed = notesSpeed;
    }

    public float Speed()
    {

        return notesSpeed;
    }
}
