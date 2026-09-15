#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif //UNITY_EDITOR
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 画面遷移を行うスクリプト
/// ボタンにアタッチして遷移先のシーン名を記述
/// </summary>
public class SceneController : MonoBehaviour
{
    /// <summary>
    /// シーンを遷移するボタン
    /// </summary>
    /// <param name="sceneName">シーンの名称</param>
    public void ChangeSceneButton(string sceneName)
    {
        //タイトルボタンが押されたときは
        //新規ゲームの開始になるため、RunManager内のデータを初期化する
        if (sceneName == "TitleScene")
        {
            RunManager.Instance.InitializeRun();
        }

        //シーンの名称を利用してシーン遷移
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// ゲームを終了するボタン
    /// </summary>
    public void ExitButton()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif //UNITY_EDITOR
    }
}
