using UnityEngine;

// 今は使っておりません！！！！

public class HSBar : MonoBehaviour
{

    // バーの移動速度
    public float barSpeed = 5.0f;

    void Start()
    {
        Application.targetFrameRate = 120;
    }

    void Update()
    {
        // ノーツを前方（-Z方向）に移動させる
        transform.position -= transform.right * Time.deltaTime * barSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(this.gameObject);
    }



}
