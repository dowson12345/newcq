using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

[RequireComponent(typeof(TMP_Text))]
public class LinkOpener : MonoBehaviour, IPointerClickHandler
{
    public TextMeshProUGUI textpro;
    private UnityAction<int,string, string> onClick = null;

    public void AddOnLinkListener(UnityAction<int,string, string> click)
    {
        if (textpro == null)
        {
            textpro = GetComponent<TextMeshProUGUI>();
            textpro.raycastTarget = true;
        }
        onClick = null;
        onClick = click;
       
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (textpro!=null&& onClick!=null) 
        {
            TMP_Text pTextMeshPro = GetComponent<TMP_Text>();
            int linkIndex = TMP_TextUtilities.FindIntersectingLink(pTextMeshPro, eventData.position, textpro.canvas.worldCamera);
            if (linkIndex != -1)
            {
                TMP_LinkInfo linkInfo = textpro.textInfo.linkInfo[linkIndex];
                onClick(linkIndex,linkInfo.GetLinkID(), linkInfo.GetLinkText());
            }
        }
    }
}
