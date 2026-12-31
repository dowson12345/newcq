using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IGameInput
{
    public bool Enable { get; set; } = true;
    // public virtual bool Up { get; set; }
    // public virtual bool Down { get; set; }
    // public virtual bool Left { get; set; }
    // public virtual bool Right { get; set; }
    public virtual bool Jump { get; set; }
    public virtual float Horizontal { get; set; }
    public virtual float Vertical { get; set; }
    public virtual Vector2 DragDelta { get; set; }
    public virtual Vector3 ClickPos { get; set; }
    public virtual float ScrollDelta { get; set; }
    public virtual bool SelectPlayer { get; set; }
    public virtual bool SelectMonster { get; set; }
    public virtual bool JoyDragging { get; set; }
    public virtual bool CameraChanged { get; set; }
    public virtual void ReleaseKeys()
    {
    }
}
