/// <summary>
/// Copyright (c) 2026 MirzkisD1Ex0 All rights reserved.
/// Code Version 1.6.1
/// </summary>

using UnityEngine;
using System;
using System.IO;
using System.Xml.Serialization;

namespace ToneTuneToolkit.Data
{
  /// <summary>
  /// XML 配置读写器
  /// 根元素名须与类型名一致,或在类型上标注 XmlRoot
  /// XMLEditor.Load&lt;PrinterConfig&gt;(path)
  /// </summary>
  public static class XMLEditor
  {
    // 文件缺失 → LogWarning;解析失败 → LogError;均返回 null
    public static T Load<T>(string path) where T : class
    {
      if (!File.Exists(path))
      {
        Debug.LogWarning($"[XML] 未找到文件: {path}");
        return null;
      }

      try
      {
        XmlSerializer serializer = new XmlSerializer(typeof(T));
        using (FileStream stream = File.OpenRead(path))
        {
          return (T)serializer.Deserialize(stream);
        }
      }
      catch (Exception e)
      {
        Debug.LogError($"[XML] 解析失败: {e.Message}");
        return null;
      }
    }

    public static void Save<T>(string path, T data)
    {
      try
      {
        XmlSerializer serializer = new XmlSerializer(typeof(T));
        using (FileStream stream = File.Create(path))
        {
          serializer.Serialize(stream, data);
        }
      }
      catch (Exception e)
      {
        Debug.LogError($"[XML] 保存失败: {e.Message}");
      }
    }
  }
}
