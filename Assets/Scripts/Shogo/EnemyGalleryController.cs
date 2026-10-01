using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class EnemyGalleryController : MonoBehaviour
{
    [SerializeField] private EnemyGalery enemyGallery;

    [SerializeField] private TMP_Text enemyNameText;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text attackText;
    [SerializeField] private TMP_Text defenseText;

    [SerializeField] private TMP_Text probabilityText; // 確率
    [SerializeField] private TMP_Text descriptionText; // 説明
    [SerializeField] private TMP_Text pageText;        // ページ番号

    [SerializeField] private Image enemyImage;
    [SerializeField] private Sprite[] enemySprites;

    [SerializeField] private Button nextButton;
    [SerializeField] private Button backButton;

    private int currentPage = 0;


    void Start()
    {
        nextButton.onClick.AddListener(NextEnemy);
        backButton.onClick.AddListener(BackEnemy);

        EnemyNameController();
    }


    private void EnemyNameController()
    {
        if (enemyGallery == null ||
            enemyGallery.dataArray == null ||
            enemyGallery.dataArray.Length == 0)
        {
            Debug.LogWarning("敵データが見つからない");
            return;
        }

        EnemyGaleryData enemy = enemyGallery.dataArray[currentPage];

        // 敵データ
        enemyNameText.text = enemy.Enemyname;
        hpText.text = "HP : " + enemy.Hp;
        attackText.text = "ATTACK : " + enemy.Attack;
        defenseText.text = "DEFENSE : " + enemy.Guard;

        // 確率
        probabilityText.text =
            "攻撃する確率 : " + enemy.Attackpatternrate1 + "%";

        // 説明
        descriptionText.text = enemy.Description;

        // ページ番号
        pageText.text =
            (currentPage + 1) + " / " + enemyGallery.dataArray.Length;

        // 敵画像
        if (currentPage < enemySprites.Length)
        {
            enemyImage.sprite = enemySprites[currentPage];

            // 画像本来の大きさで表示
            enemyImage.SetNativeSize();
        }
    }


    private void NextEnemy()
    {
        currentPage++;

        // 最後まで行ったら1ページ目に戻る
        if (currentPage >= enemyGallery.dataArray.Length)
        {
            currentPage = 0;
        }

        EnemyNameController();
    }


    private void BackEnemy()
    {
        currentPage--;

        // 1ページ目から戻ったら最後のページへ
        if (currentPage < 0)
        {
            currentPage = enemyGallery.dataArray.Length - 1;
        }

        EnemyNameController();
    }
}