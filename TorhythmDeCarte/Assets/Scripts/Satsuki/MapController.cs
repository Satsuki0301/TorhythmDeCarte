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
    [SerializeField] private Transform nodeParent;

    //プレイヤーのアイコン画像
    [SerializeField] private RectTransform playerIcon;

    //プレイヤーの現在位置
    private int currentNodeId;

    //ノードをつなぐ線のプレハブ
    [SerializeField] private GameObject linePrefab;

    //線のプレハブをまとめる親オブジェクト
    [SerializeField] private RectTransform lineParent;

    //階層の数
    //private int floorCount = 6;

    //分岐の最少個数と最多個数
    //private int minNodesPerFloor = 2;
    //private int maxNodesPerFloor = 4;

    //ノードの分類
    public enum NodeType
    {
        Title,
        Battle,
        Shop,
        Elite,
        Clear
    }

    //ノードが持つデータ
    public class NodeData
    {
        public int id;
        //public int floor;
        public NodeType nodeType;
        public Vector2 nodePosition;
        public List<int> nextNodeIds = new();
    }

    //マップは一旦固定で行うため、3つ分のデータを作成
    private List<NodeData> mapData = new()
    {
        new NodeData()
        {
            id = 0,
            nodeType = NodeType.Title,
            nodePosition = new Vector2(-300,0),
            nextNodeIds = new List<int> {1}
        },

        new NodeData()
        {
            id = 1,
            nodeType = NodeType.Battle,
            nodePosition = new Vector2(-100,0),
            nextNodeIds = new List<int> {2, 3, 4}
        },

        new NodeData()
        {
            id = 2,
            nodeType = NodeType.Battle,
            nodePosition = new Vector2(100, 100),
            nextNodeIds = new List<int> {5}
        },

        new NodeData()
        {
            id = 3,
            nodeType = NodeType.Shop,
            nodePosition = new Vector2(100, 0),
            nextNodeIds = new List<int> {5}
        },

        new NodeData()
        {
            id = 4,
            nodeType = NodeType.Elite,
            nodePosition = new Vector2(100, -100),
            nextNodeIds = new List<int> {5}
        },

        new NodeData()
        {
            id = 5,
            nodeType = NodeType.Clear,
            nodePosition = new Vector2(300, 0),
            nextNodeIds = new List<int>()
        }
    };

    /// <summary>
    /// マップシーンの読み込み時に発火
    /// マップの生成とRunManagerの更新
    /// </summary>
    private void Start()
    {
        //ノードの生成
        CreateNodes();

        //ノード間のつながりを表す線の生成
        CreateAllLines();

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

        //sceneNameがEliteSceneならBattleSceneに変更する
        //この処理は後で変更する
        if (sceneName == "EliteScene")
        {
            sceneName = "BattleScene";
        }

        //現在のノードのデータから、次のノードのIDを取得
        //Nodeスクリプトが持つIDと等しいなら移動可能
        if (currentNode.nextNodeIds.Contains(node.id))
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
            Debug.Log("移動できませんでした");
        }
    }

    private void CreateNodes()
    {
        //RunManagerから現在のノードと座標を取得する
        currentNodeId = RunManager.Instance.CurrentNodeId;
        playerIcon.anchoredPosition = RunManager.Instance.PlayerIconPosition;

        //定義したマップのノードを生成する
        foreach (NodeData data in mapData)
        {
            //ノードの生成
            Node nodeObject = Instantiate(nodePrefab, nodeParent);

            //生成したノードの場所変更
            nodeObject.GetComponent<RectTransform>().anchoredPosition = data.nodePosition;

            //Initializeを発火させ、データの登録
            nodeObject.Initialize(data, this);
        }
    }

    private void CreateLine(Vector2 start, Vector2 end)
    {
        //線の生成
        GameObject line = Instantiate(linePrefab, lineParent);

        //線から形のコンポーネントを取得
        RectTransform lineRect = line.GetComponent<RectTransform>();

        //線の終端から始端までの座標差を計算
        Vector2 direction = end - start;

        //ベクトルの長さや距離計算
        float distance = direction.magnitude;

        //座標計算を経て線の長さや角度などを指定する
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        lineRect.anchoredPosition = start;

        lineRect.sizeDelta = new Vector2(lineRect.sizeDelta.x,　distance );
              
        lineRect.localRotation =　Quaternion.Euler(0, 0, angle - 90f);
    }

    private void CreateAllLines()
    {
        //ノードのつながりの個数分foreachを回す
        foreach (NodeData nodeData in mapData)
        {
            foreach (int nextNodeId in nodeData.nextNodeIds)
            {
                NodeData nextNodeData = mapData[nextNodeId];

                //始端と終端を指定して作成
                CreateLine(nodeData.nodePosition, nextNodeData.nodePosition);
            }
        }
    }

    //private void GenerateRandomMap()
    //{
    //    //マップデータを初期化
    //    mapData.Clear();

    //    //IDの割り振り用変数
    //    int nodeId = 0;

    //    //
    //    for (int floor = 0; floor < floorCount; floor++)
    //    {
    //        int nodeCount;

    //        //スタート地点
    //        if (floor == 0)
    //        {
    //            nodeCount = 1;
    //        }
    //        //ゴール地点
    //        else if (floor == floorCount - 1)
    //        {
    //            nodeCount = 1;
    //        }
    //        //それ以外
    //        else
    //        {
    //            //nodeCountを最少と最多の間の分岐数からランダムに指定する
    //            nodeCount = Random.Range(minNodesPerFloor, maxNodesPerFloor + 1);
    //        }

    //        //nodeCountの数値分ループ
    //        for(int i = 0; i < nodeCount; i++)
    //        {
    //            //ノードを定義
    //            NodeData node = new NodeData();

    //            //IDと階層を付与
    //            node.id = nodeId;
    //            node.floor = floor;

    //            //階層をマップ表示する際の幅を計算して変数に格納
    //            //(-300～300, -200～200)で計算
    //            float startNodePos = -300f;
    //            float goalNodePos = 300f;

    //            float nodeWidth = 600 / (floorCount - 1);
    //            float nodeHeight = 400;

    //            //座標を指定
    //            node.nodePosition = new Vector2((floor * nodeWidth) - 300f, i * 100f);
    //        }
    //    }

    //}
}
