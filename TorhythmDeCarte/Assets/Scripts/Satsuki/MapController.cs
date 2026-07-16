using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// MapSceneのノードを管理する
/// </summary>
public class MapController : MonoBehaviour
{
    //ノードの登録
    [SerializeField] private Node nodePrefab;

    //親オブジェクトの登録
    [SerializeField] private Transform mapParent;

    //プレイヤーのアイコン画像
    [SerializeField] private RectTransform playerIcon;

    //プレイヤーの現在位置
    private int currentNodeId;

    //ノードが持つ画像
    [SerializeField] private Sprite titleSprite;
    [SerializeField] private Sprite HayatoSSprite;
    [SerializeField] private Sprite shopSprite;
    [SerializeField] private Sprite clearSprite;

    //ノードの分類
    public enum NodeType
    {
        Title,
        HayatoS,
        Shop,
        Clear
    }

    //ノードが持つデータ
    public class NodeData
    {
        public int id;
        public NodeType nodeType;
        public Vector2 nodePosition;
        public int nextNodeId;
    }

    //マップは一旦固定で行うため、3つ分のデータを作成
    private List<NodeData> mapData = new()
    {
        new NodeData()
        {
            id = 0,
            nodeType = NodeType.Title,
            nodePosition = new Vector2(0,-160),
            nextNodeId = 1
        },

        new NodeData()
        {
            id = 1,
            nodeType = NodeType.HayatoS,
            nodePosition = new Vector2(0,-80),
            nextNodeId = 2
        },

        new NodeData()
        {
            id = 2,
            nodeType = NodeType.Shop,
            nodePosition = new Vector2(0,0),
            nextNodeId = 3
        },

        new NodeData()
        {
            id = 3,
            nodeType = NodeType.Clear,
            nodePosition = new Vector2(0,80),
            nextNodeId = 0
        }
    };

    /// <summary>
    /// マップシーンの読み込み時に発火
    /// マップの生成とRunManagerの更新
    /// </summary>
    private void Start()
    {
        //RunManagerから現在のノードと座標を取得する
        currentNodeId = RunManager.Instance.CurrentNodeId;
        playerIcon.anchoredPosition = RunManager.Instance.PlayerIconPosition;

        //定義したマップのノードを生成する
        foreach (NodeData data in mapData)
        {
            //ノードの生成
            Node nodeObject = Instantiate(nodePrefab, mapParent);

            //生成したノードの場所変更
            nodeObject.GetComponent<RectTransform>().anchoredPosition = data.nodePosition;

            //Initializeを発火させ、データの登録
            nodeObject.Initialize(data, this);
        }

        //RunManagerのMapDataに何もない(マップ未作成)なら
        if (RunManager.Instance.MapData.Count == 0)
        {
            //生成されたマップをRunManagerに登録する
            RunManager.Instance.MapData = mapData;
        }
        else
        {
            //RunManagerのマップを更新する
            mapData = RunManager.Instance.MapData;
        }
    }

    /// <summary>
    /// ノードがクリックされたときに発火する
    /// </summary>
    /// <param name="node">クリックされたノードの情報</param>
    /// <param name="sceneName">遷移するシーンの名称</param>
    public void OnNodeClicked(Node node, string sceneName)
    {
        //現在のノードのデータを取得
        NodeData currentNode = mapData[currentNodeId];

        //現在のノードのデータから、次のノードのIDを取得
        //Nodeスクリプトが持つIDと等しいなら移動可能
        if (currentNode.nextNodeId == node.id)
        {
            //playerIconの場所を次のノードの上に変更する
            playerIcon.anchoredPosition = node.nodePosition;

            //RunManagerのプレイヤーアイコン座標を更新する
            RunManager.Instance.PlayerIconPosition = playerIcon.anchoredPosition;

            //現在位置を更新する
            currentNodeId = node.id;

            //RunManagerの現在位置を更新する
            RunManager.Instance.CurrentNodeId = currentNodeId;

            //sceneNameで指定されたシーンに遷移
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.Log("移動できなかったよ");
        }
    }
}
