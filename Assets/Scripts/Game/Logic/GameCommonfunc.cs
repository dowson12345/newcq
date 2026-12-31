using UnityEngine;
using UnityEngine.UI;
using YooAsset;
using GF;

public static class GameCommonfunc
{
    public static void SetSpriteWithAddresssSync(this UIImage uiImage, string spriteAddress, bool setNativeSize = false)
    {
        uiImage.spriteAddress = spriteAddress;
        AssetHandle handle = Game.Instance.AssetMgr.LoadSprite(spriteAddress);
        uiImage.SetSprite(handle.AssetObject as Sprite);
        if (setNativeSize)
        {
            uiImage.SetNativeSize();
        }
        handle.Release();
    }
    public static void SetSpriteWithAddresssSync(this Image uiImage, string spriteAddress, bool setNativeSize = false)
    {
        AssetHandle handle = Game.Instance.AssetMgr.LoadSprite(spriteAddress);
        uiImage.sprite = handle.AssetObject as Sprite;
        if (setNativeSize)
        {
            uiImage.SetNativeSize();
        }
        handle.Release();
    }
}
