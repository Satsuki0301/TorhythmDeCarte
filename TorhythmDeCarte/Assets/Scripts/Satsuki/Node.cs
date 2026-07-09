using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// ノードに情報を持たせるスクリプト
/// </summary>
public class Node : MonoBehaviour
{
    //アタッチされたオブジェクトが持つ値
    private int id;
    private MapData.NodeType nodeType;

    /// <summary>
    /// 別で定義したデータを変数に格納する
    /// </summary>
    /// <param name="nodeData">ノードのデータ(個別で定義)</param>
    public void Initialize(MapData.NodeData nodeData)
    {
        id = nodeData.id;
        nodeType = nodeData.nodeType;
    }

    /// <summary>
    /// マウスでノードをクリックすると画面遷移
    /// </summary>
    public void OnMouseDown()
    {
        
    }
}
