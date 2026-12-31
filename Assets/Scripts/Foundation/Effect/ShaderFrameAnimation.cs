using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShaderFrameAnimation : MonoBehaviour
{
    [Header("帧间隔")]
    public float duration = 1 / 30f;
    [Header("行数")]
    public int row = 1;
    [Header("列数")]
    public int col = 1;
    [Header("是否循环")]
    public bool loop;
    [HideInInspector]
    public float speed = 1;
    private int nowIndex = 0;
    private float stateTime = 0;
    private Material material;
    private void Awake()
    {
        material = GetComponent<MeshRenderer>().material;
        material.EnableKeyword("_ANIM");
    }
    private void OnEnable()
    {
        nowIndex = 0;
        stateTime = 0;
        UpdateMaterialProperties();
    }

    void Update()
    {
        stateTime += Time.deltaTime * speed;
        if (stateTime >= duration)
        {
            stateTime -= duration;
            nowIndex++;
            if (nowIndex >= row * col)
            {
                if (loop)
                {
                    nowIndex = 0;
                }
                else
                {
                    nowIndex = row * col - 1;
                }
            }
            UpdateMaterialProperties();
        }
    }
    void UpdateMaterialProperties()
    {
        material.SetFloat("_Rows", row);
        material.SetFloat("_Cols", col);
        material.SetFloat("_FrameIndex", nowIndex);
    }
}
