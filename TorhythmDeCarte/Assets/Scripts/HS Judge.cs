using System.Collections;
using TMPro;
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

    private double score;
    private double fullCombo;

    //private float Speed = 3;// 光の消える速度
    
    // Start is called before the first frame update
    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        judge = GameObject.Find("judge2");
        //notes = GameObject.Find("notes");
        //notes = GameObject.Find("notes1(Clone)");

    }

    // Update is called once per frame
    void Update()
    {
        notes = GameObject.Find("notes(Clone)");

        // スペースを押すと
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            //Debug.Log("スペース");
            //GetComponent<SpriteRenderer>().color = new Color32(255, 255, 255, 255);

            //float offset = 1.0f;

            //if (notes.transform.position.x > 6.3 && notes.transform.position.x < 7.3)
            //{
               float  offset = Mathf.Abs(notes.transform.position.x - judge.transform.position.x);
            //}

            //Debug.Log(offset);
            //Debug.Log(i);
            //i++;
            Judgement(offset);
        }

        //if (Keyboard.current.enterKey.wasPressedThisFrame)
        //{
        //    Debug.Log("エンター");
        //    GetComponent<SpriteRenderer>().color = new Color32(190, 190, 190, 255);
        //}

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
                //Debug.Log("Perfect");
                PGBM.text = "perfect";
                PGBM.color = new Color(255, 255, 0);
                score += 1;
            }
            else if (offset < 0.2f)
            {
                // 75%
                //Debug.Log("Great");
                PGBM.text = "great";
                PGBM.color = new Color(255, 165, 0);
                score += 0.75;
            }
            else if (offset < 0.3f)
            {
                // 50%
                //Debug.Log("Good");
                PGBM.text = "Good";
                PGBM.color = new Color(0, 0, 255);
                score += 0.5;
            }
            else if (offset < 0.4f)
            {
                // 25%
                //Debug.Log("Bad");
                PGBM.text = "bad";
                PGBM.color = new Color(0, 0, 255);
                score += 0.25;
            }
            else
            {
                // 0%
                //Debug.Log("Miss");
                PGBM.text = "miss";
                PGBM.color = new Color(255, 0, 0);
            }

            Destroy(notes);

            // 今は全部押せた場合のみperfect率が出るようになっております
            // ノーツをスルーした場合にはcountされないので、直しておいてください

            fullCombo += 1;
            Debug.Log(score / fullCombo);

            // ここで score / fullCombo のperfect率を出します。
            // COMBO.text で出力できるようにする

            //COMBO.text = this.score.ToString();
        }
    }

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //}

}
