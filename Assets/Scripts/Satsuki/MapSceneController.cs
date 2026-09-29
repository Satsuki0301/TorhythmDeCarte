using System.Collections.Generic;
using TMPro;

#if UNITY_EDITOR
using UnityEditor.U2D.Aseprite;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// MapSceneのノードを管理する
/// </summary>
public class MapSceneController : MonoBehaviour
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
    [SerializeField] private int floorCount;

    //分岐の最少個数と最多個数
    [SerializeField] private int minNodesPerFloor;
    [SerializeField] private int maxNodesPerFloor;

    //移動可否を通知するテキストUI
    [SerializeField] private TextMeshProUGUI isMoveText;

    //ノードの分類
    public enum NodeType
    {
        Title,
        Battle,
        Shop,
        Boss,
        Clear
    }

    //ノードが持つデータ
    public class NodeData
    {
        public int id;                          //ノードが持つ固有のID
        public int floor;                       //ノードの階層
        public NodeType nodeType;               //ノードの種類(戦闘、ショップなど)
        public Vector2 nodePosition;            //ノードの座標
        public List<int> nextNodeIds = new();   //現在のノードから進行可能なノードのID
    }

    //マップは一旦固定で行うため、仮データを作成
    private List<NodeData> mapData = new List<NodeData>();

    /// <summary>
    /// マップシーンの読み込み時に発火
    /// マップの生成とRunManagerの更新
    /// </summary>
    private void Start()
    {
        //RunManagerのMapDataに何もない(マップ未作成)なら
        if (RunManager.Instance.MapData.Count == 0)
        {
            //ノードのデータを生成
            GenerateRandomMap();

            //ノードのつながりを生成
            ConnectNodes();

            //生成されたマップをRunManagerに登録する
            RunManager.Instance.MapData = mapData;

            //ノードの生成
            CreateNodes();

            //ノード間のつながりを表す線の生成
            CreateAllLines();
        }
        else
        {
            //ノードの生成
            CreateNodes();

            //ノード間のつながりを表す線の生成
            CreateAllLines();

            //RunManagerのマップを更新する
            mapData = RunManager.Instance.MapData;
        }
    }

    /// <summary>
    /// ノードのデータをランダムに生成する
    /// </summary>
    private void GenerateRandomMap()
    {
        //マップデータを初期化
        mapData.Clear();

        //IDの割り振り用変数
        int nodeId = 0;

        //フロアの階数分、for文を回す
        for (int floor = 0; floor < floorCount; floor++)
        {
            int nodeCount;

            //スタート地点
            if (floor == 0)
            {
                nodeCount = 1;
            }
            //ボス戦
            else if (floor == floorCount - 2)
            {
                nodeCount = 1;
            }
            //ゴール地点
            else if (floor == floorCount - 1)
            {
                nodeCount = 1;
            }
            //それ以外
            else
            {
                //nodeCountを最少と最多の間の分岐数からランダムに指定する
                nodeCount = Random.Range(minNodesPerFloor, maxNodesPerFloor + 1);
            }

            //nodeCountの数値分ループ
            for (int i = 0; i < nodeCount; i++)
            {
                //ノードを定義
                NodeData node = new NodeData();

                //IDと階層、ノードタイプを付与
                node.id = nodeId;
                node.floor = floor;
                node.nodeType = GetRandomNodeType(floor);

                //階層をマップ表示する際の幅を計算して変数に格納
                //-300～300で計算
                float nodeIntervalWidth = 600f / (floorCount - 1);

                //X座標のずれを修正する
                float positionX = 300f;

                //ノードの数が1個の階層(スタートとゴール)はY座標を中心にnodePositionを指定
                if (nodeCount == 1)
                {
                    //階層によるX座標位置のみ変更有
                    node.nodePosition = new Vector2((floor * nodeIntervalWidth) - positionX, 0f);
                }
                else
                {
                    //階層をマップ表示する際の高さを計算して変数に格納
                    //-100～100で計算
                    //nodeCountが1ではないため、0除算は発生しえない
                    float nodeIntervalHeight = 200f / (nodeCount - 1);

                    //Y座標のずれを修正する
                    float positionY = 100f;

                    //座標を指定
                    node.nodePosition = new Vector2(
                        (floor * nodeIntervalWidth) - positionX,
                        (i * nodeIntervalHeight) - positionY
                        );
                }

                //進行可能なノードの指定
                node.nextNodeIds = new List<int>();

                //マップデータに作成したノードを登録
                mapData.Add(node);

                //次のノード作成準備
                nodeId++;
            }
        }
    }

    /// <summary>
    /// ノードのタイプをランダムに取得する
    /// </summary>
    /// <param name="floor">階層</param>
    /// <returns>NodeType</returns>
    private NodeType GetRandomNodeType(int floor)
    {
        //スタート
        if (floor == 0)
        {
            return NodeType.Title;
        }

        //スタート直後は通常戦闘
        if (floor == 1)
        {
            return NodeType.Battle;
        }

        //ボス戦
        if (floor == floorCount - 2)
        {
            return NodeType.Boss;
        }

        //ゴール
        if (floor == floorCount - 1)
        {
            return NodeType.Clear;
        }

        //各イベントの発生確率
        int random = Random.Range(0, 100);

        //戦闘(8割)
        if (random < 80)
        {
            return NodeType.Battle;
        }
        //ショップ(2割)
        else
        {
            return NodeType.Shop;
        }
    }

    /// <summary>
    /// ノードのつながりを生成する
    /// </summary>
    private void ConnectNodes()
    {
        //階層の数でループを回す
        for (int floor = 0; floor < floorCount - 1; floor++)
        {
            //階層(floor)ごとにノードを取得する
            List<NodeData> currentFloor = mapData.FindAll(node => node.floor == floor);

            //currentFloorの次の階層を取得する
            List<NodeData> nextFloor = mapData.FindAll(node => node.floor == floor + 1);

            //currentFloorのノードの個数分ループを回す
            foreach (NodeData currentNode in currentFloor)
            {
                //次の階層にあるノードをランダムに取得する
                NodeData nextNode = nextFloor[Random.Range(0, nextFloor.Count)];

                //nextNodeのIDを現在のノードのnextNodeIdsに格納する
                currentNode.nextNodeIds.Add(nextNode.id);
            }

            //どこからも進行できないノードを進行可能にする
            EnsureAllNodesHaveConnection(currentFloor, nextFloor);
        }
    }

    /// <summary>
    /// 飛び地になったノードを進行可能にする
    /// </summary>
    /// <param name="currentFloor">確認中の階層</param>
    /// <param name="nextFloor">currentFloorから見た次の階層</param>
    private void EnsureAllNodesHaveConnection(List<NodeData> currentFloor, List<NodeData> nextFloor)
    {
        //次の階層のノードの個数分ループを回す
        foreach (NodeData nextNode in nextFloor)
        {
            //移動可能なノードが存在するか判定(初期値false)
            bool connected = false;

            //現在の階層のノードの個数分ループを回す
            foreach (NodeData currentNode in currentFloor)
            {
                //調査中のノードのnextNodeIdsに次の階層のノードのIDがある場合
                if (currentNode.nextNodeIds.Contains(nextNode.id))
                {
                    //移動可能なノードが存在するとしてtrueに変更
                    connected = true;
                    break;
                }
            }

            //次の階層のノードへ移動可能なノードが存在しなかった場合
            //(飛び地だった場合)
            if (!connected)
            {
                //飛び地だったノードに対し、移動可能にする
                NodeData randomNode = currentFloor[Random.Range(0, currentFloor.Count)];
                randomNode.nextNodeIds.Add(nextNode.id);
            }
        }
    }

    /// <summary>
    /// ノードを実際に生成する
    /// </summary>
    private void CreateNodes()
    {
        //RunManagerから現在のノードとマップ、座標を取得する
        currentNodeId = RunManager.Instance.CurrentNodeId;
        mapData = RunManager.Instance.MapData;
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

    /// <summary>
    /// 始端と終端をつなぐ線を描画する
    /// </summary>
    /// <param name="start">始端</param>
    /// <param name="end">終端</param>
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

        lineRect.sizeDelta = new Vector2(lineRect.sizeDelta.x, distance);

        lineRect.localRotation = Quaternion.Euler(0, 0, angle - 90f);
    }

    /// <summary>
    /// CreateLineを利用してマップ内の全ノードで処理を行う
    /// </summary>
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

    /// <summary>
    /// ノードがクリックされたときに発火する
    /// </summary>
    /// <param name="node">クリックされたノードの情報</param>
    /// <param name="sceneName">遷移するシーンの名称</param>
    public void OnNodeClicked(Node node, string sceneName)
    {
        //現在のノードのデータを取得
        NodeData currentNode = mapData[currentNodeId];

        //sceneNameがBossSceneならBattleSceneに変更する
        //この処理は後で変更する
        if (sceneName == "BossScene")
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
            //移動不可であることを表示する
            isMoveText.text = "そのマスには移動できません！";
        }
    }
}
