using System;
using System.IO;

public static class MemoryStreamExtension
{
    public static byte[] intBytes = new byte[4];

    public static int ReadInt(this MemoryStream ms)
    {
        ms.Read(intBytes, 0, 4);
        return BitConverter.ToInt32(intBytes, 0);
    }
    public static byte[] ReadBytes(this MemoryStream ms, int len)
    {
        byte[] bytes = new byte[len];
        ms.Read(bytes, 0, len);
        return bytes;
    }
}