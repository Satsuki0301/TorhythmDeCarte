using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyGaralyDemo : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.color = Color.black;
    }

    // Update is called once per frame
    void Update() { }

    
    void OnClick()
    {
        // マウスが押されたら色をもどす
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {

            if (spriteRenderer.color != Color.white)
            {
                spriteRenderer.color = Color.white;

            }
        }
    }
}
