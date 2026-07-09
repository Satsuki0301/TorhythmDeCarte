using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// MapSceneで使用するデータ
/// </summary>
public class MapData : MonoBehaviour
{
    /// <summary>
    /// マップに存在するエリアの分類
    /// </summary>
    public enum NodeType
    {
        Battle,
        Shop
    }

    /// <summary>
    /// マップのノードがそれぞれ持つデータ
    /// </summary>
    public class NodeData
    {
        public int id;
        public NodeType nodeType;
        public Vector2 nodePosition;
        public int nextNodeId;
    }

    //マップは一旦固定で行うため、3つ分のデータを作成
    List<NodeData> map = new()
    {
        new NodeData()
        {
            id = 0,
            nodeType = NodeType.Battle,
            nodePosition = new Vector2(0,0),
            nextNodeId = 1
        },

        new NodeData()
        {
            id = 1,
            nodeType = NodeType.Shop,
            nodePosition = new Vector2(0,3),
            nextNodeId = 1
        },

        new NodeData()
        {
            id = 2,
            nodeType = NodeType.Battle,
            nodePosition = new Vector2(0,6),
            nextNodeId = -1
        }
    };
}
