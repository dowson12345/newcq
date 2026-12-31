using UnityEngine;

public static class BoundsExtention
{
    private static int ComputeOutCode(Vector4 projectionPos)
    {
        int code = 0;
        if (projectionPos.x < -projectionPos.w) code |= 1;
        if (projectionPos.x > projectionPos.w) code |= 2;
        if (projectionPos.y < -projectionPos.w) code |= 4;
        if (projectionPos.y > projectionPos.w) code |= 8;
        if (projectionPos.z < -projectionPos.w) code |= 16;
        if (projectionPos.z > projectionPos.w) code |= 32;
        return code;
    }
    public static bool CheckBoundsInCamera(this Bounds bound, Camera camera)
    {
        Vector4 worldPos = Vector4.one;
        int code = 63;
        for (int i = -1; i <= 1; i += 2)
        {
            for (int j = -1; j <= 1; j += 2)
            {
                for (int k = -1; k <= 1; k += 2)
                {
                    worldPos.x = bound.center.x + i * bound.extents.x;
                    worldPos.y = bound.center.y + j * bound.extents.y;
                    worldPos.z = bound.center.z + k * bound.extents.z;

                    code &= ComputeOutCode(camera.projectionMatrix * camera.worldToCameraMatrix * worldPos);
                }
            }
        }
        return code == 0 ? true : false;
    }
    public static bool CheckBoundsInCamera(this Vector3[] boundVertexs, Camera camera)
    {
        Vector4 worldPos = Vector4.one;
        int code = 63;
        foreach (var item in boundVertexs)
        {
            worldPos.x = item.x;
            worldPos.y = item.y;
            worldPos.z = item.z;
            code &= ComputeOutCode(camera.projectionMatrix * camera.worldToCameraMatrix * worldPos);
        }
        return code == 0 ? true : false;
    }
    public static void GetBoundVertex(this Bounds bounds, Vector3[] vertex)
    {
        float deltaX = Mathf.Abs(bounds.extents.x);
        float deltaY = Mathf.Abs(bounds.extents.y);
        float deltaZ = Mathf.Abs(bounds.extents.z);
        vertex[0] = bounds.center + new Vector3(-deltaX, deltaY, -deltaZ);//上后左
        vertex[1] = bounds.center + new Vector3(deltaX, deltaY, -deltaZ);//上后右
        vertex[2] = bounds.center + new Vector3(deltaX, deltaY, deltaZ);//上前右
        vertex[3] = bounds.center + new Vector3(-deltaX, deltaY, deltaZ);//上前左
        vertex[4] = bounds.center + new Vector3(-deltaX, -deltaY, -deltaZ);//下前左
        vertex[5] = bounds.center + new Vector3(deltaX, -deltaY, -deltaZ);//下前右
        vertex[6] = bounds.center + new Vector3(deltaX, -deltaY, deltaZ);//下后右
        vertex[7] = bounds.center + new Vector3(-deltaX, -deltaY, deltaZ);//下后左
    }
}