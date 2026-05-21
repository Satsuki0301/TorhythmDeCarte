using System.Collections;
using TMPro;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class HSJudge : MonoBehaviour
{

    Rigidbody2D rigid2D;
    private CircleCollider2D circleCollider2D;
    public GameObject judge;
    public GameObject notes;

    [SerializeField] TextMeshProUGUI PGBM;
    [SerializeField] TextMeshProUGUI COMBO;
    int i = 1;

    private int score = 0;
    // ↓↓↓ NotesGeneratorからデータをもらってくる ← やっていいのか、できるのか不明
    private int maxSpawn = 32;
    string ritsu = "0";

    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        judge = GameObject.Find("judge2");

    }

    // Update is called once per frame
    void Update()
    {
        notes = GameObject.Find("notes(Clone)");

        // スペースを押すと
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            //Debug.Log("スペース");
            float  offset = Mathf.Abs(notes.transform.position.x - judge.transform.position.x);

            Judgement(offset);
        }

    }

    // ノーツをたたいた時にどれくらい離れているかを判定し
    // perfect great good bad miss を返す
    void Judgement(float offset)
    {
        
        if (offset < 0.5f)
        { 

            if (offset < 0.1f)
            {
                // 100%
                PGBM.text = "perfect";
                PGBM.color = new Color(255, 255, 0);
                score += 100;
            }
            else if (offset < 0.2f)
            {
                // 75%
                PGBM.text = "great";
                PGBM.color = new Color(255, 165, 0);
                score += 75;
            }
            else if (offset < 0.3f)
            {
                // 50%
                PGBM.text = "Good";
                PGBM.color = new Color(0, 0, 255);
                score += 50;
            }
            else if (offset < 0.4f)
            {
                // 25%
                PGBM.text = "bad";
                PGBM.color = new Color(0, 0, 255);
                score += 25;
            }
            else
            {
                // 0%
                PGBM.text = "miss";
                PGBM.color = new Color(255, 0, 0);
            }

            Destroy(notes);

            // ここで score / maxNotes のperfect率を出します。
            // それぞれ perfect:100 great:75 good:50 bad:25 miss:0 の score で計算
            string ritsu = (score / maxSpawn).ToString();

            COMBO.text = ritsu + "%";

            // 将来的な話
            // カードの小節が切り替わるタイミングでカードごとの成功率をだす


        }
    }



}
