using System.Collections;
using TMPro;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class HSJudge : HSNotesGenerator
{

    Rigidbody2D rigid2D;
    private CircleCollider2D circleCollider2D;
    public GameObject judge;

    //public GameObject notes;
    //public notes notesData;

    [SerializeField] TextMeshProUGUI PGBM;
    [SerializeField] TextMeshProUGUI COMBO;
    int i = 1;

    private int score = 0;      // ノーツを叩けた精度 を初期化
    private int maxSpawn;       // 叩くノーツがいくつあるか

    // ここは Card の Excelファイルからを参照
    private int rhythmLevel = 1;


    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        judge = GameObject.Find("judge2");
        //notes = GameObject.Find("notes");

        // rhythmLevel が ○○のもののうち、
        // ランダムでnotesData.dataArray[ここがランダム！].Truenumberをもらう
        //if (notesData.dataArray[22].Noteslevel == rhythmLevel)
        //{

        //}

        //maxSpawn = notesData.dataArray[10].Truenumber;
        maxSpawn = notesData.dataArray[koko].Truenumber;
    }

    void Update()
    {


        notes = GameObject.Find("notes(Clone)");

        // スペースを押すと
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            try
            {
                // "ノーツの判定位置とノーツの距離"を測る
                float offset = Mathf.Abs(notes.transform.position.x - judge.transform.position.x);
                Judgement(offset);
            }
            catch{}
        }

    }

    // ノーツをたたいた時にどれくらい離れているかを判定し
    // perfect great good bad miss を返す
    void Judgement(float offset)
    {
        // "ノーツの判定位置とノーツの距離"が0.5f以内の場合のみ
        if (offset < 0.5f)
        { 
            switch (offset)
            {
                case < 0.1f:
                    // 100%
                    PGBM.text = "perfect";
                    PGBM.color = new Color(255, 255, 0);
                    score += 100;
                    break;
                case < 0.2f:
                    // 75%
                    PGBM.text = "great";
                    PGBM.color = new Color(255, 165, 0);
                    score += 75;
                    break;
                case < 0.3f:
                    // 50%
                    PGBM.text = "Good";
                    PGBM.color = new Color(0, 0, 255);
                    score += 50;
                    break;
                case < 0.4f:
                    // 25%
                    PGBM.text = "bad";
                    PGBM.color = new Color(0, 0, 255);
                    score += 25;
                    break;
                default:
                    // 0%
                    PGBM.text = "miss";
                    PGBM.color = new Color(255, 0, 0);
                    break;
            }

            // 打ったノーツを消す
            Destroy(notes);

            // score ÷ maxSpawn でperfect率を出す。
            // それぞれ perfect:100 great:75 good:50 bad:25 miss:0 の score で計算
            string ritsu = (score / maxSpawn).ToString();




            COMBO.text = ritsu + "%";

            // 将来的な話(α版では未実装)
            // カードの小節が切り替わるタイミングでカードごとの成功率をだす

        }
    }
}
