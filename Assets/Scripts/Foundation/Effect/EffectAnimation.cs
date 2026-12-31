using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 1000以前shader专用
/// </summary>
public enum CurveType
{
    Dissolve = 1,
    UVOffsetX = 2,
    UVOffsetY = 3,
    MASKUVOffsetX = 4,
    MASKUVOffsetY = 5,
    ALPHA = 6,
    PositionX = 1000,
    PositionY = 1001,
    PositionZ = 1002,
    PositionXYZ = 1003,
    ScaleXYZ = 1020,
    RotationX = 1030,
    RotationY = 1031,
    RotationZ = 1032,
    RotationXYZ = 1033,
}
public class EffectAnimation : MonoBehaviour
{
    public List<ColorAnimation> colorCurves = new List<ColorAnimation>();
    public List<CurveAnimation> valueCurves = new List<CurveAnimation>();
    private Material material;
    private Vector3 originPosition;
    void Start()
    {
        material = GetComponent<MeshRenderer>().material;
        originPosition = transform.localPosition;
    }
    private void OnEnable()
    {
        foreach (var item in colorCurves)
        {
            item.stateTime = 0;
            item.propertyID = Shader.PropertyToID(item.propertyName);
        }
        foreach (var item in valueCurves)
        {
            item.stateTime = 0;
            item.propertyName = GetCurveName(item.curveType);
            item.propertyID = Shader.PropertyToID(item.propertyName);
        }
    }
    private void Update()
    {
        UpdateInternal(Time.deltaTime);
    }

    public void UpdateInternal(float deltaTime)
    {
        if (null == material) return;
        foreach (var item in colorCurves)
        {
            if (!item.enable) continue;
            UpdateColor(item, deltaTime);
        }
        foreach (var item in valueCurves)
        {
            if (!item.enable) continue;

            UpdateCurve(item, deltaTime);
        }
    }

    void UpdateColor(ColorAnimation colorAnimation, float deltaTime)
    {
        if (material == null)
        {
            return;
        }
        colorAnimation.stateTime += deltaTime;
        if (colorAnimation.stateTime > colorAnimation.time)
        {
            if (colorAnimation.loop)
            {
                colorAnimation.stateTime = 0;
            }
            else
            {
                colorAnimation.stateTime = colorAnimation.time;
            }
        }
        float t = colorAnimation.stateTime / Mathf.Max(0.00001f, colorAnimation.time);
        float curveValue = colorAnimation.curve.Evaluate(t);
        Color currentColor = Color.Lerp(colorAnimation.startColor, colorAnimation.endColor, curveValue);
#if UNITY_EDITOR
        material.SetColor(colorAnimation.propertyName, currentColor);
#else
        material.SetColor(colorAnimation.propertyID, currentColor);
#endif
    }
    void UpdateCurve(CurveAnimation curveAnimation, float deltaTime)
    {

        curveAnimation.stateTime += deltaTime;
        if (curveAnimation.stateTime > curveAnimation.time)
        {
            if (curveAnimation.loop)
            {
                curveAnimation.stateTime = 0;
            }
            else
            {
                curveAnimation.stateTime = curveAnimation.time;
            }
        }
        float t = curveAnimation.stateTime / Mathf.Max(0.00001f, curveAnimation.time);
        float curveValue = curveAnimation.curve.Evaluate(t);
        int curveType = (int)curveAnimation.curveType;
        if (curveType < 1000)//shader
        {
#if UNITY_EDITOR
            curveAnimation.propertyName = GetCurveName(curveAnimation.curveType);
#endif
            if (curveType == (int)CurveType.UVOffsetX)
            {
                OffsetMapUVX(curveValue, curveAnimation);
            }
            else if (curveType == (int)CurveType.UVOffsetY)
            {
                OffsetMapUVY(curveValue, curveAnimation);
            }
            else if (curveType == (int)CurveType.MASKUVOffsetX)
            {
                OffsetMapUVX(curveValue, curveAnimation);
            }
            else if (curveType == (int)CurveType.MASKUVOffsetY)
            {
                OffsetMapUVY(curveValue, curveAnimation);
            }
            else
            {
                if (material != null)
                {
#if UNITY_EDITOR
                    material.SetFloat(curveAnimation.propertyName, curveValue * curveAnimation.vaule);
#else
                    material.SetFloat(curveAnimation.propertyID, curveValue * curveAnimation.vaule);
#endif
                }
            }
        }
        else if (curveType >= (int)CurveType.PositionX && curveType <= (int)CurveType.PositionXYZ)
        {
            UpdateGameObjectPosition(curveAnimation, curveValue);
        }
        else if (curveType == (int)CurveType.ScaleXYZ)
        {
            transform.localScale = Vector3.one * curveValue * curveAnimation.vaule;
        }
        else if (curveType >= (int)CurveType.RotationX && curveType <= (int)CurveType.RotationXYZ)
        {
            UpdateGameObjectRotation(curveAnimation, curveValue);
        }
    }
    private void UpdateGameObjectRotation(CurveAnimation curveAnimation, float curveValue)
    {
        Vector3 angle = Vector3.zero;
        if (curveAnimation.curveType == CurveType.RotationX)
        {
            angle.x = curveValue * curveAnimation.vaule;
        }
        else if (curveAnimation.curveType == CurveType.RotationY)
        {
            angle.y = curveValue * curveAnimation.vaule;
        }
        else if (curveAnimation.curveType == CurveType.RotationZ)
        {
            angle.z = curveValue * curveAnimation.vaule;
        }
        else if (curveAnimation.curveType == CurveType.RotationXYZ)
        {
            angle = new Vector3(curveValue * curveAnimation.vaule, curveValue * curveAnimation.vaule, curveValue * curveAnimation.vaule);
        }
        Vector3 nowAngle = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(angle);
    }

    private void UpdateGameObjectPosition(CurveAnimation curveAnimation, float curveValue)
    {
        Vector3 addPos = Vector3.zero;
        if (curveAnimation.curveType == CurveType.PositionX)
        {
            addPos.x = curveValue * curveAnimation.vaule;
        }
        else if (curveAnimation.curveType == CurveType.PositionY)
        {
            addPos.y = curveValue * curveAnimation.vaule;
        }
        else if (curveAnimation.curveType == CurveType.PositionZ)
        {
            addPos.z = curveValue * curveAnimation.vaule;
        }
        else if (curveAnimation.curveType == CurveType.PositionXYZ)
        {
            addPos = new Vector3(curveValue * curveAnimation.vaule, curveValue * curveAnimation.vaule, curveValue * curveAnimation.vaule);
        }
        transform.localPosition = originPosition + addPos;
    }
    private void OffsetMapUVX(float curveValue, CurveAnimation curveAnimation)
    {
        if (material == null)
        {
            return;
        }
#if UNITY_EDITOR
        if (curveAnimation != null)
        {
            Vector4 vector4 = material.GetVector(curveAnimation.propertyName);
            vector4.z = curveValue * curveAnimation.vaule;
            material.SetVector(curveAnimation.propertyName, vector4);
        }
#else
        if(curveAnimation != null){
            Vector4 vector4 = material.GetVector(curveAnimation.propertyID);
            vector4.z = curveValue * curveAnimation.vaule;
            material.SetVector(curveAnimation.propertyID, vector4);
        }
        
#endif
    }
    private void OffsetMapUVY(float curveValue, CurveAnimation curveAnimation)
    {
#if UNITY_EDITOR
        Vector4 vector4 = material.GetVector(curveAnimation.propertyName);
        vector4.w = curveValue * curveAnimation.vaule;
        material.SetVector(curveAnimation.propertyName, vector4);
#else
        Vector4 vector4 = material.GetVector(curveAnimation.propertyID);
        vector4.w = curveValue * curveAnimation.vaule;
        material.SetVector(curveAnimation.propertyID, vector4);
#endif
    }
    private string GetCurveName(CurveType curveType)
    {
        string propertyName = string.Empty;
        switch (curveType)
        {
            case CurveType.Dissolve:
                propertyName = "_Dissolve";
                break;
            case CurveType.UVOffsetX:
                propertyName = "_BaseMap_ST";
                break;
            case CurveType.UVOffsetY:
                propertyName = "_BaseMap_ST";
                break;
            case CurveType.MASKUVOffsetX:
                propertyName = "_MaskMap_ST";
                break;
            case CurveType.MASKUVOffsetY:
                propertyName = "_MaskMap_ST";
                break;
            case CurveType.ALPHA:
                propertyName = "_Alpha";
                break;
        }
        return propertyName;
    }
}
