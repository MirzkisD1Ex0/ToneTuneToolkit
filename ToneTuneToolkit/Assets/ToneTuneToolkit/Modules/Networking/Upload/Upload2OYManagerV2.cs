/// <summary>
/// Copyright (c) 2026 MirzkisD1Ex0 All rights reserved.
/// Code Version 1.7.0
/// </summary>

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Newtonsoft.Json;
using UnityEngine.Networking;
using System;
using ToneTuneToolkit.Common;
using ToneTuneToolkit.Other.QR;

namespace ToneTuneToolkit.Networking.Upload
{
  /// <summary>
  /// 对乔宝具 // Photobooth 统一图片上传接口版
  /// </summary>
  public class Upload2OYManagerV2 : SingletonMaster<Upload2OYManagerV2>
  {
    public static UnityAction<string> OnUploadFinishedString; // 返回带取片码的 photo_h5_url
    public static UnityAction<Texture2D> OnUploadFinishedTexture2D; // 返回二维码图
    public static UnityAction<string> OnError; // 重试超限彻底失败时返回错误信息

    private const int AppID = 116;
    private const float RetryWaitTime = 30f; // 重新上传尝试间隔
    private const int MaxRetryCount = 10; // 上传最大重试次数，超过即放弃并抛 OnError
    private const int MaxFileSize = 12 * 1024 * 1024; // 接口限制 12 MB

    private int retryCount;

    // POST multipart/form-data // appid + file // 本地调试地址为 http://127.0.0.1:8000/api/photobooth/upload
    private const string PhotoboothUploadURL = @"https://h5.skyelook.com/api/photobooth/upload";

    // ==================================================
    #region 完善文件信息

    private string fileName;
    private byte[] fileStream;

    /// <summary>
    /// 更新上传包
    /// </summary>
    /// <param name="projectN">项目名 // 目录现由后台按 appid 配置，接口不接收，仅为兼容原调用保留</param>
    /// <param name="fileN">文件名 // 须带扩展名，如 xxx.png</param>
    /// <param name="fileS">文件流 // JPEG、PNG、WebP，最大 12 MB</param>
    public void UpdateFilePackage(string fileN, byte[] fileS)
    {
      if (fileS == null || fileS.Length <= 0)
      {
        Debug.LogWarning($"[U2OYM] File package is empty...[Er]");
        return;
      }
      if (fileS.Length > MaxFileSize)
      {
        Debug.LogWarning($"[U2OYM] File size {fileS.Length} bytes exceeds 12MB limit...[Er]");
        return;
      }

      fileName = fileN;
      fileStream = fileS;
    }

    #endregion
    // ==================================================
    #region 上传图片

    public void UploadFile()
    {
      retryCount = 0; // 每次新上传开始时清零计数
      StartCoroutine(PostFile2Photobooth());
    }

    private IEnumerator PostFile2Photobooth()
    {
      WWWForm wwwForm = new WWWForm();
      wwwForm.AddField("appid", AppID.ToString());
      wwwForm.AddBinaryData("file", fileStream, fileName);

      using (UnityWebRequest unityWebRequest = UnityWebRequest.Post(PhotoboothUploadURL, wwwForm))
      {
        yield return unityWebRequest.SendWebRequest();
        if (unityWebRequest.result != UnityWebRequest.Result.Success)
        {
          Debug.LogWarning($"[U2OYM] {unityWebRequest.error}");
          HandleUploadFailure(unityWebRequest.error);
        }
        else
        {
          PhotoboothCallback photoboothCallback = JsonConvert.DeserializeObject<PhotoboothCallback>(unityWebRequest.downloadHandler.text);
          if (photoboothCallback == null || photoboothCallback.status != 1) // 业务结果以 status 为准
          {
            Debug.LogWarning($"[U2OYM] Upload rejected: {photoboothCallback?.message}");
            HandleUploadFailure(photoboothCallback?.message ?? "Unknown rejection");
          }
          else
          {
            Debug.Log($"[U2OYM] Post file 2 photobooth sucessed: {photoboothCallback.data.image_url}");

            // 返回带取片码的地址 // 设备据此生成二维码
            OnUploadFinishedString?.Invoke(photoboothCallback.data.photo_h5_url);

            // 组装
            if (OnUploadFinishedTexture2D != null)
            {
              Texture2D t2dQRCode = QRCodeMaster.GenerateQRCode(photoboothCallback.data.photo_h5_url, Color.black);
              OnUploadFinishedTexture2D(t2dQRCode); // 返回图
            }
          }
        }
      }
    }

    #endregion
    // ==================================================
    #region 传不上去硬传

    private void HandleUploadFailure(string error) // 计数，超限则放弃并抛 OnError，否则排队重试
    {
      retryCount++;

      if (retryCount < MaxRetryCount) { StartCoroutine(RetryUpload()); return; }

      string fullError = $"Upload failed after {MaxRetryCount} attempts: {fileName} / {error}";
      Debug.LogError($"[U2OYM] {fullError}");
      retryCount = 0;
      fileStream = null; // 放弃后释放图片内存
      OnError?.Invoke(fullError);
    }

    private IEnumerator RetryUpload()
    {
      yield return new WaitForSeconds(RetryWaitTime);
      StartCoroutine(PostFile2Photobooth());
    }

    #endregion
    // ==================================================
    #region Json解析类

    // Photobooth 上传回执
    [Serializable]
    public class PhotoboothCallback
    {
      public int status;
      public int code;
      public string message;
      public PhotoboothDataJson data;
    }
    [Serializable]
    public class PhotoboothDataJson
    {
      public int appid;
      public string h5_url;
      public string view_url;
      public string cos_key;
      public string image_url;
      public string file_code; // 取片码
      public string photo_h5_url; // 带取片码的页面地址 // 用于生成二维码
    }
  }

  #endregion
}