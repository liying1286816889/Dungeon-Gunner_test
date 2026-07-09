using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class RoomNodeSO : ScriptableObject
{
    [HideInInspector] public string id;
    [HideInInspector] public List<string> parentRoomNodeIDList = new List<string>();
    [HideInInspector] public List<string> childRoomNodeIDList = new List<string>();
    [HideInInspector] public RoomNodeGraphSO roomNodeGraph;
    public RoomNodeTypeSO roomNodeType;
    [HideInInspector] public RoomNodeTypeListSO roomNodeTypeList;

    #region Editor Code
    // 下方代码仅在Unity编辑器环境下执行，打包游戏时会被自动剔除
#if UNITY_EDITOR
    // 在检视面板隐藏此字段，仅编辑器代码内部读写，不让策划手动修改
    [HideInInspector]
    public Rect rect;

    // 标记当前节点是否正在被鼠标左键拖拽，默认false
    [HideInInspector]
    public bool isLeftClickDragging = false;

    // 标记当前节点是否处于选中状态，默认false
    [HideInInspector]
    public bool isSelected = false;



    /// <summary>
    /// 初始化房间节点
    /// </summary>
    public void Initialise(Rect rect, RoomNodeGraphSO nodeGraph, RoomNodeTypeSO roomNodeType)
    {
        // 赋值节点画布矩形（坐标、宽高）
        this.rect = rect;
        // 生成全局唯一GUID标识，区分每个房间节点
        this.id = Guid.NewGuid().ToString();
        // 设置节点默认名称
        this.name = "RoomNode";
        // 绑定所属的地牢图表资源
        this.roomNodeGraph = nodeGraph;
        // 绑定当前房间类型（起点房/怪物房/空房间等）
        this.roomNodeType = roomNodeType;

        // 从全局资源单例加载所有房间类型总列表
        roomNodeTypeList = GameResources.Instance.roomNodeTypeList;
    }

    /// <summary>
    /// 使用指定样式绘制单个房间节点
    /// </summary>
    public void Draw(GUIStyle nodeStyle)
    {
        // 1. 创建节点绘制区域，使用存储的矩形坐标与节点样式绘制方块
        GUILayout.BeginArea(rect, nodeStyle);

        // 2. 开启变更检测区块，监听下拉框选择修改
        EditorGUI.BeginChangeCheck();

        // 3. 查找当前房间类型在类型列表中的索引
        int selected = roomNodeTypeList.list.FindIndex(x => x == roomNodeType);

        // 4. 生成下拉选择框，显示全部房间类型名称，默认选中当前类型
        int selection = EditorGUILayout.Popup("", selected, GetRoomNodeTypesToDisplay());

        // 5. 将下拉新选中的类型赋值给当前节点
        roomNodeType = roomNodeTypeList.list[selection];

        // 6. 判断下拉框是否发生修改
        if (EditorGUI.EndChangeCheck())
        {
            // 标记资源已修改，保存修改状态
            EditorUtility.SetDirty(this);
        }

        // 结束节点绘制区域
        GUILayout.EndArea();
    }

    /// <summary>
    /// 生成下拉框可用的房间类型名称字符串数组
    /// </summary>
    public string[] GetRoomNodeTypesToDisplay()
    {
        // 根据房间类型总列表的元素数量，创建对应长度的字符串数组
        string[] roomArray = new string[roomNodeTypeList.list.Count];

        // 遍历所有房间类型
        for (int i = 0; i < roomNodeTypeList.list.Count; i++)
        {
            // 判断该类型是否允许在图表编辑器下拉框显示
            if (roomNodeTypeList.list[i].displayInNodeGraphEditor)
            {
                // 将类型名称存入数组对应下标
                roomArray[i] = roomNodeTypeList.list[i].roomNodeTypeName;
            }
        }

        // 返回填充完成的名称数组，供给EditorGUILayout.Popup下拉框使用
        return roomArray;
    }

    /// <summary>
    /// 处理单个房间节点的所有鼠标交互事件
    /// </summary>
    public void ProcessEvents(Event currentEvent)
    {
        switch (currentEvent.type)
        {
            // 鼠标按下事件分支
            case EventType.MouseDown:
                ProcessMouseDownEvent(currentEvent);
                break;

            // 鼠标松开事件分支
            case EventType.MouseUp:
                ProcessMouseUpEvent(currentEvent);
                break;

            // 鼠标拖拽事件分支
            case EventType.MouseDrag:
                ProcessMouseDragEvent(currentEvent);
                break;

            // 其余所有事件不作处理
            default:
                break;
        }
    }


    /// <summary>
    /// 处理鼠标按下的各类事件
    /// </summary>
    private void ProcessMouseDownEvent(Event currentEvent)
    {
        // 鼠标左键按下
        if (currentEvent.button == 0)
        {
            ProcessLeftClickDownEvent();
        }
        // 鼠标右键按下
        else if (currentEvent.button == 1)
        {
            ProcessRightClickDownEvent(currentEvent);
        }
    }

    /// <summary>
    /// 处理节点右键按下事件
    /// </summary>
    private void ProcessRightClickDownEvent(Event currentEvent)
    {
        // 调用图表的方法，设置连线起点为当前节点，实时终点为当前鼠标坐标
        roomNodeGraph.SetNodeToDrawConnectionLineFrom(this, currentEvent.mousePosition);
    }


    /// <summary>
    /// 处理节点左键按下事件
    /// </summary>
    private void ProcessLeftClickDownEvent()
    {
        // 将当前房间节点设为Unity编辑器激活选中对象
        //Selection.activeObject = this;

        isSelected=!isSelected;
        // 切换节点选中状态（点击互斥切换）
        if (isSelected == true)
        {
            // 已选中则取消选中
            isSelected = false;
        }
        else
        {
            // 未选中则标记为选中
            isSelected = true;
        }
    }

    /// <summary>
    /// 处理鼠标松开事件
    /// </summary>
    private void ProcessMouseUpEvent(Event currentEvent)
    {
        // 判断是否是鼠标左键松开
        if (currentEvent.button == 0)
        {
            ProcessLeftClickUpEvent();
        }
    }

    /// <summary>
    /// 处理左键松开专属逻辑
    /// </summary>
    private void ProcessLeftClickUpEvent()
    {
        // 如果当前处于拖拽状态，则结束拖拽
        if (isLeftClickDragging)
        {
            isLeftClickDragging = false;
        }
    }

    /// <summary>
    /// 处理鼠标拖拽总入口
    /// </summary>
    private void ProcessMouseDragEvent(Event currentEvent)
    {
        // 仅处理左键拖拽
        if (currentEvent.button == 0)
        {
            ProcessLeftMouseDragEvent(currentEvent);
        }
    }

    /// <summary>
    /// 处理左键拖拽节点逻辑
    /// </summary>
    private void ProcessLeftMouseDragEvent(Event currentEvent)
    {
        // 标记当前节点正在拖拽
        isLeftClickDragging = true;
        // 根据鼠标偏移量更新节点坐标
        DragNode(currentEvent.delta);
        // 标记界面发生变更，触发窗口重绘
        GUI.changed = true;
    }

    /// <summary>
    /// 拖拽房间节点，更新节点坐标
    /// </summary>
    public void DragNode(Vector2 delta)
    {
        // 将鼠标帧偏移量叠加到节点画布坐标，实现跟随鼠标移动
        rect.position += delta;
        // 标记当前房间节点资源已修改，确保修改可以保存到资源文件
        EditorUtility.SetDirty(this);
    }


#endif
    #endregion Editor Code




}