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
    private MapSceneController.NodeType nodeType;

    //スクリプト
    private MapSceneController mapController;

    //ノードのImageコンポーネント
    [SerializeField] private Image nodeImage;

    //ノードが持つ画像
    [SerializeField] private Sprite titleSprite;
    [SerializeField] private Sprite battleSprite;
    [SerializeField] private Sprite shopSprite;
    [SerializeField] private Sprite eliteSprite;
    [SerializeField] private Sprite clearSprite;

    /// <summary>
    /// 別で定義したデータを変数に格納する
    /// </summary>
    /// <param name="nodeData">ノードのデータ(個別で定義)</param>
    /// <param name="controller">マップの操作スクリプト</param>
    public void Initialize(MapSceneController.NodeData nodeData, MapSceneController controller)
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
        ChangeNodeImage();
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
        //ノードのタイプに応じて画像変更
        switch (nodeType)
        {
            //スタート地点
            case MapSceneController.NodeType.Title:
                nodeImage.sprite = titleSprite;
                break;

            //戦闘
            case MapSceneController.NodeType.Battle:
                nodeImage.sprite = battleSprite;
                break;

            //ショップ
            case MapSceneController.NodeType.Shop:
                nodeImage.sprite = shopSprite;
                break;

            //エリート
            case MapSceneController.NodeType.Elite:
                nodeImage.sprite = eliteSprite;
                break;

            //クリア
            case MapSceneController.NodeType.Clear:
                nodeImage.sprite = clearSprite;
                break;
        }
    }
}
