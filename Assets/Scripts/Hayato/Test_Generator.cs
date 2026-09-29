using UnityEngine;

public class Test_Generator : MonoBehaviour
{
    [SerializeField] private GameObject testNotes;

    private float span = 0.125f;         // 生成速度
    private float delta;        // 時間カウントの初期化

    // Update is called once per frame
    void Update()
    {
        // 時間カウント
        this.delta += Time.deltaTime;

        // spanの値によって生成速度が変わる
        if (this.delta > this.span)
        {
            this.delta = 0f;

            GameObject go = Instantiate(testNotes);
            go.transform.position = new Vector3(10, 3, 0);
        }
    }
}
