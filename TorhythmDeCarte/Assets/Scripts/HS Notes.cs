using UnityEngine;

public class HSNotesScripts : MonoBehaviour
{
    // ノーツの移動速度
    public float notesSpeed = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 60;       
    }

    // Update is called once per frame
    void Update()
    {
        // ノーツを前方（-Z方向）に移動させる
        transform.position -= transform.right * Time.deltaTime * notesSpeed;
    }

}
