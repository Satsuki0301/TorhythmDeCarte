using System.Collections.Generic;
using UnityEngine;

public class HSNotesGenerator : MonoBehaviour
{
    [SerializeField] protected GameObject notesR;
    [SerializeField] protected GameObject notesB;
    [SerializeField] protected notes notesData;

    [SerializeField] private BattleContollre BC;

    private int random = 0;

    private float span = 0.125f;    // 生成速度

    private float delta;        // 時間カウントの初期化
    private int spawnCount;     // ノーツの生成数の初期化

    private int measure;       // 最大生成個数16個の定数

    private int loop;       // 何回処理を行うか
    private int cardNum;    // カードを何枚使ったかを入れる
    private List<int> levelList = new List<int>();  // 使用したカードのレベルの配列
    private List<int> notesList = new List<int>();  // 流れてくるノーツの配列

    private List<string> typeList = new List<string>(); // 使ったカードが攻撃か防御かの配列
    private Color32 color; // 色
    private Color32 red = new(255, 0, 0, 255); // 攻撃の色
    private Color32 blue = new(0, 0, 255, 255); // 防御の色

    private bool rhythm;
    private int rCount = 16;

    private bool flg;

    void Start()
    {
        delta = 0;
        spawnCount = 0;
        measure = 16;
        loop = 0;
        cardNum = BC.RhythmUseCard();
        levelList.Clear();
        notesList.Clear();
        rCount = 16;
        CardRandom();
        flg = false;

        typeList = BC.RhythmAtype();

    }

    void Update()
    {

        if (flg == true)
        {
            CardRandom();
            flg = false;
        }

        // cardNum に応じて処理の回数を変更
        if (loop < cardNum)
        {



            if (spawnCount >= measure)
            {
                loop++;
                spawnCount = 0;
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

                rhythm = (bool)notesData
                    .dataArray[0]
                    .GetType()
                    .GetProperty($"Binary{rCount}")
                    .GetValue(notesData.dataArray[notesList[loop]]);

                rCount--;

                if (rhythm == true)
                {
                    // ここでノーツを生成する
                    if (typeList[loop] == "ATK")
                    {
                        GameObject go = Instantiate(notesR);
                        go.transform.position = new Vector3(10, 0, 0);
                    }
                    else
                    {
                        GameObject go = Instantiate(notesB);
                        go.transform.position = new Vector3(10, 0, 0);
                    }

                } // if rhythm == true

            } // if delta > span

        } // if roop <= cardNum

    } // update

    void CardRandom()
    {
        cardNum = BC.RhythmUseCard();
        levelList = BC.RhythmLevel();

        for (int i = 0; i < cardNum; i++)
        {
            // excelのデータ量に応じて Random.Range(1, ?) の値を変える
            random = ((levelList[i] - 1) * 8)  + Random.Range(0, 8);
            notesList.Add(random);
        }

    }

    public void Reset()
    {
        delta = 0;
        spawnCount = 0;
        measure = 16;
        loop = 0;
        notesList.Clear();
        levelList.Clear();
        rCount = 16;

        typeList = BC.RhythmAtype();
    }

    public void ResetCardNum()
    {
        cardNum = BC.RhythmUseCard();
    }

    public List<int> Num()
    {
        return notesList;
    }

    public List<string> AAA()
    {
        return typeList;
    }

    public Color32 Color()
    {
        return color;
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
        flg = true;
        return flg;
    }

}
