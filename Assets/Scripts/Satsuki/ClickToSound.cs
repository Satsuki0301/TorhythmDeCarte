using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// クリックすることでサウンドを出力する
/// </summary>
public class ClickToSound : MonoBehaviour
{
    //効果音を出すコンポーネント
    private AudioSource audioSource;

    /// <summary>
    /// AudioSourceコンポーネントを初期化する
    /// </summary>
    private void Awake()
    {
        //このスクリプトがアタッチされたオブジェクトのAudioSourceコンポーネントを取得する
        audioSource = GetComponent<AudioSource>();
    }

    /// <summary>
    /// クリックするたびに効果音を再生する
    /// </summary>
    private void Update()
    {
        //ノーツをたたくための操作を行ったとき
        if (Keyboard.current.spaceKey.wasPressedThisFrame || Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            //audioSourceに登録した効果音を再生する
            audioSource.PlayOneShot(audioSource.clip);
        }
    }
}
