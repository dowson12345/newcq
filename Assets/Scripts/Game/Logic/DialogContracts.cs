using System;
public class CommonTipsParamWithDiamond : Object
{
    public Action ConfirmEvent { get; private set; }
    public Action CancelEvent { get; private set; }
    public string Msg { get; private set; }
    public int itemID;
    public int AmountNum { get; private set; }

    public CommonTipsParamWithDiamond() { }

    public CommonTipsParamWithDiamond(int id, int amountNum, string msg, Action cfmEvent, Action calEvent = null)
    {
        AmountNum = amountNum;
        Msg = msg;
        ConfirmEvent = cfmEvent;
        CancelEvent = calEvent;
        itemID = id;
    }
}
public class ConfirmParam
{
    public Action confirmAction;
    public string showText;
    public int cd;
}
public class CommonTipsParam : Object
{
    public Action ConfirmEvent { get; private set; }
    public Action CancelEvent { get; private set; }
    public Action<bool> NotShowAgainEvent { get; private set; }
    public string Msg { get; private set; }
    public bool ShowAgain { get; private set; }

    public CommonTipsParam() { }

    public CommonTipsParam(string msg, Action cfmEvent, Action calEvent = null, bool showAgain = false, Action<bool> notShowAgainEvent = null)
    {
        Msg = msg;
        ConfirmEvent = cfmEvent;
        CancelEvent = calEvent;
        ShowAgain = showAgain;
        NotShowAgainEvent = notShowAgainEvent;
    }
}
public class ConsumeTipsParam : Object
{
    public Action ConfirmEvent { get; private set; }
    public Action CancelEvent { get; private set; }
    public string Msg { get; private set; }
    public int itemID;
    public int itemNum;
    public ConsumeTipsParam() { }
    public ConsumeTipsParam(string msg, Action cfmEvent, Action calEvent, int id, int num = 1)
    {
        Msg = msg;
        itemID = id;
        itemNum = num;
        ConfirmEvent = cfmEvent;
        CancelEvent = calEvent;
    }
}
