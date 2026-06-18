using Assets.Scripts;
using Unity.VisualScripting;
using UnityEditor.Tilemaps;
using UnityEngine;

public class HSNotesGenerator : MonoBehaviour
{
    public GameObject notes;

    public notes notesData;

    private float span = 0.125f;    // 生成速度
    private int maxSpawn;           // 最大生成個数

    private float delta = 0;        // 時間カウントの初期化
    private int spawnCount = 0;     // ノーツの生成数の初期化

    private bool rhythm;
    private int i = 16;

    void Start()
    {
        maxSpawn = notesData.dataArray[0].Truenumber;      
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

            spawnCount++;

            if (i == 0)
            {
                i = 16;
            }

            rhythm = (bool)notesData.dataArray[0].GetType().GetProperty($"Binary{i}").GetValue(notesData.dataArray[0]);
            i--;

            if (rhythm == true)
            {
                // ここでノーツを生成する
                GameObject go = Instantiate(notes);
                go.transform.position = new Vector3(10, 0, 0);
            }

        }
    }
}
