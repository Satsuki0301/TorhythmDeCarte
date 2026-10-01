using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotesSetting : MonoBehaviour
{

    [SerializeField] private Test_SpeedSetting TSS;

    // ノーツの移動速度
    private float speedFloat = 8.0f;

    void Start()
    {
        TSS = FindFirstObjectByType<Test_SpeedSetting>();

        // フレームレートは120
        Application.targetFrameRate = 120;

    }

    void Update()
    {

        // ノーツを前方（-x方向）に移動させる
        transform.position -= transform.right * Time.deltaTime * speedFloat;
    }


}
