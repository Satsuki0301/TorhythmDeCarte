using TMPro;
using UnityEngine;

public class SpeedSetting : MonoBehaviour
{

    [SerializeField] protected GameObject notes;

    private float span = 0.125f;         // 生成速度
    private float delta;        // 時間カウントの初期化

    public float notesSpeed;
    //[SerializeField] TextMeshProUGUI speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // 時間カウント
        this.delta += Time.deltaTime;

        // spanの値によって生成速度が変わる
        if (this.delta > this.span)
        {
            this.delta = 0f;

            GameObject go = Instantiate(notes);
            go.transform.position = new Vector3(10, 3, 0);
            
        }

    }

    public float Speed()
    {
        Debug.Log(notesSpeed);
        return notesSpeed;
    }

}
