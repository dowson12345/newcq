using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GF
{
    public class Gray : MonoBehaviour
    {
        private List<Graphic> lstGraphics = new List<Graphic>();
        private List<Material> materials = new List<Material>();
        public bool gray;
        private Material grayMaterial;
        private YooAsset.AssetHandle shaderHandle;
        private void Awake()
        {
            shaderHandle = YooAsset.YooAssets.LoadAssetSync<Shader>("Assets/ResourcesAB/UIShaders/UIGray.shader");
            grayMaterial = new Material((Shader)shaderHandle.AssetObject);
            GetComponentsInChildren<Graphic>(true, lstGraphics);
            Graphic self = GetComponent<Graphic>();
            if (null != self)
            {
                lstGraphics.Add(self);
            }
            for (int i = 0; i < lstGraphics.Count; i++)
            {
                materials.Add(lstGraphics[i].material);
            }
        }
        public bool Value
        {
            set
            {
                if (this.gray == value) return;
                this.gray = value;
                if (gray)
                {
                    for (int i = 0; i < lstGraphics.Count; i++)
                    {
                        lstGraphics[i].material = grayMaterial;
                    }
                }
                else
                {
                    for (int i = 0; i < lstGraphics.Count; i++)
                    {
                        lstGraphics[i].material = materials[i];
                    }
                }
            }
            get => gray;
        }
        public void OnDestroy()
        {
            Destroy(grayMaterial);
            if (shaderHandle != null && shaderHandle.IsValid) shaderHandle.Release();
        }
    }
}
