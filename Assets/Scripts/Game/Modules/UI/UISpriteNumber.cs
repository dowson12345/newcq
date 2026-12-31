using System.Collections;
using System.Collections.Generic;
using GF;
using UnityEngine;

public class UISpriteNumber
{
    private List<UIImage> images;
    private Dictionary<UIImage, Animation> anims;
    private RectTransform root;
    private bool withAnim;
    public int nowNumber;
    public UISpriteNumber(RectTransform root, UIImage img, bool withAnim = false)
    {
        this.root = root;
        this.withAnim = withAnim;
        images = new List<UIImage>(4);
        images.Add(img);
        img.gameObject.SetActive(false);
        for (int i = 0; i < 3; i++)
        {
            AddOneNumber();
        }
        if (withAnim)
        {
            anims = new Dictionary<UIImage, Animation>();
            foreach (var item in images)
            {
                anims[item] = item.gameObject.GetComponent<Animation>();
            }
        }
    }
    public void SetNumber(string numberAddress, int number)
    {
        this.nowNumber = number;
        string numberStr = number.ToString();
        if (numberStr.Length > images.Count)
        {
            for (int i = 0; i < numberStr.Length - images.Count; i++)
            {
                AddOneNumber();
            }
        }
        for (int i = 0; i < images.Count; i++)
        {
            UIImage image = images[i];
            if (i < numberStr.Length)
            {
                image.gameObject.SetActive(true);
                image.SetSpriteWithAddresssSync(numberAddress.Replace("{0}", numberStr[i].ToString()));
                if (withAnim)
                {
                    anims[image].Play();
                }
            }
            else
            {
                image.gameObject.SetActive(false);
            }
        }
    }
    private void AddOneNumber()
    {
        GameObject imgTemp = GameObject.Instantiate(images[0].gameObject, root);
        imgTemp.gameObject.SetActive(false);
        images.Add(imgTemp.GetComponent<UIImage>());
    }
}
