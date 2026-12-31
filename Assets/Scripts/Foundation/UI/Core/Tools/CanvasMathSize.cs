using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace GF
{
    public class CanvasMathSize : MonoBehaviour
    {
        private CanvasScaler canvasScaler;
        private void Awake()
        {
            canvasScaler = GetComponent<CanvasScaler>();
            float sp = (float)Screen.width / (float)Screen.height;
            if (sp > ((float)16 / 9))
            {
                canvasScaler.matchWidthOrHeight = 1;
            }
            else
            {
                canvasScaler.matchWidthOrHeight = 0;
            }
        }
    }
}
