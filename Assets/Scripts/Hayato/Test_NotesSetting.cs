using UnityEngine;

public class Test_NotesSetting : MonoBehaviour
{

    [SerializeField] private Test_SpeedSetting TSS;

    private float changeSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        TSS = FindFirstObjectByType<Test_SpeedSetting>();

        // フレームレートは120
        Application.targetFrameRate = 120;
    }

    // Update is called once per frame
    void Update()
    {
        changeSpeed = TSS.Speed();
        transform.position -= transform.right * Time.deltaTime * changeSpeed;
    }
}
