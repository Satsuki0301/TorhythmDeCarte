using TMPro;
using UnityEngine;

public class BarSetting : MonoBehaviour
{
    Rigidbody2D rigid2D;

    [SerializeField] private NotesJudge JU;

    [SerializeField] TextMeshProUGUI PGBM;

    [SerializeField] protected GameObject notes;
    private int deleteCnt = 0;

    // deleteBarÇ…êGÇÍÇΩÇÁ notes Çè¡ñ≈Ç≥ÇπÇÈ
    private void OnCollisionEnter2D(Collision2D collision)
    {
        rigid2D = GetComponent<Rigidbody2D>();
        notes = GameObject.Find("notes(Clone)");
        Destroy(notes.gameObject);

        PGBM.color = new Color(255, 0, 0); // red
        PGBM.text = "miss";

        deleteCnt++;
    }

    public int DeleteCnt()
    {
        return deleteCnt;
    }

    public void DeleteCntReset()
    {
        deleteCnt = 0;
    }

}
