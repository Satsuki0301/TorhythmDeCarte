using TMPro;
using UnityEngine;

public class DeleteNotes : MonoBehaviour
{
    Rigidbody2D rigid2D;

    [SerializeField] private SpeedSetting SS;

    [SerializeField] protected GameObject notes;

    // deleteBarÇ…êGÇÍÇΩÇÁ notes Çè¡ñ≈Ç≥ÇπÇÈ
    private void OnCollisionEnter2D(Collision2D collision)
    {

        Destroy(collision.gameObject);
    }

}
