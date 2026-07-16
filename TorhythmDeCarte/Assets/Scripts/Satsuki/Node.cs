using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ノードに情報を持たせるスクリプト
/// </summary>
public class Node : MonoBehaviour
{
    //アタッチされたオブジェクトが持つ値
    public int id;
    public Vector2 nodePosition;
    private MapController.NodeType nodeType;

    //スクリプト
    private MapController mapController;

    //ノードの画像
    private Image nodeImage;

    /// <summary>
    /// 別で定義したデータを変数に格納する
    /// </summary>
    /// <param name="nodeData">ノードのデータ(個別で定義)</param>
    /// <param name="controller">マップの操作スクリプト</param>
    public void Initialize(MapController.NodeData nodeData, MapController controller)
    {
        //ノードのID
        id = nodeData.id;

        //ノードの座標
        nodePosition = nodeData.nodePosition;

        //ノードの分類(戦闘、ショップなど)
        nodeType = nodeData.nodeType;

        //マップの操作スクリプト
        mapController = controller;

        //ノードの画像を変更する
        //ChangeNodeImage();
    }

    /// <summary>
    /// マウスでノードをクリックすると画面遷移
    /// </summary>
    public void OnNodeClick()
    {
        //遷移先のタイプ名とSceneを接合して、シーンの名前を作成
        string sceneName = nodeType.ToString() + "Scene";

        //クリックされたことを通知
        mapController.OnNodeClicked(this, sceneName);
    }

    /// <summary>
    /// ノードの画像を変更する
    /// </summary>
    private void ChangeNodeImage()
    {
        //switch (nodeType)
        //{
        //    case MapController.NodeType.Title:
        //}
    }
}
