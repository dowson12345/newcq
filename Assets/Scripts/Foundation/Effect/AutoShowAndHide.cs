using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoShowAndHide : MonoBehaviour
{
    [Header("延迟出现")]
    public float delay = 0;
    [Header("持续时间")]
    public float lifeTime = 10;

    private float stateTime;
    private MeshRenderer[] meshRenderers;
    private EffectAnimation[] effectAnimations;
    private void Awake()
    {
        meshRenderers = gameObject.GetComponentsInChildren<MeshRenderer>();
        effectAnimations = gameObject.GetComponentsInChildren<EffectAnimation>();
    }
    private void OnEnable()
    {
        stateTime = 0;
        foreach (var item in meshRenderers)
        {
            item.enabled = false;
        }
        foreach (var item in effectAnimations)
        {
            item.enabled = false;
        }
        StartCoroutine(Show());
    }
    IEnumerator Show()
    {
        yield return new WaitForSeconds(delay);
        foreach (var item in meshRenderers)
        {
            item.enabled = true;
        }
        foreach (var item in effectAnimations)
        {
            item.enabled = true;
            item.UpdateInternal(0);
        }
        StartCoroutine(Hide());
    }
    IEnumerator Hide()
    {
        yield return new WaitForSeconds(lifeTime);
        foreach (var item in meshRenderers)
        {
            item.enabled = false;
        }
        foreach (var item in effectAnimations)
        {
            item.enabled = false;
        }
    }
    private void OnDisable()
    {
        StopAllCoroutines();
    }
}
