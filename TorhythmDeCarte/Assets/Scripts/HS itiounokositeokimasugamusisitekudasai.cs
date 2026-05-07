using System.Collections;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class HSitiounokositeokimasugamusisitekudasai : MonoBehaviour
{
    Rigidbody2D rigid2D;
    private CircleCollider2D circleCollider2D;
    public GameObject judge;
    public GameObject notes;

    [SerializeField] TextMeshProUGUI PGBM;
    int i = 1;

    // ノーツの移動速度
    public float notesSpeed = 5.0f;

    void Start()
    {
        Application.targetFrameRate = 120;
        rigid2D = GetComponent<Rigidbody2D>();
        judge = GameObject.Find("judge2");
        //notes = GameObject.Find("notes");
        notes = GameObject.Find("notes(Clone)");
    }

    // Update is called once per frame
    void Update()
    {
        // ノーツを前方（-Z方向）に移動させる
        transform.position -= transform.right * Time.deltaTime * notesSpeed;

        // スペースを押すと
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            //Debug.Log("スペース");
            //GetComponent<SpriteRenderer>().color = new Color32(255, 255, 255, 255);

            //float offset = 1.0f;

            //if (notes.transform.position.x > 6.3 && notes.transform.position.x < 7.3)
            //{
                float offset = Mathf.Abs(notes.transform.position.x - judge.transform.position.x);
            //}

            //Debug.Log(offset);
            //Debug.Log(i);
            //i++;
            Judgement(offset);

        }

    }

    void Judgement(float offset)
    {
        if (offset < 0.5f)
        {
            if (offset < 0.1f)
            {
                Debug.Log("Perfect");
                //PGBM.text = "perfect";
                //PGBM.color = new Color(255, 255, 0);

            }
            else if (offset < 0.2f)
            {
                Debug.Log("Great");
                //PGBM.text = "great";
                //PGBM.color = new Color(255, 165, 0);
            }
            else if (offset < 0.3f)
            {
                Debug.Log("Bad");
                //PGBM.text = "bad";
                //PGBM.color = new Color(0, 0, 255);
            }
            else
            {
                Debug.Log("Miss");
                //PGBM.text = "miss";
                //PGBM.color = new Color(255, 0, 0);
            }

            //if(this.gameObject.transform.position.x > 6.3 && this.gameObject.transform.position.x < 7.3)
            //{

                Destroy(this.gameObject);
            //}

        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(this.gameObject);
    }

}
