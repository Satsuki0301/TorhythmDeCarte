using System.Collections;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class HSJudge : MonoBehaviour
{

    Rigidbody2D rigid2D;
    private CircleCollider2D circleCollider2D;
    public GameObject judge;
    public GameObject notes;

    [SerializeField] TextMeshProUGUI PGBM;
    int i = 1;

    //private float Speed = 3;// 光の消える速度
    
    // Start is called before the first frame update
    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        judge = GameObject.Find("judge2");
        notes = GameObject.Find("notes");
        
    }

    // Update is called once per frame
    void Update()
    {
        // スペースを押すと
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            //Debug.Log("スペース");
            //GetComponent<SpriteRenderer>().color = new Color32(255, 255, 255, 255);
            float offset = Mathf.Abs(notes.transform.position.x - judge.transform.position.x);
            //Debug.Log(offset);
            Debug.Log(i);
            i++;
            Judgement(offset);
        }

        //if (Keyboard.current.enterKey.wasPressedThisFrame)
        //{
        //    Debug.Log("エンター");
        //    GetComponent<SpriteRenderer>().color = new Color32(190, 190, 190, 255);
        //}

    }

    /*
    メモ！！　鈴木
    判定の強化　notesを打たなかった場合の処理（消去・miss表示）
    連続した時のやつ　prefab後の処理　「notes」という名前のオブジェクトでしか反応しないので、note1とかでも反応するようにする
    */

    // ノーツをたたいた時にどれくらい離れているかを判定し
    // perfect great bad miss を返す
    void Judgement(float offset)
    {
        if (offset < 0.5f)
        { 
            if (offset < 0.1f)
            {
                //Debug.Log("Perfect");
                PGBM.text = "perfect";
                PGBM.color = new Color(255, 255, 0);

            }
            else if (offset < 0.2f)
            {
                //Debug.Log("Great");
                PGBM.text = "great";
                PGBM.color = new Color(255, 165, 0);
            }
            else if (offset < 0.3f)
            {
                //Debug.Log("Bad");
                PGBM.text = "bad";
                PGBM.color = new Color(0, 0, 255);
            }
            else
            {
                //Debug.Log("Miss");
                PGBM.text = "miss";
                PGBM.color = new Color(255, 0, 0);
            }

            Destroy(this.gameObject);

        }
    }





    // 消灯判定によってそのオブジェクトだけをperfect とか miss とかを判定できるかなって思ってる


    private void OnCollisionEnter2D(Collision2D collision)
    {
        // タグがnotesだったらだよ
        if (true)
        {

        }
    }

}
