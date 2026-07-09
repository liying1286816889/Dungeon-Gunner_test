using UnityEngine;
using UnityEditor;
using UnityEditor.Callbacks;


public class RoomNodeGraphEditor : EditorWindow
{
    private GUIStyle roomNodeStyle;
    private static RoomNodeGraphSO currentRoomNodeGraph;
    private RoomNodeSO currentRoomNode=null;
    private RoomNodeTypeListSO roomNodeTypeList;


    //节点布局设计
    private const float nodeWidth=160f;
    private const float nodeHight=75f;
    private const int nodePadding=25;
    private const int nodeborder=12;


    // 线条宽度
    private const float connectingLineWidth = 3f;


[MenuItem("房间节点图编辑器",menuItem ="Window/地牢编辑/房间节点图编辑")]

    private static void OpenWindow()
    {
        GetWindow<RoomNodeGraphEditor>("房间节点图编辑");

    }
    private void OnEnable()
    {
        //默认节点设计
        roomNodeStyle = new GUIStyle();
        roomNodeStyle.normal.background = EditorGUIUtility.Load("node1") as Texture2D;
        roomNodeStyle.normal.textColor = Color.white;
        roomNodeStyle.padding = new RectOffset(nodePadding, nodePadding, nodePadding, nodePadding);
        roomNodeStyle.border = new RectOffset(nodeborder, nodeborder, nodeborder, nodeborder);


        //加载节点列表
        roomNodeTypeList = GameResources.Instance.roomNodeTypeList;


    }

    /// <summary>
    /// 如果在资源面板双击房间节点图配置SO资源，自动打开房间节点图编辑器窗口
    /// </summary>
    [OnOpenAsset(0)] // 需要引入命名空间 UnityEditor.Callbacks
    public static bool OnDoubleClickAsset(int instanceID, int line)
    {
        // 通过实例ID转换为房间节点图SO对象
        RoomNodeGraphSO roomNodeGraph = EditorUtility.InstanceIDToObject(instanceID) as RoomNodeGraphSO;

        // 判断双击的资源是否是房间节点图SO
        if (roomNodeGraph != null)
        {
            OpenWindow();
            // 将当前打开的图赋值给全局编辑器缓存变量
            currentRoomNodeGraph = roomNodeGraph;
            return true;
        }
        return false;
    }


    /// <summary>
    /// Unity编辑器生命周期消息：每帧绘制自定义GUI画布
    /// </summary>
    private void OnGUI()
    {
        // 如果当前选中了房间图表资源，则执行画布渲染与交互逻辑
        if (currentRoomNodeGraph != null)
        {
            // 1. 绘制正在拖拽的临时连接线（右键拉出的预览线）
            DrawDraggedLine();
            // 2. 处理当前帧所有鼠标/键盘交互事件
            ProcessEvents(Event.current);
            // 3. 绘制所有房间节点方块
            DrawRoomNodes();
        }

        // 如果界面标记发生变更，强制编辑器窗口重绘
        if (GUI.changed)
            Repaint();
    }

    /// <summary>
    /// 绘制拖拽连线时的预览贝塞尔曲线
    /// </summary>
    private void DrawDraggedLine()
    {
        // 判断连线终点坐标不为原点，代表正在拖拽连线
        if (currentRoomNodeGraph.linePosition != Vector2.zero)
        {
            // 从起点节点中心 向鼠标实时坐标 绘制白色贝塞尔连接线
            Handles.DrawBezier(
                // 曲线起点：连线起始节点的中心坐标
                currentRoomNodeGraph.roomNodeToDrawLineFrom.rect.center,
                // 曲线终点：实时鼠标拖拽坐标
                currentRoomNodeGraph.linePosition,
                // 控制点1（和起点相同，简化为直线效果）
                currentRoomNodeGraph.roomNodeToDrawLineFrom.rect.center,
                // 控制点2（和终点相同）
                currentRoomNodeGraph.linePosition,
                // 线条颜色：白色
                Color.white,
                // 贴图，传null使用纯色线条
                null,
                // 线条宽度
                connectingLineWidth
            );
        }
    }



    /// <summary>
    /// 处理界面交互事件
    /// </summary>

    private void ProcessEvents(Event currentEvent)
    {
        // 获取鼠标悬浮的房间节点：当前无选中节点 或 节点未处于左键拖拽状态时才更新悬浮检测
        if (currentRoomNode == null || currentRoomNode.isLeftClickDragging == false)
        {
            currentRoomNode = IsMouseOverRoomNode(currentEvent);
        }

        // 判断：鼠标不在任何节点上  OR  正在拖拽绘制连线
        if (currentRoomNode == null || currentRoomNodeGraph.roomNodeToDrawLineFrom != null)
        {
            // 执行画布全局事件（空白区域右键新建节点、连线释放逻辑）
            ProcessRoomNodeGraphEvents(currentEvent);
        }
        // 鼠标正常悬浮在节点上，且没有正在拖拽连线
        else
        {
            // 将事件交给当前悬浮节点自身处理（选中、拖拽、节点右键菜单）
            currentRoomNode.ProcessEvents(currentEvent);
        }

    }


    /// <summary>
    /// 检测鼠标是否悬浮在房间节点上：命中则返回对应节点，未命中返回null
    /// </summary>
    private RoomNodeSO IsMouseOverRoomNode(Event currentEvent)
    {
        // 倒序遍历所有房间节点（从最后创建到最先创建）
        for (int i = currentRoomNodeGraph.roomNodeList.Count - 1; i >= 0; i--)
        {
            // 判断鼠标坐标是否落在当前节点的矩形范围内
            if (currentRoomNodeGraph.roomNodeList[i].rect.Contains(currentEvent.mousePosition))
            {
                // 命中节点，立刻返回该节点对象
                return currentRoomNodeGraph.roomNodeList[i];
            }
        }
        // 遍历完所有节点都没有命中，返回空
        return null;
    }

    /// <summary>
    /// 处理房间图表画布全局交互事件（空白画布、连线拖拽相关）
    /// </summary>
    private void ProcessRoomNodeGraphEvents(Event currentEvent)
    {
        switch (currentEvent.type)
        {
            // 处理鼠标按下事件
            case EventType.MouseDown:
                ProcessMouseDownEvent(currentEvent);
                break;

            // 处理鼠标持续拖拽事件（主要用于连线实时更新）
            case EventType.MouseDrag:
                ProcessMouseDragEvent(currentEvent);
                break;

            // 其余无关事件不作处理
            default:
                break;
        }
    }



    /// <summary>
    /// 处理房间节点画布空白区域的鼠标按下事件（点击位置不在任何节点上）
    /// </summary>
    private void ProcessMouseDownEvent(Event currentEvent)
    {
        // 处理画布右键点击事件：弹出右键菜单
        if (currentEvent.button == 1)
        {
            ShowContextMenu(currentEvent.mousePosition);
        }
    }

    /// <summary>
    /// 弹出右键上下文菜单
    /// </summary>
    private void ShowContextMenu(Vector2 mousePosition)
    {
        // 创建通用右键菜单对象
        GenericMenu menu = new GenericMenu();

        // 添加菜单项：创建房间节点
        menu.AddItem(new GUIContent("Create Room Node"), false, CreateRoomNode, mousePosition);

        // 在鼠标位置弹出右键菜单
        menu.ShowAsContext();
    }

    /// <summary>
    /// 在鼠标点击位置创建房间节点（无参重载，默认创建空节点）
    /// </summary>
    private void CreateRoomNode(object mousePositionObject)
    {
        // 查找类型列表中标记为“无类型”的房间类型，调用重载方法创建节点
        CreateRoomNode(mousePositionObject, roomNodeTypeList.list.Find(x => x.isNone));
    }

    /// <summary>
    /// 在鼠标位置创建房间节点 —— 重载方法，可指定房间类型RoomNodeTypeSO
    /// </summary>
    private void CreateRoomNode(object mousePositionObject, RoomNodeTypeSO roomNodeType)
    {
        // 将object类型的鼠标坐标转回Vector2
        Vector2 mousePosition = (Vector2)mousePositionObject;

        // 1. 创建房间节点ScriptableObject实例
        RoomNodeSO roomNode = ScriptableObject.CreateInstance<RoomNodeSO>();

        // 2. 将新节点加入当前图表的节点列表中
        currentRoomNodeGraph.roomNodeList.Add(roomNode);

        // 3. 初始化节点：位置矩形、所属图表、房间类型
        roomNode.Initialise(new Rect(mousePosition, new Vector2(nodeWidth, nodeHight)), currentRoomNodeGraph, roomNodeType);

        // 4. 将节点作为子资源存入当前图表SO资源内
        AssetDatabase.AddObjectToAsset(roomNode, currentRoomNodeGraph);

        // 5. 保存资源数据库修改
        AssetDatabase.SaveAssets();
    }

    /// <summary>
    /// 处理画布全局鼠标拖拽事件
    /// </summary>
    private void ProcessMouseDragEvent(Event currentEvent)
    {
        // 仅处理鼠标右键拖拽（用于节点连线绘制）
        if (currentEvent.button == 1)
        {
            ProcessRightMouseDragEvent(currentEvent);
        }
    }

    /// <summary>
    /// 处理右键拖拽连线逻辑，实时更新连线终点坐标
    /// </summary>
    private void ProcessRightMouseDragEvent(Event currentEvent)
    {
        // 判断当前存在正在绘制的临时连线（有起点节点）
        if (currentRoomNodeGraph.roomNodeToDrawLineFrom != null)
        {
            // 根据鼠标帧偏移更新连线终点位置
            DragConnectingLine(currentEvent.delta);
            // 标记GUI发生变更，强制窗口重绘，实现连线实时跟随鼠标
            GUI.changed = true;
        }
    }

    /// <summary>
    /// 拖拽从房间节点拉出的连接线，实时更新连线终点坐标
    /// </summary>
    public void DragConnectingLine(Vector2 delta)
    {
        // 将本帧鼠标移动偏移叠加到全局连线终点坐标
        currentRoomNodeGraph.linePosition += delta;
    }


    /// <summary>
    /// 在图表窗口中绘制所有房间节点
    /// </summary>
    private void DrawRoomNodes()
    {
        // 遍历全部房间节点并逐个绘制
        foreach (RoomNodeSO roomNode in currentRoomNodeGraph.roomNodeList)
        {
            // 调用单个节点自身的绘制方法，传入预设节点样式
            roomNode.Draw(roomNodeStyle);
        }

        // 标记界面发生变更，触发窗口重绘
        GUI.changed = true;
    }




}
