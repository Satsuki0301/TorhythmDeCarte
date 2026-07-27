using Assets.Scripts;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Tilemaps;
using UnityEngine;

public class HSNotesGenerator : MonoBehaviour
{
    [SerializeField] protected GameObject notes;
    [SerializeField] protected notes notesData;

    [SerializeField] private BattleContollre BC;

    //private int num = 0;
    private int random = 0;

    private float span = 0.125f;    // 生成速度
    private float delta;        // 時間カウントの初期化
    private int spawnCount;     // ノーツの生成数の初期化

    private int measure;       // 最大生成個数16個の定数

    private int loop;       // 何回処理を行うか
    private int cardNum;    // カードを何枚使ったかを入れるやつ
    private List<int> levelList = new List<int>();

    private bool rhythm;
    private int rCount = 16;

    private bool flagdayo;

    void Start()
    {

        flagdayo = false;

        delta = 0;
        spawnCount = 0;
        measure = 16;
        loop = 0;
        cardNum = BC.RhythmUseCard();
        levelList.Clear();
        rCount = 16;
        CardRandom();
    }

    void Update()
    {
        if (flagdayo == true)
        {
            CardRandom();
            flagdayo = false;
        }

        // cardNum に応じて処理の回数を変更
        if (loop < cardNum)
        {
            if (spawnCount >= measure)
            {
                
                loop++;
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

                rhythm = (bool)notesData.dataArray[0].GetType().GetProperty($"Binary{rCount}").GetValue(notesData.dataArray[levelList[loop]]);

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

    void CardRandom()
    {
        cardNum = BC.RhythmUseCard();
        //for (int i = 0; i < BC.RhythmUseCard(); i++)
        for (int i = 0; i < cardNum; i++)
        {
            random = Random.Range(0, 23);
            levelList.Add(random);
        }
    }

    public void Reset()
    {
        delta = 0;
        spawnCount = 0;
        measure = 16;
        loop = 0;
        levelList.Clear();
        rCount = 16;
    }

    public void ResetCardNum()
    {
        cardNum = BC.RhythmUseCard();
    }

    public List<int> Num()
    {
        return levelList;
    }

    public int LoopNum()
    {
        return loop;
    }

    public int CardNum()
    {
        return cardNum;
    }

    public bool Flag()
    {
        flagdayo = true;
        return flagdayo;
    }

}
