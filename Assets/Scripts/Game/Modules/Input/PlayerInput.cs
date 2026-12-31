using System;
using System.Collections;
using System.Collections.Generic;
using Animancer;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerInput : IGameInput
{
    private static PlayerInput instance;
    public static PlayerInput Instance => instance ?? (instance = new PlayerInput());

    private Action genPlatform;
    private PointerEventData eventDataCurrentPosition;
    private List<RaycastResult> results = new List<RaycastResult>();
    private Vector2 downPos = Vector2.zero;
    private float touchDis = 0f;
    private int fingerId = -1;
    private bool zooming = false;
    private bool lockDrag = false;
    private KeyCode jumpCode;
    private KeyCode upCode;
    private KeyCode downCode;
    private KeyCode leftCode;
    private KeyCode rightCode;
    public bool EnableJump { get; set; } = true;
    private PlayerInput()
    {
        switch (Application.platform)
        {
            case RuntimePlatform.WindowsPlayer:
            case RuntimePlatform.WindowsEditor:
                genPlatform = GenMouse;
                jumpCode = KeyCode.Space;
                upCode = KeyCode.W;
                downCode = KeyCode.S;
                leftCode = KeyCode.A;
                rightCode = KeyCode.D;
                break;
#if UNITY_OPENHARMONY
            case RuntimePlatform.OpenHarmony:
#endif
            case RuntimePlatform.IPhonePlayer:
            case RuntimePlatform.Android:
                genPlatform = GenTouch;
                break;
        }
        eventDataCurrentPosition = new PointerEventData(UnityEngine.EventSystems.EventSystem.current);
    }
    public override void ReleaseKeys()
    {
        base.ReleaseKeys();
        Horizontal = 0;
        Vertical = 0;
        Jump = false;
        DragDelta = Vector2.zero;
        ClickPos = Vector3.zero;
        ScrollDelta = 0;
        SelectPlayer = false;
        SelectMonster = false;
        JoyDragging = false;
    }
    public void OnUpdate()
    {
        if (Enable)
        {
            GenInput();
        }
    }
    public void OnLateUpdate()
    {
        ReleaseKeys();
        VirtualInput.Instance.ReleaseKeys();
    }
    private void GenInput()
    {
        genPlatform();
        if (DragDelta == Vector2.zero)
        {
            DragDelta = VirtualInput.Instance.DragDelta;
        }
        if (ClickPos == Vector3.zero)
        {
            ClickPos = VirtualInput.Instance.ClickPos;
        }
        if (Mathf.Approximately(ScrollDelta, 0))
        {
            ScrollDelta = VirtualInput.Instance.ScrollDelta;
        }
        if (Mathf.Abs(DragDelta.x) > GameConfig.NotCancelSelCameraOffset || Mathf.Abs(DragDelta.y) > GameConfig.NotCancelSelCameraOffset || !Mathf.Approximately(ScrollDelta, 0))
        {
            CameraChanged = true;
        }
        Jump = EnableJump ? (Input.GetKeyDown(jumpCode) || VirtualInput.Instance.Jump) : false;
        SelectPlayer = VirtualInput.Instance.SelectPlayer;
        SelectMonster = VirtualInput.Instance.SelectMonster;
        JoyDragging = VirtualInput.Instance.JoyDragging;
        if (VirtualInput.Instance.Horizontal != 0)
        {
            Horizontal = VirtualInput.Instance.Horizontal;
        }
        else
        {
            if (Input.GetKey(rightCode))
            {
                Horizontal = 1;
            }
            else if (Input.GetKey(leftCode))
            {
                Horizontal = -1;
            }
        }
        if (VirtualInput.Instance.Vertical != 0)
        {
            Vertical = VirtualInput.Instance.Vertical;
        }
        else
        {
            if (Input.GetKey(upCode))
            {
                Vertical = 1;
            }
            else if (Input.GetKey(downCode))
            {
                Vertical = -1;
            }
        }
        CameraChanged = CameraChanged || VirtualInput.Instance.CameraChanged;
    }
    private void GenMouse()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (!IsTouchOnUI(Input.mousePosition))
            {
                downPos = Input.mousePosition;
            }
        }
        else if (Input.GetMouseButton(0))
        {
            if (downPos != Vector2.zero)
            {
                DragDelta = new Vector2(Input.mousePosition.x - downPos.x, Input.mousePosition.y - downPos.y);
                downPos = Input.mousePosition;
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            if (!IsTouchOnUI(Input.mousePosition))
            {
                if (!downPos.Equals(Vector2.zero))
                {
                    ClickPos = Input.mousePosition;
                }

            }
            else
            {
                CameraChanged = false;
            }
            downPos = Vector2.zero;
        }
        else if (!Mathf.Approximately(Input.mouseScrollDelta.y, 0))
        {
            ScrollDelta = Input.mouseScrollDelta.y;
        }
    }
    private void GenTouch()
    {
        int count = Input.touchCount;
        if (count == 0)
        {
            downPos = Vector2.zero;
            touchDis = 0;
            fingerId = -1;
            zooming = false;
            lockDrag = false;
        }
        else
        {
            Touch touch0 = Input.GetTouch(0);
            if (touch0.phase == TouchPhase.Began)
            {
                if (!lockDrag && !IsTouchOnUI(touch0.position))
                {
                    if (fingerId == -1 || touch0.fingerId == fingerId)
                    {
                        fingerId = touch0.fingerId;
                        downPos = touch0.position;
                    }
                }
            }
            else if (touch0.phase == TouchPhase.Moved)
            {
                if (touch0.fingerId == fingerId)
                {
                    if (!zooming)
                    {
                        DragDelta = touch0.position - downPos;
                        downPos = touch0.position;
                    }
                }
            }
            else if (touch0.phase == TouchPhase.Ended)
            {
                if (touch0.fingerId == fingerId)
                {
                    if (!zooming && !IsTouchOnUI(touch0.position))
                    {
                        ClickPos = touch0.position;
                    }
                    else
                    {
                        CameraChanged = false;
                    }
                    downPos = Vector2.zero;
                    fingerId = -1;
                }
                if (zooming)
                {
                    downPos = Vector2.zero;
                    touchDis = 0f;
                    fingerId = -1;
                    zooming = false;
                }
            }
            if (Input.touchCount > 1)
            {
                Touch touch1 = Input.GetTouch(1);
                if (touch1.phase == TouchPhase.Began)
                {
                    if (!lockDrag && !IsTouchOnUI(touch1.position))
                    {
                        if (fingerId == -1 || touch1.fingerId == fingerId)
                        {
                            fingerId = touch1.fingerId;
                            downPos = touch1.position;
                        }
                        else
                        {
                            zooming = true;
                            lockDrag = true;
                            touchDis = Vector2.Distance(touch0.position, touch1.position);
                        }
                    }
                }
                if (touch1.phase == TouchPhase.Moved || touch0.phase == TouchPhase.Moved)
                {
                    if (zooming)
                    {
                        float tempDis = Vector2.Distance(touch0.position, touch1.position);
                        ScrollDelta = tempDis - touchDis;
                        touchDis = tempDis;
                    }
                    else if (touch1.phase == TouchPhase.Moved && touch1.fingerId == fingerId)
                    {
                        DragDelta = touch1.position - downPos;
                        downPos = touch1.position;
                    }
                }
                if (touch1.phase == TouchPhase.Ended)
                {
                    if (touch1.fingerId == fingerId)
                    {
                        if (!zooming && !IsTouchOnUI(touch1.position))
                        {
                            ClickPos = touch1.position;
                        }
                        else
                        {
                            CameraChanged = false;
                        }
                        downPos = Vector2.zero;
                        fingerId = -1;
                    }
                    if (zooming)
                    {
                        downPos = Vector2.zero;
                        touchDis = 0f;
                        fingerId = -1;
                        zooming = false;
                    }
                }
            }
        }
    }
    private bool IsTouchOnUI(Vector2 position)
    {
        eventDataCurrentPosition.pressPosition = position;
        eventDataCurrentPosition.position = position;
        results.Clear();
        EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
        return results.Count > 0;
    }
    public void Reset()
    {
        ReleaseKeys();
        downPos = Vector2.zero;
    }
}
