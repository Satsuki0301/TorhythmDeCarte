using UnityEngine;

public class HSNotesScripts : MonoBehaviour
{
    // ノーツの移動速度
    public float notesSpeed = 5.0f;

    void Start()
    {
        Application.targetFrameRate = 120;       
    }

    // Update is called once per frame
    void Update()
    {
        // ノーツを前方（-Z方向）に移動させる
        transform.position -= transform.right * Time.deltaTime * notesSpeed;
    }

    // deleteBarに触れたら notes を消滅させる
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(this.gameObject);
    }

}
