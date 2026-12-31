using System;
using UnityEngine;


public class TimeFormatTools
{

    public static string GetHMSTime(float time)
    {
        float h = Mathf.FloorToInt(time / 3600f);
        float m = Mathf.FloorToInt(time / 60f - h * 60f);
        float s = Mathf.FloorToInt(time - m * 60f - h * 3600f);
        return h.ToString("00") + ":" + m.ToString("00") + ":" + s.ToString("00");
    }

    public static string FormatTime(double seconds)
    {
        TimeSpan ts = TimeSpan.FromSeconds(seconds);
        string str = "";
        if (ts.Days > 0)
        {
            str += ts.Days.ToString("00") + "天";
        }
        str += ts.Hours.ToString("00") + "时" + ts.Minutes.ToString("00") + "分" + ts.Seconds.ToString("00") + "秒";
        return str;
    }

    public static string FormatTime_YMDHM(int seconds,string format="yyyy/MM/dd HH:mm:ss")
    {
        System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
        dtDateTime = dtDateTime.AddSeconds(seconds).ToLocalTime();
        return dtDateTime.ToString(format);
    }
}
