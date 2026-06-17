using Assets.Scripts;
using UnityEngine;

public class HSNotesGenerator : MonoBehaviour
{
    public GameObject notes;

    // span 0.5f , maxSpawn 32 で４分音符８小節
    private float span = 0.5f;              // 生成速度(bpm120)
    private int maxSpawn = 32;              // 最大ノーツの生成個数

    // span 0.25f , maxSpawn 64 で ８分音符８小節
    //private float span = 0.25f;
    //private int maxSpawn = 64;

    private float delta = 0;        // 時間カウントの初期化
    private int spawnCount = 0;     // ノーツの生成数の初期化

    void Start()
    {

    }

    void Update()
    {
        if(spawnCount >= maxSpawn)
        {
            return;
        }

        // 時間カウント
        this.delta += Time.deltaTime;

        // spanの値によって生成速度が変わる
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

            // いまtorimaには rnotesdata.binary16 の 添え字が入ってます
            int torima = (int)RNotesData.Binary16;
            // bool型に変えたい
            if (torima == 1) 
            {
                // ここでノーツを生成する
            }
            else
            {
                // ここはなにもしない　とりあえず書いています
            }

}
    }
}
