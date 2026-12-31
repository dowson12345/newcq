using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShaker : MonoBehaviour
{
    private Vector3 lastVector;
    private float sinceShakeTime = 0.0f;
    private float shakeIntensity = 0.2f;
    private int frame;
    private int nowFrame;
    private Vector2 shakeScale;
    private void Update()
    {
        if (sinceShakeTime > 0)
        {
            nowFrame++;
            if (nowFrame > frame)
            {
                transform.localPosition = transform.localPosition - lastVector;
            }
            sinceShakeTime -= Time.deltaTime;
        }
    }
    private void LateUpdate()
    {
        if (sinceShakeTime > 0.0f)
        {
            if (nowFrame >= frame)
            {
                nowFrame = 0;
                lastVector = Random.insideUnitCircle * shakeIntensity * shakeScale;
                transform.localPosition = transform.localPosition + lastVector;
            }
        }
    }
    public void Shake(float amount, float time, Vector2 shakeScale, int frame = 0)
    {
        this.shakeScale = shakeScale;
        shakeIntensity = amount;
        sinceShakeTime = time;
        this.frame = frame;
        nowFrame = frame;
    }
}
