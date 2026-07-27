using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class NotesJudge : MonoBehaviour
//public class HSJudge : HSNotesGenerator
{

    Rigidbody2D rigid2D;
    private CircleCollider2D circleCollider2D;
    public GameObject judge;

    [SerializeField] protected GameObject notes;
    [SerializeField] protected notes notesData;

    [SerializeField] private GameObject battleCamera;
    [SerializeField] private GameObject rhythmCamera;

    [SerializeField] private HSNotesGenerator NG;
    [SerializeField] private BarSetting DB;
    [SerializeField] private BattleContollre BC;

    [SerializeField] TextMeshProUGUI PGBM;
    [SerializeField] TextMeshProUGUI COMBO;
    int i = 0;

    private float percent = 0;
    private int score = 0;      // ノーツを叩けた精度 を初期化
    private int maxSpawn;       // 叩くノーツがいくつあるか
    string ritsu = "0";

    int click = 0;

    private List<int> percentList = new List<int>();


    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        judge = GameObject.Find("judge2");

        // rhythmLevel が ○○のもののうち、
        // ランダムでnotesData.dataArray[ここがランダム！].Truenumberをもらう
        //if (notesData.dataArray[22].Noteslevel == rhythmLevel)
        //{

        //}

        score = 0;
    }

    void Update()
    {
        notes = GameObject.Find("notes(Clone)");
        maxSpawn = notesData.dataArray[NG.Num()[i]].Truenumber;

        if (click + DB.DeleteCnt() == maxSpawn)
        {
            percentList.Add((int)Mathf.Round(percent / 10));
            DB.DeleteCntReset();
            click = 0;
            score = 0;
            percent = 0;
            COMBO.text = "0%";
            ritsu = "0";
            i++;
        }

        if (percentList.Count == NG.CardNum())
        {

            Debug.Log(string.Join(",", percentList));

            // リストを投げ渡すのと　カメラの切り替えはたかひとのやつ
            BC.GetList(percentList);
            BC.BattleCameraActive();
            percentList.Clear();
            NG.Reset();

            DB.DeleteCntReset();
            click = 0;
            score = 0;
            percent = 0;
            COMBO.text = "0%";
            PGBM.text = "";

            NG.Flag();

            i = 0;
        }

        // スペースキー / マウス左クリック / マウス右クリックを押すと
        if (Keyboard.current.spaceKey.wasPressedThisFrame || Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            try
            {
                // "ノーツの判定位置とノーツの距離"を測る
                float offset = Mathf.Abs(notes.transform.position.x - judge.transform.position.x);
                Judgement(offset);
            }
            catch
            {
                Debug.Log("どこかしらエラー");
            }
        }
    }

    public int MaxSpawn()
    {
        return maxSpawn;
    }

    public int Click()
    {
        return click;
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
                    score += 1000;
                    break;
                case < 0.2f:
                    // 75%
                    PGBM.text = "great";
                    PGBM.color = new Color(255, 165, 0);
                    score += 750;
                    break;
                case < 0.3f:
                    // 50%
                    PGBM.text = "Good";
                    PGBM.color = new Color(0, 0, 255);
                    score += 500;
                    break;
                case < 0.4f:
                    // 25%
                    PGBM.text = "bad";
                    PGBM.color = new Color(0, 0, 255);
                    score += 250;
                    break;
                default:
                    // 0%
                    PGBM.text = "miss";
                    PGBM.color = new Color(255, 0, 0);
                    break;
            }

            click++;

            // 打ったノーツを消す
            Destroy(notes);

            // score ÷ maxSpawn でperfect率を出す。
            // それぞれ perfect:100 great:75 good:50 bad:25 miss:0 の score で計算
            percent = score / maxSpawn;
            ritsu = Mathf.Round(percent / 10).ToString();

            if ((click + DB.DeleteCnt()) <= maxSpawn)
            {
                COMBO.text = ritsu + "%";
            }

        }
    }
}
