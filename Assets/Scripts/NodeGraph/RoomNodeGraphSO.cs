using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="房间节点图",menuName ="脚本化对象/地牢/房间节点图")]
public class RoomNodeGraphSO : ScriptableObject
{
    [HideInInspector] public RoomNodeTypeListSO roomNodeTypeList;
    [HideInInspector] public List<RoomNodeSO> roomNodeList = new List<RoomNodeSO>();
    [HideInInspector] public Dictionary<string, RoomNodeSO> roomNodeDictionary = new Dictionary<string, RoomNodeSO>();

    #region Editor Code
    // 下方代码仅在Unity编辑器环境下运行，打包游戏时自动剔除
#if UNITY_EDITOR
    // 存储连线起始节点，Inspector面板隐藏，初始为空
    [HideInInspector] public RoomNodeSO roomNodeToDrawLineFrom = null;
    // 存储连线实时终点坐标（鼠标拖拽时的实时位置）
    [HideInInspector] public Vector2 linePosition;

    /// <summary>
    /// 设置连线的起始节点与临时绘制坐标
    /// </summary>
    public void SetNodeToDrawConnectionLineFrom(RoomNodeSO node, Vector2 position)
    {
        // 赋值连线起点房间节点
        roomNodeToDrawLineFrom = node;
        // 赋值连线终点实时坐标
        linePosition = position;
    }
#endif
    #endregion Editor Code


}
