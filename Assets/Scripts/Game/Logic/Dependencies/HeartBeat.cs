using Msg;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;


public class gamepulseretHandler : IMessageHandle<gamepulseret>
{
    public override void OnMessage(gamepulseret msg)
    {
        Game.Instance.NetEngine.HeartBeat.OnHeartRet(msg.n);
    }
}
public class HeartBeat
{
    private bool stop;
    public int delay = 100;
    private int index;
    public Dictionary<int, float> sendTimes = new Dictionary<int, float>(4);
    public void StartPing()
    {
        stop = false;
        sendTimes.Clear();
        DoPing();
    }
    public void OnHeartRet(int index)
    {
        if (sendTimes.TryGetValue(index, out float lastSendTime))
        {
            delay = (int)((Time.realtimeSinceStartup - lastSendTime) * 1000 - Time.unscaledDeltaTime * 1000 / 2);
            // Debug.LogError("延迟时间   " + delay + "   " + Time.unscaledDeltaTime * 1000);
            sendTimes.Remove(index);
        }
    }
    private async void DoPing()
    {
        if (stop) return;
        if (sendTimes.Count > 4) sendTimes.Clear();
        gamepulse msg = Game.Instance.MsgFactory.GetMsg<gamepulse>();
        msg.n = ++index;
        Game.Instance.NetEngine.Send(msg);
        Game.Instance.MsgFactory.FreeMsg<gamepulse>(msg);
        sendTimes[index] = Time.realtimeSinceStartup;
        await Task.Delay(2000);
        if (stop) return;
        DoPing();
    }
    public void Stop()
    {
        stop = true;
    }
}
