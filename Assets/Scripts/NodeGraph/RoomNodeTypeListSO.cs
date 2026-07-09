using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RoomNodeTypeListSO", menuName = "脚本化对象/地牢/Room Node Type List")]
public class RoomNodeTypeListSO : ScriptableObject
{
    #region 标题_房间节点类型列表
    [Space(10)]
    [Header("房间类型总列表")]
    #endregion 标题_房间节点类型列表

    #region 悬浮提示
    [Tooltip("该列表需要放入游戏内全部的RoomNodeTypeSO资源，用来替代枚举实现可拓展房间类型")]
    #endregion 悬浮提示
    public List<RoomNodeTypeSO> list;

    #region 数据校验
#if UNITY_EDITOR
    private void OnValidate()
    {
        HelperUtilities.ValidateCheckEnumerableValues(this, nameof(list), list);
    }
#endif
    #endregion

}