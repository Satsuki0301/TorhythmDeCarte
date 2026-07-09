using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// ノードに情報を持たせるスクリプト
/// </summary>
public class Node : MonoBehaviour
{
    //アタッチされたオブジェクトが持つ値
    private int id;
    private MapController.NodeType nodeType;

    /// <summary>
    /// 別で定義したデータを変数に格納する
    /// </summary>
    /// <param name="nodeData">ノードのデータ(個別で定義)</param>
    public void Initialize(MapController.NodeData nodeData)
    {
        id = nodeData.id;
        nodeType = nodeData.nodeType;
    }

    /// <summary>
    /// マウスでノードをクリックすると画面遷移
    /// </summary>
    public void OnNodeClick()
    {

        //遷移先のタイプ名とSceneを接合して、シーンの名前を作成
        string sceneName = nodeType.ToString() + "Scene";

        //sceneNameで指定されたシーンに遷移
        SceneManager.LoadScene(sceneName);
    }
}
