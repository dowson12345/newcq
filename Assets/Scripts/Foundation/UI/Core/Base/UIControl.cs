using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace GF
{
    public abstract class UIControl : UIBehaviour
    {
        [HideInInspector]
        public RectTransform rectTrans;
        private Gray gray;
        public bool Gray
        {
            set
            {
                if (null == gray)
                {
                    gray = gameObject.AddComponent<Gray>();
                }
                gray.Value = value;
            }
            get
            {
                return gray == null ? false : gray.Value;
            }
        }
        public virtual void SetReference()
        {
            rectTrans = GetComponent<RectTransform>();
        }
        public abstract void Init();
        protected override void Start()
        {
            base.Start();
        }
        public virtual void Release()
        {

        }
        public void SetActive(bool isShow) 
        {
            gameObject.SetActive(isShow);
        }
    }
}
