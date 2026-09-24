using UnityEngine;
using UnityEngine.UI;

public class NotesSetting : MonoBehaviour
{

    [SerializeField] private SpriteRenderer image;
    private Color32 a = new (255, 0, 0, 255); // 攻撃の色
    private Color32 b = new (0, 0, 255, 255); // 防御の色

    [SerializeField] private HSNotesGenerator NG;

    // ノーツの移動速度
    private float notesSpeed = 5.0f;

    void Start()
    {
        // フレームレートは120
        Application.targetFrameRate = 120;

    }

    void Update()
    {

        //image.color = NG.Color();

        // ノーツを前方（-Z方向）に移動させる
        transform.position -= transform.right * Time.deltaTime * notesSpeed;
    }

}
