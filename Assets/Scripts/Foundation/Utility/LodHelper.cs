using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum GameLodType
{
    High = 1,
    Middle = 2,
    Low = 3,
    VeryLow = 4
}
public class LodHelper
{
    public static GameLodType GetLodType(Transform cameraTransform, Vector3 playerPos, float[] lodDistance)
    {
        Vector3 offset = playerPos - cameraTransform.position;
        float dir = Vector3.Dot(offset, cameraTransform.forward);
        if (dir < 0)
        {
            return GameLodType.VeryLow;
        }
        else
        {
            float sqrDistance = Vector3.SqrMagnitude(offset);
            if (sqrDistance <= lodDistance[0])
            {
                return GameLodType.High;
            }
            else if (sqrDistance > lodDistance[0] && sqrDistance <= lodDistance[1])
            {
                return GameLodType.Middle;
            }
            else
            {
                return GameLodType.Low;
            }
        }
    }
}
