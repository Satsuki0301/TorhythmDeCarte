using TMPro;
using UnityEngine;

public class BarSetting : MonoBehaviour
{
    Rigidbody2D rigid2D;

    [SerializeField] private NotesJudge JU;

    [SerializeField] TextMeshProUGUI PGBM;

    [SerializeField] protected GameObject notesR;
    [SerializeField] protected GameObject notesB;
    private int deleteCnt = 0;

    // deleteBarÇ…êGÇÍÇΩÇÁ notes Çè¡ñ≈Ç≥ÇπÇÈ
    private void OnCollisionEnter2D(Collision2D collision)
    {

        Destroy(collision.gameObject);
                
        PGBM.color = new Color(255, 0, 0); // red
        PGBM.text = "Miss";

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
