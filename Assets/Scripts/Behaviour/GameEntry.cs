using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GameEntry : MonoBehaviour
{
    public Action update;
    public Action fixedUpdate;
    public Action lateUpdate;
    public Action drawGizmo;
    public Action destroy;
    public Action onApplicationQuit;
    public Action<bool> onApplicationFocus;
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    // Start is called before the first frame update
    void Start()
    {
        //Game.Instance.SetMonobehaviour(this);
    }

    // Update is called once per frame
    void Update()
    {
        update?.Invoke();
    }
    private void FixedUpdate()
    {
        fixedUpdate?.Invoke();
    }
    private void LateUpdate()
    {
        lateUpdate?.Invoke();
    }
    private void OnDrawGizmos()
    {
        drawGizmo?.Invoke();
    }
    private void OnDestroy()
    {
        destroy?.Invoke();
    }
    private void OnApplicationFocus(bool focus)
    {
        onApplicationFocus?.Invoke(focus);
    }
    private void OnApplicationQuit()
    {
        onApplicationQuit?.Invoke();
    }
}
