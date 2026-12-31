using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using GF;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class UIContainerExtendion
{
    public static string pattern = @"\{(?<index>\d+)\}";//匹配占位符
    public static void SetI18N(this UIContainer container)
    {
        I18NBind[] i18NBinds = container.GetComponentsInChildren<I18NBind>(true);
        foreach (var item in i18NBinds)
        {
            SetI18N(item.gameObject);
        }
    }
    public static void SetI18N(this GameObject gameObject)
    {
        I18NBind i18NBind = gameObject.GetComponent<I18NBind>();
        //如果有占位符的，具体逻辑里面再动态设置，这边不做处理。
        string str = Game.Instance.I18N.GetStr(i18NBind.textID);
        MatchCollection matches = Regex.Matches(str, pattern);
        if (matches.Count > 0)
        {
            return;
        }

        Graphic graphic = gameObject.GetComponent<Graphic>();
        if (graphic is TextMeshProUGUI label)
        {
            label.text = Game.Instance.I18N.GetStr(i18NBind.textID);
        }
        else if (graphic is Image image)
        {
            image.SetSpriteWithAddresssSync(Game.Instance.I18N.GetStr(i18NBind.textID));
        }
    }
}
