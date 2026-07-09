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
    /// <param name="sceneName">シーンの名前</param>
    public void ChangeSceneButton(string sceneName)
    {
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
