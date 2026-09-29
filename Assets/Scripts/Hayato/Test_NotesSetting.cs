using UnityEngine;

public class Test_NotesSetting : MonoBehaviour
{
    //private Test_SpeedSetting TSS;

    private float changeSpeed = 10.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // フレームレートは120
        Application.targetFrameRate = 120;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKey)
        {
            //changeSpeed = TSS.Speed();
            changeSpeed = 5.0f;
        }

        transform.position -= transform.right * Time.deltaTime * changeSpeed;
    }
}
