using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(SpriteRenderer))]
public class FrameAnimtion : MonoBehaviour
{
    [SerializeField]
    public Sprite[] sprites;
    public bool loop;
    public int fps = 30;
    private float frameTime;
    private float stateTime;
    private int frameIndex;
    private SpriteRenderer spriteRenderer;
    public bool playing = true;
    // Start is called before the first frame update
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void OnEnable()
    {
        playing = true;
        frameIndex = -1;
        frameTime = 1f / fps;
        stateTime = 0f;
        spriteRenderer.enabled = true;
        if (null == sprites || sprites.Length == 0) return;
        spriteRenderer.sprite = sprites[0];
    }
    void Update()
    {
        if (!playing || sprites.Length == 0) return;
        stateTime += Time.deltaTime;
        int index = (int)(stateTime / frameTime);
        index = index % sprites.Length;
        if (index != frameIndex)
        {
            frameIndex = index;
            spriteRenderer.sprite = sprites[frameIndex];
        }
        if (!loop && frameIndex == sprites.Length - 1)
        {
            playing = false;
        }
    }
}
