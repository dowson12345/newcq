using System;
using System.IO;
using System.IO.Compression;
using YooAsset;

/// <summary>
/// 资源清单文件解压缩服务类
/// </summary>
public class UnCompressService : IManifestRestoreServices
{
    public byte[] RestoreManifest(byte[] fileData)
    {
        try
        {
            // 使用GZip解压缩
            using (var compressedStream = new MemoryStream(fileData))
            using (var gzipStream = new GZipStream(compressedStream, CompressionMode.Decompress))
            using (var resultStream = new MemoryStream())
            {
                gzipStream.CopyTo(resultStream);
                byte[] decompressedData = resultStream.ToArray();
                UnityEngine.Debug.Log($"清单文件解压缩完成，压缩大小: {fileData.Length}, 解压后大小: {decompressedData.Length}");
                return decompressedData;
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"解压缩清单文件失败: {ex.Message}");
            return fileData; // 解压缩失败时返回原始数据
        }
    }
}
