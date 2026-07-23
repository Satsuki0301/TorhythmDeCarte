using Assets.Scripts;
using Unity.VisualScripting;
using UnityEditor.Tilemaps;
using UnityEngine;

public class HSNotesGenerator : MonoBehaviour
{
    [SerializeField] protected GameObject notes;
    [SerializeField] protected notes notesData;

    [SerializeField] private Takahito_BattleContollre TBC;

    private int num = 7;

    private float span = 0.125f;    // 生成速度
    private float delta = 0;        // 時間カウントの初期化
    private int spawnCount = 0;     // ノーツの生成数の初期化

    private int measure;       // 最大生成個数16個の定数

    private int roop;       // 何回処理を行うか
    private int cardNum;    // カードを何枚使ったかを入れるやつ

    private bool rhythm;
    private int rCount = 16;

    void Start()
    {
        roop = 1;
        // カードを何枚使ったか

        cardNum = 2;
        measure = 16;

        int random = Random.Range(1, notesData.dataArray[num].Levelnum);
        //Debug.Log(random);

        //num = 10;
    }

    void Update()
    {

        // ２週目以降できません
        // １週しかできないよ


        cardNum = TBC.RhythmUseCard();
        //Debug.Log("cardNum" + cardNum);

        // cardNum に応じて処理の回数を変更
        if (roop <= cardNum)
        {
            if (spawnCount >= measure)
            {
                roop++;
                spawnCount = 0;

                //num = 22;
            }

            // 時間カウント
            this.delta += Time.deltaTime;

            // spanの値によって生成速度が変わる
            if (this.delta > this.span)
            {   

                this.delta = 0f;

                spawnCount++;

                if (rCount == 0)
                {
                    rCount = 16;
                }

                rhythm = (bool)notesData.dataArray[0].GetType().GetProperty($"Binary{rCount}").GetValue(notesData.dataArray[num]);

                rCount--;

                if (rhythm == true)
                {
                    // ここでノーツを生成する
                    GameObject go = Instantiate(notes);
                    go.transform.position = new Vector3(10, 0, 0);
                } // if rhythm == true

            } // if delta > span

        } // if roop <= cardNum

    } // update

    public int Num()
    {
        return num;
    }

    public int CardNum()
    {
        return cardNum;
    }

}
