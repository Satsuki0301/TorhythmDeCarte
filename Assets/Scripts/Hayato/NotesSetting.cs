using UnityEngine;
using UnityEngine.UI;

public class NotesSetting : MonoBehaviour
{
    // ノーツの移動速度
    private float notesSpeed = 5.0f;

    void Start()
    {
        // フレームレートは120
        Application.targetFrameRate = 120;

    }

    void Update()
    {

        // ノーツを前方（-Z方向）に移動させる
        transform.position -= transform.right * Time.deltaTime * notesSpeed;
    }

}
