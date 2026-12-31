using TMPro;
using UnityEngine;

namespace NewCq
{
    public sealed class StatusPanel : BasePanel
    {
        PlayerActor player;
        TMP_Text status, notice;

        public override void OnInit()
        {
            base.OnInit();
            var root = displayObject.transform;
            status = root.Find("Status/Label").GetComponent<TMP_Text>();
            notice = root.Find("Notice/Label").GetComponent<TMP_Text>();
            status.font = notice.font = ((CityDialog)dlg).Font;
        }

        public override void OnResume(object data = null)
        {
            Unbind();
            player = World.Player;
            if (player == null) return;
            player.StatusChanged += Refresh;
            Refresh();
        }

        void Unbind()
        {
            if (player != null) player.StatusChanged -= Refresh;
            player = null;
        }

        public override void OnPause() => Unbind();

        public override void OnDestroy()
        {
            Unbind();
            base.OnDestroy();
        }

        void Refresh()
        {
            string text = $"HP {player.Hp}   MP {player.Mp}";
            if (player.Kills is int kills) text += $"   击杀 {kills}";
            status.text = text;
            int life = player.TargetHp;
            notice.text = player.Notice ?? (life > 0 ? $"目标 HP {life}" : player.MapName);
            notice.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(notice.text));
        }
    }
}
