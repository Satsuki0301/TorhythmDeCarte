using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class EnemyGallery : MonoBehaviour
{

    [SerializeField] private Enemy enemyData;
    [SerializeField] private TMP_Text enemyNameText;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button backButton;
    private int currentPage = 0; // 何番目の敵のデータか

    void Start()
    {
        nextButton.onClick.AddListener(NextEnemy);//クリックで動く
        backButton.onClick.AddListener(BackEnemy);//クリックで動く
        EnemyNameController();//最初に表示
    }

    private void EnemyNameController() // 画像を切り替える処理
    {
        // デバッグログ
        if (enemyData == null ||
            enemyData.dataArray == null ||
            enemyData.dataArray.Length == 0)
        {
            Debug.LogWarning("敵データが見つからない");
            return;
        }

        EnemyData enemy = enemyData.dataArray[currentPage];

        enemyNameText.text = enemy.Enemyname;
    }

    private void NextEnemy() // 次の敵へ変える
    {
        currentPage++;

        if (currentPage >= enemyData.dataArray.Length)
        {
            currentPage = 0;
        }

        EnemyNameController();
    }
    private void BackEnemy() // 前の敵へ変える
    {
        currentPage--;

        if (currentPage < 0)
        {
            currentPage = enemyData.dataArray.Length - 1;
        }

        EnemyNameController();
    }
}
