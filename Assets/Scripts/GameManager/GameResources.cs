using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameResources : MonoBehaviour
{
    private static GameResources instance;

    public static GameResources Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Resources.Load<GameResources>("GameResources");
            }
            return instance;
        }
    }

    #region 标题_地牢模块
    [Space(10)]
    [Header("地牢相关配置")]
    #endregion 标题_地牢模块

    #region 悬浮提示
    [Tooltip("在此字段填入地牢专用的房间类型总列表RoomNodeTypeListSO资源")]
    #endregion 悬浮提示
    public  RoomNodeTypeListSO roomNodeTypeList;
}




