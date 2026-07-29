using UnityEngine;

/// <summary>
/// クリアシーン用スクリプト
/// </summary>
public class ClearSceneController : MonoBehaviour
{
    /// <summary>
    /// クリアシーンを読み込んだらいろんなデータを初期化
    /// </summary>
    private void Start()
    {
        RunManager.Instance.InitializeRun();
    }
}
