using GF;
using TMPro;
using UnityEngine;

namespace NewCq
{
    public sealed class CityDialog : BaseDialog
    {
        [UIName("Panelzhujiemian")] UINode main = null;
        [UIName("Textrenwudengji")] UILabel level = null;
        [UIName("Buttonbeibao")] UIButton bagButton = null;
        [UIName("Imageyoushang")] UIImage mapRoot = null;
        [UIName("Panelyouxia")] UINode skillRoot = null;

        internal TMP_FontAsset Font => ((TMP_Text)level.graphic).font;
        PlayerActor player;
        MiniMapPanel miniMap;
        SkillPanel skills;

        public override void OnInit()
        {
            base.OnInit();
            HideIrrelevant(main.transform);
            bagButton.onClick.AddListener(BagDialog.Open);
            miniMap = new MiniMapPanel(mapRoot.transform);
            skills = new SkillPanel(skillRoot.transform, slot => player?.Use(slot));
            RegisterPanel(nameof(JoystickPanel), typeof(JoystickPanel), AssetMgr.UIPath + "WorldStick.prefab", main.name);
            RegisterPanel(nameof(StatusPanel), typeof(StatusPanel), AssetMgr.UIPath + "StatusPanel.prefab", main.name);
            RegisterPanel(nameof(TravelPanel), typeof(TravelPanel), AssetMgr.UIPath + "TravelButton.prefab", main.name);
        }

        void HideIrrelevant(Transform panel)
        {
            string[] hidden = { "Buttonjingcaihuodong", "Panelhuodonganniu", "Buttonshouchong", "Buttonkuanghuanqingdian", "Buttonjianglidating", "Buttonchengzhang", "Buttonchenghao", "Buttonzhuanshen", "Buttonqifu", "Buttonshabake", "Buttonyingxiongzhilu", "Buttonshenmozhiti", "Buttonweixinguanzhu", "Buttonliaotian", "Buttonsiliao", "ButtonTeamtouxiang", "Buttonyaoqingduiyuan", "Buttonzuduihaoyoutishi", "PanelRenwuBianqiangPanel", "Paneldongtaitishi", "PanelBianQiangGuide", "Panelyabiao", "Panelzudui" };
            foreach (string name in hidden)
            {
                var node = panel.Find(name);
                if (node) node.gameObject.SetActive(false);
            }
        }

        public override void OnResume()
        {
            base.OnResume();
            if (showInfo?.customData is Entry.Role role)
                level.LabelText = role.Level.ToString();
            Unbind();
            player = World.Player;
            ShowPanel(nameof(JoystickPanel));
            ShowPanel(nameof(StatusPanel));
            ShowPanel(nameof(TravelPanel));
            if (player == null) return;
            miniMap.Bind(player);
            player.StatusChanged += Refresh;
            Refresh();
        }

        void Refresh()
        {
            if(player.Equipment!=null) level.LabelText=player.Equipment.Level.ToString();
            miniMap.Refresh();
            skills.Refresh(player.Skills, player.SkillTime);
        }

        void Unbind()
        {
            if (player != null) player.StatusChanged -= Refresh;
            miniMap?.Unbind();
            player = null;
        }

        public override void OnPause()
        {
            Unbind();
            HidePanel(nameof(JoystickPanel));
            HidePanel(nameof(StatusPanel));
            HidePanel(nameof(TravelPanel));
            base.OnPause();
        }

        public override void OnDestroy()
        {
            Unbind();
            skills?.Dispose();
            base.OnDestroy();
        }
    }
}
