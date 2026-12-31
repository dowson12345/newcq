using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
namespace GF
{
    public partial class Report
    {
        public static void ReportAppStart()
        {
            int firstStart = PlayerPrefs.GetInt("sq_first_start", 1);
            ReportData reportData = new ReportData();
            reportData.eventType = ReportEvent.App_start;
            reportData.eventData = JsonConvert.SerializeObject(new Report_AppStart_Data()
            {
                is_new = firstStart
            });
            SDKManager.Instance.CallNavive("Report", JsonConvert.SerializeObject(reportData));
            PlayerPrefs.SetInt("sq_first_start", 0);
        }
        public static void ReportHotUpdateStart()
        {
            ReportData reportData = new ReportData();
            reportData.eventType = ReportEvent.Hot_update_start;
            reportData.eventData = JsonConvert.SerializeObject(new EmptyData());
            SDKManager.Instance.CallNavive("Report", JsonConvert.SerializeObject(reportData));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="hotUpdateTime">秒</param>
        /// <param name="hotUpdateSize">M</param>
        public static void ReportHotUpdateEnd(int hotUpdateTime, int hotUpdateSize)
        {
            ReportData reportData1 = new ReportData();
            reportData1.eventType = ReportEvent.Hot_update_finish;
            reportData1.eventData = JsonConvert.SerializeObject(new Report_HotUpdateFinish_Data()
            {
                updatetime = hotUpdateTime,
                update_size = hotUpdateSize
            });
            SDKManager.Instance.CallNavive("Report", JsonConvert.SerializeObject(reportData1));
        }

        public static void ReportCreateRole()
        {
            ReportData reportData = new ReportData();
            reportData.eventType = ReportEvent.Create_role;
            reportData.eventData = JsonConvert.SerializeObject(new EmptyData());
            SDKManager.Instance.CallNavive("Report", JsonConvert.SerializeObject(reportData));
        }
        public static void ReportStartGame()
        {
            ReportData reportData = new ReportData();
            reportData.eventType = ReportEvent.Game_login;
            reportData.eventData = JsonConvert.SerializeObject(new EmptyData());
            SDKManager.Instance.CallNavive("Report", JsonConvert.SerializeObject(reportData));
        }
    }
}
