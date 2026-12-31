using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VirtualInput : IGameInput
{
    private static VirtualInput instance;
    public static VirtualInput Instance => instance ?? (instance = new VirtualInput());
    private VirtualInput()
    {
    }

    private bool jump = false;
    public override bool Jump
    {
        get
        {
            bool v = jump;
            jump = false;
            return v;
        }
        set => jump = value;
    }
    private Vector2 dragDelta = Vector2.zero;
    public override Vector2 DragDelta
    {
        get
        {
            Vector2 v = dragDelta;
            dragDelta = Vector2.zero;
            return v;
        }
        set => dragDelta = value;
    }
    private Vector3 clickPos = Vector3.zero;
    public override Vector3 ClickPos
    {
        get
        {
            Vector3 v = clickPos;
            clickPos = Vector3.zero;
            return v;
        }
        set => clickPos = value;
    }
    private float scrollDelta = 0f;
    public override float ScrollDelta
    {
        get
        {
            float v = scrollDelta;
            scrollDelta = 0f;
            return v;
        }
        set => scrollDelta = value;
    }
    private bool selectPlayer;
    public override bool SelectPlayer
    {
        get
        {
            bool v = selectPlayer;
            selectPlayer = false;
            return v;
        }
        set => selectPlayer = value;
    }
    private bool selectMonster;
    public override bool SelectMonster
    {
        get
        {
            bool v = selectMonster;
            selectMonster = false;
            return v;
        }
        set => selectMonster = value;
    }
    private bool joyDragging;
    public override bool JoyDragging
    {
        get
        {
            bool v = joyDragging;
            joyDragging = false;
            return v;
        }
        set => joyDragging = value;
    }
    public override void ReleaseKeys()
    {
        base.ReleaseKeys();
        Horizontal = 0;
        Vertical = 0;
        Jump = false;
        DragDelta = Vector2.zero;
        ClickPos = Vector2.zero;
        ScrollDelta = 0;
        SelectPlayer = false;
        SelectMonster = false;
        JoyDragging = false;
    }
}
