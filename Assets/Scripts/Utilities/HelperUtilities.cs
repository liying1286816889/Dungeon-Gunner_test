using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 通用工具静态帮助类
/// </summary>
public static class HelperUtilities
{
    /// <summary>
    /// 空字符串校验与调试提示
    /// </summary>
    public static bool ValidateCheckEmptyString(Object thisObject, string fieldName, string stringToCheck)
    {
        if (stringToCheck == "")
        {
            Debug.Log(fieldName + " 字段为空，对象 " + thisObject.name.ToString() + " 中该字段必须填写有效值");
            return true;
        }
        return false;
    }

    /// <summary>
    /// 集合空值/空列表校验，存在错误则返回true
    /// </summary>
    public static bool ValidateCheckEnumerableValues(Object thisObject, string fieldName, IEnumerable enumerableObjectToCheck)
    {
        bool error = false;
        int count = 0;

        foreach (var item in enumerableObjectToCheck)
        {
            if (item == null)
            {
                Debug.Log(fieldName + " 字段在对象 " + thisObject.name.ToString() + " 中存在空元素");
                error = true;
            }
            else
            {
                count++;
            }
        }

        if (count == 0)
        {
            Debug.Log(fieldName + " 字段在对象 " + thisObject.name.ToString() + " 中没有任何元素");
            error = true;
        }

        return error;
    }






}