using UnityEngine;

public class HSNotesGenerator : MonoBehaviour
{
    public GameObject notes;

    // ここは???からspanとmaxSpawn を呼び出す、HSJudgeのmaxNotes をexcel配列からlengthで設定する
    // excelに"0.5f"と書いた???を32個用意してもらう　←　全部4分音符の場合のやつ
    // "0.25f"と書いた???を64個用意してもらう ← 全部8分音符のやつ

    // excel.csvファイルのデータ（例えば32768）を2進数に直すシステムと、1が立ってる場所で音符を発生させる


    // span 0.5f , maxSpawn 32 で４分音符８小節
    float span = 0.5f;
    int maxSpawn = 32;

    // span 0.25f , maxSpawn 64 で ８分音符８小節
    //float span = 0.25f;
    //int maxSpawn = 64;

    float delta = 0;

    int spawnCount = 0;

    int roop = 0;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(spawnCount >= maxSpawn)
        {
            return;
        }


        this.delta += Time.deltaTime;

        if (this.delta > this.span)
        {
            this.delta = 0f;
            GameObject go = Instantiate(notes);
            go.transform.position = new Vector3(10, 0, 0);

            spawnCount++;

            // ここにquicksheetからデータをもらって1,0により分岐(if)
            // １だったら、ノーツを流して
            // ０だったら、ノーツを流さない　分岐により時間を変えればいけそう
            // 16ビットなので、16分音符がベースになるのですが、
            // 全部16分音符だったらspan=0.125fでいけるように、なんかがんばれ



        }
    }
}
