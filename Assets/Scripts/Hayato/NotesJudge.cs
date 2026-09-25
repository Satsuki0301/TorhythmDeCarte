using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Experimental.GraphView;
#endif
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class NotesJudge : MonoBehaviour
//public class HSJudge : HSNotesGenerator
{

    Rigidbody2D rigid2D;
    private CircleCollider2D circleCollider2D;
    public GameObject judge;

    [SerializeField] protected GameObject notesR;
    [SerializeField] protected GameObject notesB;
    [SerializeField] protected notes notesData;

    [SerializeField] private GameObject battleCamera;
    [SerializeField] private GameObject rhythmCamera;

    [SerializeField] private HSNotesGenerator NG;
    [SerializeField] private BarSetting DB;
    [SerializeField] private BattleContollre BC;

    [SerializeField] TextMeshProUGUI PGBM;
    [SerializeField] TextMeshProUGUI COMBO;
    int i = 0;

    //[SerializeField] SpriteRenderer fireworks;

    private float rhythmSpan = 2.0f;    // リズムが終わってから余裕を持たせる
    private float rhythmDelta;        　// 時間カウント

    private float PGBMSpan = 0.4f;      // PGBMの表記を時間で消す
    private float PGBMDelta;

    private float percent = 0;
    private int score = 0;      // ノーツを叩けた精度 を初期化
    private int maxSpawn;       // 叩くノーツがいくつあるか

    int click = 0;

    private List<int> percentList = new List<int>();    // ダメージを確定させるための率の配列

    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        judge = GameObject.Find("judge2");
        COMBO.text = "<mark=#FFFFFF padding=\"30, 30, 1.5, 1.5\">";
        score = 0;
        //fireworks.enabled = false;
    }

    void Update()
    {
        notesR = GameObject.Find("notesR(Clone)");
        notesB = GameObject.Find("notesB(Clone)");
        try
        {
            maxSpawn = notesData.dataArray[NG.Num()[i]].Truenumber;
        }
        catch{}
        
        if (click + DB.DeleteCnt() == maxSpawn)
        {
            percentList.Add((int)percent);
            COMBO.text += percent + "%  ";
            DB.DeleteCntReset();
            click = 0;
            score = 0;
            percent = 0;
            i++;
        }

        if (percentList.Count == NG.CardNum())
        {
            this.rhythmDelta += Time.deltaTime;

            if (this.rhythmDelta > this.rhythmSpan)
            {
                this.rhythmDelta = 0f;

                // リストを投げ渡すのと カメラの切り替えはたかひとのやつ
                BC.GetList(percentList);

                //fireworks.enabled = false;
                NG.Reset();

                BC.BattleCameraActive();

                percentList.Clear();

                DB.DeleteCntReset();
                click = 0;
                score = 0;
                percent = 0;
                COMBO.text = "<mark=#FFFFFF padding=\"30, 30, 1.5, 1.5\">";
                PGBM.text = "";

                NG.Flag();

                i = 0;


            }

        }

        if (PGBM.text != "")
        {
            this.PGBMDelta += Time.deltaTime;

            if (this.PGBMDelta > this.PGBMSpan)
            {
                this.PGBMDelta = 0f;
                PGBM.text = "";
                //fireworks.enabled = false;
            }

        }

        /*
        private float span = 遅らせたい時間;
        private float delta;
        
        if (条件)
        {
             this.delta += Time.deltaTime;
             
             if (this.delta > this.span)
             {
                 this.delta = 0f;
                 
                 [処理]
                 
             }
        }
         */

        // スペースキー / マウス左クリック / マウス右クリックを押すと
        if (Keyboard.current.spaceKey.wasPressedThisFrame || Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            try
            {
                // "ノーツの判定位置とノーツの距離"を測る
                float offset = Mathf.Abs(notesR.transform.position.x - judge.transform.position.x);
                JudgementR(offset);
            }
            catch{}

            try
            {
                // "ノーツの判定位置とノーツの距離"を測る
                float offset = Mathf.Abs(notesB.transform.position.x - judge.transform.position.x);
                JudgementB(offset);
            }
            catch { }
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
    void JudgementR(float offset)
    {
        // "ノーツの判定位置とノーツの距離"が0.5f以内の場合のみ
        if (offset < 0.5f)
        { 
            switch (offset)
            {
                case < 0.15f:
                    // 100%
                    PGBM.color = new Color(255, 255, 0); // yellow
                    PGBM.text = "Perfect";
                    score += 1000;
                    break;
                case < 0.25f:
                    // 75%
                    PGBM.color = new Color(0, 255, 0); // green
                    PGBM.text = "Great";
                    score += 750;
                    break;
                case < 0.35f:
                    // 50%
                    PGBM.color = new Color(255, 0, 255); // purple
                    PGBM.text = "Good";
                    score += 500;
                    break;
                case < 0.45f:
                    // 25%
                    PGBM.color = new Color(0, 0, 255); // blue
                    PGBM.text = "Bad";
                    score += 250;
                    break;
                default:
                    // 0%
                    PGBM.color = new Color(255, 0, 0); // red
                    PGBM.text = "Miss";
                    break;
            }

            click++;
            //fireworks.enabled = true;

            // 打ったノーツを消す
            Destroy(notesR);

            // score ÷ maxSpawn でperfect率を出す。
            // それぞれ perfect:100 great:75 good:50 bad:25 miss:0 の score で計算
            percent = Mathf.Round(score / maxSpawn / 10);

        }
    }

    void JudgementB(float offset)
    {
        // "ノーツの判定位置とノーツの距離"が0.5f以内の場合のみ
        if (offset < 0.5f)
        {
            switch (offset)
            {
                case < 0.15f:
                    // 100%
                    PGBM.color = new Color(255, 255, 0); // yellow
                    PGBM.text = "Perfect";
                    score += 1000;
                    break;
                case < 0.25f:
                    // 75%
                    PGBM.color = new Color(0, 255, 0); // green
                    PGBM.text = "Great";
                    score += 750;
                    break;
                case < 0.35f:
                    // 50%
                    PGBM.color = new Color(255, 0, 255); // purple
                    PGBM.text = "Good";
                    score += 500;
                    break;
                case < 0.45f:
                    // 25%
                    PGBM.color = new Color(0, 0, 255); // blue
                    PGBM.text = "Bad";
                    score += 250;
                    break;
                default:
                    // 0%
                    PGBM.color = new Color(255, 0, 0); // red
                    PGBM.text = "Miss";
                    break;
            }

            click++;
            //fireworks.enabled = true;

            // 打ったノーツを消す
            Destroy(notesB);

            // score ÷ maxSpawn でperfect率を出す。
            // それぞれ perfect:100 great:75 good:50 bad:25 miss:0 の score で計算
            percent = Mathf.Round(score / maxSpawn / 10);

        }
    }

}
