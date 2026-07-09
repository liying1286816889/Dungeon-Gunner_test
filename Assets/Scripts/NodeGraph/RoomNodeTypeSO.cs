using UnityEngine;
[CreateAssetMenu(fileName = "房间节点类型", menuName = "脚本化对象/地牢/房间节点类型")]

public class RoomNodeTypeSO : ScriptableObject
{
    public string roomNodeTypeName;

    #region Header
    [Header("仅勾选需要在节点图编辑器中显示的房间类型")]
    #endregion Header
    public bool displayInNodeGraphEditor = true;

    #region Header
    [Header("代表通用走廊类型")]
    #endregion Header
    public bool isCorridor;

    #region Header
    [Header("代表南北走向走廊")]
    #endregion Header
    public bool isCorridorNS;

    #region Header
    [Header("代表东西走向走廊")]
    #endregion Header
    public bool isCorridorEW;

    #region Header
    [Header("代表地牢入口房间")]
    #endregion Header
    public bool isEntrance;

    #region Header
    [Header("代表Boss战斗房间")]
    #endregion Header
    public bool isBossRoom;

    #region Header
    [Header("代表未分配/空白房间类型")]
    #endregion Header
    public bool isNone;

    #region 数据校验
#if UNITY_EDITOR
    private void OnValidate()
    {
        HelperUtilities.ValidateCheckEmptyString(this, nameof(roomNodeTypeName), roomNodeTypeName);
    }
#endif
    #endregion

}