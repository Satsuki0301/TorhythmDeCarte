using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class EnemyGalleryController : MonoBehaviour
{
    [SerializeField] private EnemyGalery enemyGallery;
    // 敵情報
    [SerializeField] private TMP_Text enemyNameText;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text attackText;
    [SerializeField] private TMP_Text defenseText;
    //説明、確率
    [SerializeField] private TMP_Text probabilityText;
    [SerializeField] private TMP_Text descriptionText;

    // 左右のページ番号
    [SerializeField] private TMP_Text leftPageText;
    [SerializeField] private TMP_Text rightPageText;
    //敵画像、敵一覧
    [SerializeField] private Image enemyImage;
    [SerializeField] private Sprite[] enemySprites;
    //ページ切り替え
    [SerializeField] private Button nextButton;
    [SerializeField] private Button backButton;

    //敵ターゲット
    private int currentEnemy = 0;


    void Start()
    {
        nextButton.onClick.AddListener(NextEnemy);
        backButton.onClick.AddListener(BackEnemy);

        EnemyNameController();
    }


    private void EnemyNameController()
    {
        //敵データが取得できているか
        if (enemyGallery == null || enemyGallery.dataArray == null || enemyGallery.dataArray.Length == 0)
        {
            Debug.LogWarning("敵データがない");
            return;
        }

        // 敵データ
        EnemyGaleryData enemy = enemyGallery.dataArray[currentEnemy];

        // 敵情報の管理
        enemyNameText.text = enemy.Enemyname;
        hpText.text = "HP : " + enemy.Hp;
        attackText.text = "攻撃 : " + enemy.Attack;
        defenseText.text = "防御 : " + enemy.Guard;
        probabilityText.text = "攻撃する確率 : " + enemy.Attackpatternrate1 + "%";
        descriptionText.text = enemy.Description;

        // ページ遷移
        //currentEnemyの初期値：0
        leftPageText.text = (currentEnemy * 2 + 1).ToString();
        rightPageText.text =(currentEnemy * 2 + 2).ToString();

        // 敵画像切り替え
        if (currentEnemy < enemySprites.Length)
        {
            enemyImage.sprite =
                enemySprites[currentEnemy];

            //画像の大きさを自動的に変更する
            enemyImage.SetNativeSize();
        }
    }


    private void NextEnemy()
    {
        currentEnemy++;

        // 最後の敵を超えたら最初へ（21を超えたら）= 初期値0へ
        if (currentEnemy >= enemyGallery.dataArray.Length)
        {
            currentEnemy = 0;
        }

        EnemyNameController();
    }


    private void BackEnemy()
    {
        currentEnemy--;

        // 最初より前なら最後の敵へ (0より小さくなったら) = 最大値dataArray.length - 1へ
        if (currentEnemy < 0)
        {
          currentEnemy =
                enemyGallery.dataArray.Length - 1;
        }

        EnemyNameController();
    }
}