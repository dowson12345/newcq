using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NewCq
{
    public sealed class LoginDialog : BaseDialog
    {
        InputField host, port, zone, ticket;
        Text status;

        // Only resolve native components: the old QK wrappers can be missing.
        public override void OnInit()
        {
            base.OnInit();
            var bg = displayObject.transform.Find("DialogBg");
            host = bg.Find("IPInputCtr").GetComponent<InputField>();
            port = bg.Find("PortInputCtr").GetComponent<InputField>();
            zone = bg.Find("QZoneIDInputCtr").GetComponent<InputField>();
            ticket = bg.Find("UserPassWordInputCtr").GetComponent<InputField>();
            bg.Find("UserPassWordLabel").GetComponent<Text>().text = "票据：";
            ticket.placeholder.GetComponent<Text>().text = "请输入登录票据";
            status = bg.Find("ChooseServerDropDownCtr/ServerNameText").GetComponent<Text>();
            bg.Find("ChooseServerDropDownCtr").GetComponent<Button>().onClick.AddListener(() => {
                if (!Client.Current.busy)
                    zone.text = uint.TryParse(zone.text, out uint id) ? (id % 3 + 1).ToString() : "1";
            });
            bg.Find("EnterGameBtn").GetComponent<Button>().onClick.AddListener(Login);
            foreach (var field in new[] { "PF", "PFKey", "TID", "UserName" })
            {
                bg.Find(field + "Label").gameObject.SetActive(false);
                bg.Find(field + "InputCtr").gameObject.SetActive(false);
            }
            displayObject.transform.Find("IDDropDownCtr").gameObject.SetActive(false);
        }

        public override void OnResume()
        {
            base.OnResume();
            var lobby = Client.Current;
            host.text = lobby.host;
            port.text = lobby.port.ToString();
            zone.text = lobby.server.ToString();
            ticket.text = lobby.offline ? "preview" : "";
            lobby.Bind(message => status.text = message.Length > 0 ? message :
                (lobby.offline ? "离线预览" : "切换区服"));
            lobby.Message("");
        }

        void Login()
        {
            var lobby = Client.Current;
            if (lobby.busy) return;
            if (!uint.TryParse(zone.text, out uint id) || id == 0)
            {
                lobby.Message("区号无效");
                return;
            }
            if (!ushort.TryParse(port.text, out ushort number) || number == 0)
            {
                lobby.Message("端口无效");
                return;
            }
            lobby.server = id;
            lobby.port = number;
            lobby.host = host.text.Trim();
            if (!lobby.host.Contains("://")) lobby.host = "ws://" + lobby.host;
            var value = ticket.text.Trim();
            ticket.text = "";
            lobby.SignIn(value);
        }
    }

    public sealed class HeroDialog : BaseDialog
    {
        Transform bottom, editor;
        TMP_InputField nickname;
        TMP_Text status;
        Toggle male, female;
        readonly string[] jobs = { "zhan", "fa", "dao" };
        readonly string[] titles = { "未知", "战士", "法师", "道士" };
        uint job = 1;
        int first;
        RectTransform stage;
        readonly Image[] portraits = new Image[2];
        readonly float[] selectedAt = new float[2];
        Coroutine animation;

        void ShowPortrait(int slot, uint profession, uint sex, bool selected)
        {
            var image = portraits[slot];
            image.enabled = false;
            if (profession < 1 || profession > 3) profession = 1;
            string path = AssetMgr.UIPath + $"Hero{profession}{(sex == 2 ? 2 : 1)}.png";
            try { image.sprite = AssetMgr.Instance.LoadShared<Sprite>(path); }
            catch (System.InvalidOperationException error)
            {
                Debug.LogWarning(error.Message);
                return;
            }
            if (!image.sprite || !image.sprite.texture)
            {
                Debug.LogWarning("Invalid hero portrait: " + path);
                return;
            }
            image.enabled = true;
            image.color = selected ? Color.white : new Color(.68f, .68f, .72f);
            selectedAt[slot] = selected ? Time.unscaledTime : -1f;
        }

        System.Collections.IEnumerator Animate()
        {
            while (true)
            {
                var bounds = ((RectTransform)stage.parent).rect;
                float fit = Mathf.Min(bounds.width / stage.rect.width, bounds.height / stage.rect.height);
                if (fit > 0) stage.localScale = new Vector3(fit, fit, 1);
                float now = Time.unscaledTime;
                for (int i = 0; i < portraits.Length; ++i)
                {
                    if (!portraits[i].enabled) continue;
                    float breath = Mathf.Sin(now * 2.1f + i * 2f);
                    float pulse = Mathf.Sin(Mathf.Clamp01((now - selectedAt[i]) / .36f) * Mathf.PI);
                    float scale = selectedAt[i] < 0 ? .93f : 1f + pulse * .045f;
                    portraits[i].rectTransform.localScale = new Vector3(scale, scale + breath * .009f, 1);
                }
                yield return null;
            }
        }

        public override void OnPause()
        {
            if (animation != null) container.StopCoroutine(animation);
            animation = null;
            base.OnPause();
        }

        public override void OnInit()
        {
            base.OnInit();
            var panel = displayObject.transform.Find("Paneldenglujiemian");
            stage = (RectTransform)panel;
            bottom = panel.Find("Panelxia");
            editor = panel.Find("Panelyou/Imageyoudi");
            panel.Find("Panelyaoqingmao").gameObject.SetActive(false);
            status = panel.Find("Imagedi/Textqufu").GetComponent<TMP_Text>();
            bottom.Find("Buttonhuifurenwu").gameObject.SetActive(false);
            bottom.Find("Buttonshanchurenwu ").gameObject.SetActive(false);
            bottom.Find("Buttonfanhui").GetComponent<Button>().onClick.AddListener(() => {
                var lobby = Client.Current;
                if (lobby.busy) return;
                if (lobby.creating && lobby.roles.Count > 0) lobby.Select(lobby.selected);
                else lobby.Reset();
            });
            bottom.Find("Buttonchuangjianrenwu").GetComponent<Button>().onClick.AddListener(() => {
                if (!Client.Current.busy) Client.Current.Create();
            });
            bottom.Find("Buttonjinruyouxi").GetComponent<Button>().onClick.AddListener(() => Client.Current.Play());
            for (int i = 0; i < 2; ++i)
            {
                int slot = i;
                // The prefab's ModelImage has its own Animator. Never reuse its animated properties.
                bottom.Find($"PlayerItemPanel{i+1}/ModelImage").gameObject.SetActive(false);
                var portrait = new GameObject($"HeroPortrait{i+1}", typeof(RectTransform));
                portrait.layer = stage.gameObject.layer;
                var image = portraits[i] = portrait.AddComponent<Image>();
                image.enabled = false;
                image.preserveAspect = true;
                var rect = image.rectTransform;
                rect.SetParent(stage, false);
                rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
                rect.pivot = new Vector2(.5f, 0);
                rect.sizeDelta = new Vector2(282, 360);
                rect.anchoredPosition = new Vector2(i == 0 ? -180 : 180, -106);
                image.raycastTarget = true;
                var click = image.gameObject.AddComponent<Button>();
                click.transition = Selectable.Transition.None;
                click.onClick.AddListener(() => Pick(first + slot));
                bottom.Find($"PlayerItemPanel{i+1}/Buttonxuanze").GetComponent<Button>()
                    .onClick.AddListener(() => Pick(first + slot));
            }
            AddPager();
            male = editor.Find("xingbieGroup/btnxingbienan").GetComponent<Toggle>();
            female = editor.Find("xingbieGroup/btnxingbienv").GetComponent<Toggle>();
            for (int i = 0; i < jobs.Length; ++i)
            {
                uint id = (uint)i + 1;
                editor.Find("ZhiyeGroup/btnzhiye" + jobs[i]).GetComponent<Button>().onClick.AddListener(() => ChooseJob(id));
            }
            female.onValueChanged.AddListener(_ => { if (Client.Current.creating) Preview(); });
            nickname = editor.Find("InputFieldRoleName").GetComponent<TMP_InputField>();
            nickname.transform.Find("Buttonshaizi").GetComponent<Button>().onClick.AddListener(() =>
                nickname.text = "龙吟" + Random.Range(1000, 10000));
            editor.Find("Buttontijiao").GetComponent<Button>().onClick.AddListener(() =>
                Client.Current.Submit(nickname.text.Trim(), job, female.isOn ? 2u : 1u));
        }

        void Pick(int index)
        {
            var lobby = Client.Current;
            if (lobby.busy || lobby.creating || index < 0 || index >= lobby.roles.Count) return;
            lobby.selected = index;
            lobby.Message("");
            RefreshSlots();
        }

        Text pages;
        void AddPager()
        {
            pages = new GameObject("Pages", typeof(RectTransform)).AddComponent<Text>();
            pages.transform.SetParent(bottom, false);
            pages.rectTransform.anchoredPosition = new Vector2(-7, -48);
            pages.rectTransform.sizeDelta = new Vector2(90, 40);
            pages.font = AssetMgr.Instance.LoadShared<Font>(AssetMgr.UIPath + "Han.ttf");
            pages.fontSize = 20;
            pages.alignment = TextAnchor.MiddleCenter;
            pages.color = new Color(1f, .84f, .54f);
            foreach (int direction in new[] { -1, 1 })
            {
                var arrow = new GameObject("PageArrow", typeof(RectTransform)).AddComponent<Text>();
                arrow.font = pages.font;
                arrow.alignment = pages.alignment;
                arrow.color = pages.color;
                arrow.transform.SetParent(pages.transform, false);
                arrow.rectTransform.anchoredPosition = new Vector2(76 * direction, 0);
                arrow.rectTransform.sizeDelta = new Vector2(56, 44);
                arrow.text = direction < 0 ? "<" : ">";
                arrow.fontSize = 28;
                var button = arrow.gameObject.AddComponent<Button>();
                button.targetGraphic = arrow;
                button.onClick.AddListener(() => {
                    int count = (Client.Current.roles.Count + 1) / 2;
                    if (count > 1) Pick(2 * ((first / 2 + direction + count) % count));
                });
            }
        }

        void Preview() => ShowPortrait(0, job, female.isOn ? 2u : 1u, true);

        void ChooseJob(uint id)
        {
            job = id;
            Preview();
            for (int i = 0; i < jobs.Length; ++i)
                editor.Find($"ZhiyeGroup/btnzhiye{jobs[i]}/Checkmark{jobs[i]}").gameObject.SetActive(i+1 == job);
        }

        public override void OnResume()
        {
            base.OnResume();
            var lobby = Client.Current;
            lobby.Bind(message => status.text = message.Length > 0 ? message : (lobby.offline ? "单机模式" : $"第{lobby.server}区"));
            lobby.Message("");
            status.rectTransform.sizeDelta = new Vector2(560, 32);
            status.alignment = TextAlignmentOptions.Center;
            ((RectTransform)bottom.Find("Buttonchuangjianrenwu")).anchoredPosition =
                new Vector2(lobby.offline ? -7 : -80, 0);
            ((RectTransform)bottom.Find("Buttonfanhui")).anchoredPosition =
                new Vector2(lobby.creating ? -7 : 66, 0);
            editor.parent.gameObject.SetActive(lobby.creating);
            bottom.Find("Buttonfanhui").gameObject.SetActive(!lobby.offline || (lobby.creating && lobby.roles.Count>0));
            bottom.Find("Buttonjinruyouxi").gameObject.SetActive(!lobby.creating);
            bottom.Find("Buttonchuangjianrenwu").gameObject.SetActive(!lobby.creating);
            if (lobby.creating)
            {
                nickname.text = "";
                male.isOn = true;
                female.isOn = false;
                ChooseJob(1);
            }
            RefreshSlots();
            if (animation != null) container.StopCoroutine(animation);
            animation = container.StartCoroutine(Animate());
        }

        void RefreshSlots()
        {
            var lobby = Client.Current;
            first = lobby.selected / 2 * 2;
            pages.gameObject.SetActive(!lobby.creating && lobby.roles.Count > 2);
            pages.text = $"{first / 2 + 1} / {(lobby.roles.Count + 1) / 2}";
            for (int i = 0; i < 2; ++i)
            {
                var slot = bottom.Find("PlayerItemPanel" + (i+1));
                slot.gameObject.SetActive(!lobby.creating && first + i < lobby.roles.Count);
                if (!slot.gameObject.activeSelf)
                {
                    if (!lobby.creating || i != 0) portraits[i].enabled = false;
                    continue;
                }
                int index = first + i;
                var role = lobby.roles[index];
                ShowPortrait(i, role.Job, role.Sex, index == lobby.selected);
                var label = slot.Find("Textmingzi").GetComponent<TMP_Text>();
                label.richText = false;
                label.enableWordWrapping = false;
                label.overflowMode = TextOverflowModes.Ellipsis;
                label.text = role.Name;
                slot.Find("Textzhiye").GetComponent<TMP_Text>().text = titles[role.Job <= 3 ? role.Job : 0];
                slot.Find("Textdengji").GetComponent<TMP_Text>().text = "Lv." + role.Level;
                slot.Find("Buttonxuanze").GetComponent<Button>().interactable = index != lobby.selected;
            }
        }
    }
}
