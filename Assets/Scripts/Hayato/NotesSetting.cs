using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotesSetting : MonoBehaviour
{

    [SerializeField] private SpeedSetting SS;

    // ノーツの移動速度
    //private float notesSpeed = 5.0f;
    //private float notesSpeed = 7.5f;
    private string speedText;
    private float speedFloat = 10.0f;

    void Start()
    {
        // フレームレートは120
        Application.targetFrameRate = 120;
        //speed = 

    }

    void Update()
    {

        //PPPPP();
        //Text();
        //Debug.Log(speedText);

        // ノーツを前方（-x方向）に移動させる
        transform.position -= transform.right * Time.deltaTime * speedFloat;
        //transform.position -= transform.right * Time.deltaTime * SS.Speed();
    }

    public float PPPPP()
    {
        Debug.Log(SS.Speed());
        return SS.Speed();
    }

}
