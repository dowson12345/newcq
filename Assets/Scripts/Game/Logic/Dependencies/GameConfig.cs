using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameConfig
{
    public static string serverSucessCode = "1";
    public const string EffectPath = "Assets/ResourcesAB/Designer/Prefabs/Effects/Skills/";
    public static int CONST_MAP_SIZE_X = 2048;//地图大小
    public static int CONST_MAP_SIZE_Y = 2048;//地图大小
    public static int CONST_MAP_TD_SIZE_X = 128;//地图物件分割单位
    public static int CONST_MAP_TD_SIZE_Y = 128;//地图物件分割单位
    public static int CONST_MAP_CNT_X = 16;//地图块数
    public static int CONST_MAP_CNT_Y = 16;//地图块数
    public static int CONST_MAP_VIEW_D = 300;// 视角直径
    public static int SceneNodeMaxCullDistance = 160 * 160; // 场景节点剔除距离
    public static int SceneObjectPreloadSqrDistance = 200 * 200;//物件预加载距离的平方
    public static float[] LodDistance = new float[2] { 30f * 30, 50f * 50 };
    public static int[] LodAnimFrame = new int[4] { 30, 12, 8, 1 };
    public static int SkillSlotCount = 16;//技能栏数量
    public static int SkillWrapCount = 8;//合并技能数量
    public static int SkillComboCount = 5;//技能连招数量
    public static int CameraDefaultID = 1;
    // /// <summary>
    // /// 相机方位角
    // /// </summary>
    // [ID(1)]
    // public static float CameraAzimuth = 0f;
    // /// <summary>
    // /// 相机相对目标偏移
    // /// </summary>
    // [ID(2)]
    // public static Vector3 CameraLookAtOffset = new Vector3(0, 1.70f, 0);
    // /// <summary>
    // /// 相机到目标最小半径
    // /// </summary>
    // [ID(3)]
    // public static float CameraMinRadius = 2;
    // /// <summary>
    // /// 相机到目标最大半径
    // /// </summary>
    // [ID(4)]
    // public static float CameraMaxRadius = 10;
    // /// <summary>
    // /// 相机到目标半径
    // /// </summary>
    // [ID(5)]
    // public static float CameraRadius = 5;
    // /// <summary>
    // /// 相机最小极角
    // /// </summary>
    // [ID(6)]
    // public static float CameraMinPolar = 10;
    /// <summary>
    /// 相机最大极角
    /// </summary>
    [ID(7)]
    public static float CameraMaxPolar = 100;
    // /// <summary>
    // /// 相机极角
    // /// </summary>
    // [ID(8)]
    // public static float CameraPolar = 60;
    // /// <summary>
    // /// 相机角速度
    // /// </summary>
    // [ID(9)]
    // public static float CameraAngleSpeed = 1f;
    // /// <summary>
    // /// 相机缩放速度
    // /// </summary>
    // [ID(10)]
    // public static float CameraZoomSpeed = 1f;
    /// <summary>
    /// 选择目标范围
    /// </summary>
    [ID(11)]
    public static float FindEnemyDistance = 10f;
    [ID(16)]
    /// <summary>
    /// 白皮职业名称
    /// </summary>
    public static Dictionary<int, string> WhiteJobName = new Dictionary<int, string>();
    [ID(17)]
    public static Dictionary<int, string> NegroJobName = new Dictionary<int, string>();
    /// <summary>
    ///  白皮模型动作的职业
    /// </summary>
    [ID(18)]
    public static Dictionary<int, string> WhiteModelJobStr = new Dictionary<int, string>();
    /// <summary>
    ///  黑皮模型动作的职业
    /// </summary>
    [ID(19)]
    public static Dictionary<int, string> NegroModelJobStr = new Dictionary<int, string>();
    /// <summary>
    ///  模型动作的性别
    /// </summary>
    [ID(20)]
    public static Dictionary<int, string> ModelSexStr = new Dictionary<int, string>();
    /// <summary>
    ///  模型动作的武器类型
    /// </summary>
    [ID(21)]
    public static Dictionary<int, string> ModelWpWearStr = new Dictionary<int, string>();
    /// <summary>
    /// 前端技能cd+SkillCDModifier
    /// </summary>
    public const float SkillCDModifier = 0.3f;
    /// <summary>
    /// 同步移动位置的最小值
    /// </summary>
    public const float MinMoveSyncDistance = 0.08f;
    [ID(24)]
    /// <summary>
    /// 恢复角色消耗点券
    /// </summary>
    public static int RestoreRoleMoney = 0;
    [ID(26)]
    /// <summary>
    /// 货币颜色取值范围
    /// </summary>
    public static long[] MoneyColorRange;
    [ID(27)]
    /// <summary>
    /// 货币颜色值
    /// </summary>
    public static string[] MoneyColorValue;
    [ID(28)]
    /// <summary>
    /// 装备位置名称
    /// </summary>
    public static Dictionary<int, string> EquipPartName = new Dictionary<int, string>();
    [ID(29)]
    /// <summary>
    /// 属性名称
    /// </summary>
    public static Dictionary<int, string> ShuxingName = new Dictionary<int, string>();
    [ID(35)]
    /// <summary>
    /// 索敌丢失范围
    /// </summary>
    public static float EnemyLoseDistance;
    [ID(36)]
    /// <summary>
    /// 地面物品颜色
    /// </summary>
    public static string GDropItemAddColor;
    [ID(37)]
    /// <summary>
    /// 最大拾取距离
    /// </summary>
    public static float DropItemPickUpRange = 3;
    [ID(38)]
    /// <summary>
    /// Hud缩放基准距离
    /// </summary>
    public static float CameraAndHudBaseDistance = 10f;
    [ID(39)]
    /// <summary>
    /// 基础跳跃 速度
    /// </summary>
    public static float BaseJumpSpeed = 3;
    [ID(40)]
    /// <summary>
    /// 重力加速度
    /// </summary>
    public static float GameConfigGravity = -9.8f;
    [ID(41)]
    /// <summary>
    /// 下落的最大速度
    /// </summary>
    public static float GameConfigMaxVSpeed = 20;
    [ID(42)]
    /// <summary>
    /// 地面物品 拾取ui的显示距离
    /// </summary>
    public static float DropItemViewRange = 5;
    [ID(43)]
    /// <summary>
    /// 不清除当前选中，镜头偏移（屏幕像素）
    /// </summary>
    public static float NotCancelSelCameraOffset = 2;
    [ID(44)]
    /// <summary>
    /// 人物受击音效ID 按性别区分
    /// </summary>
    public static Dictionary<int, int> PlayerHitSound = new Dictionary<int, int>();
    [ID(45)]
    /// <summary>
    /// 人物死亡音效ID 按性别区分
    /// </summary> <summary>
    public static Dictionary<int, int> PlayerDieSound = new Dictionary<int, int>();
    [ID(46)]
    /// <summary>
    /// 登录背景音乐
    /// </summary>
    public static int LoginBGM = 0;
    [ID(47)]
    /// <summary>
    /// 地图加载背景音乐
    /// </summary>
    public static int MapLoadingBGM = 0;
    [ID(48)]
    /// <summary>
    /// 战斗背景音乐
    /// </summary>
    public static int[] FightBGM;
    [ID(49)]
    /// <summary>
    /// 选角、创角背景音乐
    /// </summary>
    public static int[] SelOrCreateRoleBGM;
    [ID(50)]
    /// <summary>
    /// 穿脱装备音效
    /// </summary>
    public static int EquipedChangeSound = 0;
    [ID(51)]
    /// <summary>
    /// 玩家交易等待时间
    /// </summary>
    public static int TradeWaitTime = 10;
    [ID(52)]
    /// <summary>
    /// 玩家切磋等待时间
    /// </summary>
    public static int DuelWaitTime = 10;
    [ID(53)]
    /// <summary>
    /// 玩家切磋范围边界
    /// </summary>
    public static int DuelTipDistance = 5;
    [ID(54)]
    /// <summary>
    /// 耐久颜色百分比范围
    /// </summary>
    public static int[] DurableColorRange;
    [ID(55)]
    /// <summary>
    /// 耐久颜色文本
    /// </summary>
    public static string[] DurableColorText;
    [ID(56)]
    /// <summary>
    /// NPC 称号|名字颜色
    /// </summary>
    public static string[] NPCTitleNameColor;
    /// <summary>
    /// 聊天类型颜色
    /// </summary>
    [ID(57)]
    public static Dictionary<int, string> ChatTypeColor;
    /// <summary>
    /// 聊天玩家名字颜色
    /// </summary>
    [ID(59)]
    public static Dictionary<int, string> ChatPlayerNameColor;
    /// <summary>
    /// 聊天内容颜色
    /// </summary>
    [ID(60)]
    public static Dictionary<int, string> ChatContentColor;
    /// <summary>
    /// 聊天cd
    /// </summary>
    [ID(61)]
    public static Dictionary<int, int> ChatCD;
    [ID(67)]
    /// <summary>
    /// 主界面小地图缩放比例
    /// </summary>
    public static int[] MainMiniMapScale;
    [ID(69)]
    /// <summary>
    /// NPC选中HUD偏移Y轴加值
    /// </summary>
    public static float NpcSelHudOffsetY;
    [ID(70)]
    /// <summary>
    /// 怪选中HUD偏移Y轴加值
    /// </summary>
    public static float MonsterSelHudOffsetY;
    [ID(71)]
    /// <summary>
    /// 人选中HUD偏移Y轴加值
    /// </summary>
    public static float PlayerSelHudOffsetY;

    [ID(72)]
    /// <summary>
    /// 拍卖行武器分类
    /// </summary>
    public static Dictionary<int, string> WeaponCategory = new Dictionary<int, string>();
    [ID(73)]
    /// <summary>
    /// 拍卖行防具分类
    /// </summary>
    public static Dictionary<int, string> EquipCategory = new Dictionary<int, string>();
    [ID(74)]
    /// <summary>
    /// 拍卖行首饰分类
    /// </summary>
    public static Dictionary<int, string> JewellCategory = new Dictionary<int, string>();
    [ID(75)]
    /// <summary>
    /// 拍卖行宝石分类
    /// </summary>
    public static Dictionary<int, string> GemCategory = new Dictionary<int, string>();
    [ID(76)]
    /// <summary>
    /// 拍卖行其他分类
    /// </summary>
    public static Dictionary<int, string> OtherCategory = new Dictionary<int, string>();
    [ID(77)]
    /// <summary>
    /// 商城页签
    /// </summary>
    public static string[] ShangChengTypeList;
    [ID(78)]
    /// <summary>
    /// Player 同阵营|不同阵营 名字颜色
    /// </summary>
    public static string[] PlayerNameColor;
    [ID(79)]
    /// <summary>
    /// 品质颜色
    /// </summary>
    public static string[] ItemQualityColor;
    [ID(87)]
    /// <summary>
    /// 拍卖行品质颜色
    /// </summary>
    public static string[] PaimaihangItemQualityColor;
    [ID(80)]
    /// <summary>
    /// 品质颜色
    /// </summary>
    public static float[] PlayerHitPointOffset;
    /// <summary>
    /// 游泳相机最大极角
    /// </summary>
    [ID(81)]
    public static float CameraSwimMaxPolar = 80;
    /// <summary>
    ///  冲锋停顿时间
    /// </summary>
    [ID(82)]
    public static float RushSkillHoldTime = 0.6f;
    /// <summary>
    /// 冲锋速度
    /// </summary>
    [ID(83)]
    public static float RushSkillSpeed = 500;
    [ID(84)]
    /// <summary>
    /// 骑马按钮点击CD
    /// </summary>
    public static float QimaButtonCD = 1f;
    [ID(85)]
    /// <summary>
    /// 回程按钮点击CD
    /// </summary>
    public static float BackCityButtonCD = 1f;
    [ID(86)]
    /// <summary>
    /// 休息按钮点击CD
    /// </summary>
    public static float RestButtonCD = 1f;
    [ID(88)]
    /// <summary>
    /// 宠物跟随延时
    /// </summary>
    public static float PetFollowDelay = 1f;
    [ID(89)]
    /// <summary>
    /// 相机碰撞进入速度
    /// </summary>
    public static float CamMoveInSpeed = 5.5f;
    [ID(90)]
    /// <summary>
    /// 相机碰撞弹出速度
    /// </summary>
    public static float CamMoveOutSpeed = 0.05f;
    [ID(91)]
    /// <summary>
    /// 上坡视角最大角度
    /// </summary>
    public static float MaxDragAgree = 45;
    [ID(92)]
    /// <summary>
    /// 行会名称颜色 普通成员|会长|敌方
    /// </summary>
    public static string[] GuildNameColor;
    [ID(93)]
    /// <summary>
    /// 不同武器对应平A技能ID
    /// </summary>
    public static string[] AllAttacks;
    [ID(94)]
    /// <summary>
    /// 技能按钮点击间隔
    /// </summary>
    public static float SKillBtnClickInterval = 0.5f;
    [ID(95)]
    /// <summary>
    /// 手动选不重复目标重置时间
    /// </summary>
    public static float ManualSelectActorResetTime = 1;
    [ID(96)]
    /// <summary>
    /// 怪物名字颜色 常态|敌对|友方
    /// </summary>
    public static string[] MonsterNameColor;
    [ID(97)]
    /// <summary>
    /// 死亡删除时间
    /// </summary>
    public static int DeathDeletTime;
    /// <summary>
    /// 装备类型对应位置
    /// </summary>
    [ID(98)]
    public static Dictionary<int, List<int>> EuqipType2PosDic;
    /// <summary>
    /// 新号自动战斗默认设置
    /// </summary>
    [ID(99)]
    public static int[] autoFightDefault;
    /// <summary>
    /// 表示重置设置功能的事件类型代码
    /// </summary>
    public static int ResetSetting = 92;

    /// <summary>
    /// 表示返回登录界面功能的事件类型代码 
    /// </summary>
    public static int BackToLogin = 93;

    /// <summary>
    /// 表示返回角色选择界面功能的事件类型代码
    /// </summary>
    public static int BackToSelectRole = 94;
    public const int TargetFrameLow = 30;
    public const int TargetFrameHigh = 60;

    public const int TargetResoulutionHigh = 1080;
    public const int TargetResoulutionMiddle = 720;
    public const int TargetResoulutionLow = 640;
    /// <summary>
    /// loading图
    /// </summary>
    [ID(100)]
    public static string[] LoadingImages;
    /// <summary>
    /// 网络玩家显示人数
    /// </summary>
    public static int[] NetworkPlayerNums = new int[4] { 10, 50, 100, 999 };
    /// <summary>
    /// 需要弹出传送提示的最大距离
    /// </summary>
    [ID(101)]
    public static int NeedAlertTransViewMaxDistance;
    /// <summary>
    /// 升级特效id
    /// </summary>
    public static int LevelUpEffectID = 21;
    public static int UIDefaultSound = 3179;

    [ID(102)]
    /// <summary>
    /// 小地图城市传送物品ID
    /// </summary>
    public static int TranItemID = 56;
    /// <summary>
    /// 升级音效id
    /// </summary>
    [ID(103)]
    public static int LvUpSoundID = 1130;
    /// <summary>
    /// 走路音效
    /// </summary>
    [ID(104)]
    public static int WalkSoundID = 1239;
    /// <summary>
    /// 游泳音效 
    /// </summary>
    [ID(105)]
    public static int SwimingSoundID = 1138;
    /// <summary>
    /// 成功音效
    /// </summary>
    [ID(106)]
    public static int SucessSoundID = 4043;
    /// <summary>
    /// 失败音效
    /// </summary>
    [ID(107)]
    public static int FailedSoundID = 4044;
    /// <summary>
    /// 收到新邮件/组队亲求/好友请求音效
    /// </summary>
    [ID(108)]
    public static int NoticeSoundID = 4038;
    [ID(109)]
    public static int DeleteSoundID = 4039;
    /// <summary>
    /// 接任务音效
    /// </summary>
    [ID(110)]
    public static int ReceiveTaskSoundID = 5026;
    /// <summary>
    /// 完成任务音效
    /// </summary>
    [ID(111)]
    public static int CompleteTaskSoundID = 5027;
    /// <summary>
    /// 修理装备音效
    /// </summary>
    [ID(112)]
    public static int RepairEquipSoundID = 4045;
    /// <summary>
    /// 购买东西音效
    /// </summary>
    [ID(113)]
    public static int BuyItemSoundID = 4042;
    /// <summary>
    /// 学会技能音效
    /// </summary>
    [ID(114)]
    public static int LearnSkillSoundID = 4046;
    /// <summary>
    /// 发送消息音效
    /// </summary>
    [ID(115)]
    public static int SendMsgSoundID = 4047;
    /// <summary>
    /// 暴击震屏id
    /// </summary>
    [ID(116)]
    public static int shakeID = 1;
    /// <summary>
    /// 物品品质颜色
    /// </summary>
    [ID(117)]
    public static Dictionary<int, string> ItemQualityColorDic;
    /// <summary>
    /// 是否开启任务传送
    /// </summary>
    [ID(118)]
    public static int OpenTaskTransport;
    [ID(119)]
    /// <summary>
    /// 检测更强装备种类
    /// </summary>
    public static int[] CheckBetterEquipmentParts;
    public static Dictionary<int, int> CheckBetterEquipmentPartsDic;
    [ID(120)]
    /// <summary>
    /// 淡出音乐时间
    /// </summary>
    public static int FadeOutMusicDuration = 1;
    [ID(121)]
    /// <summary>
    /// 特权分类
    /// </summary>
    public static Dictionary<int, string> TequanFenlei = new Dictionary<int, string>();
    [ID(122)]
    /// <summary>
    /// 自动保护默认百分比
    /// </summary>
    public static int[] AutoProtectDefault;
    /// <summary>
    /// 武器攻速
    /// </summary>
    [ID(123)]
    public static Dictionary<int, string> WeaponAttackSpeed = new Dictionary<int, string>();
    [ID(124)]
    /// <summary>
    /// 目标选中Hud颜色
    /// </summary>
    public static string[] ActorSelHudColor;
    [ID(125)]
    /// <summary>
    /// 血条缓动等待时间
    /// </summary>
    public static float HpTweenWaitTime = 0.5f;
    [ID(126)]
    /// <summary>
    /// 血条缓动整条时间
    /// </summary>
    public static float HpBarTweenTime = 0.5f;
    [ID(127)]
    /// <summary>
    /// 战功升级特效ID
    /// </summary>
    public static int ZhanGongUpEffectID = 0;
    [ID(128)]
    /// <summary>
    /// 战功升级音效ID
    /// </summary>
    public static int ZhanGongUpSoundID = 0;
    [ID(129)]
    /// <summary>
    /// 技能名称提示时间
    /// </summary>
    public static int SkillNameTipTime = 0;
    /// <summary>
    /// 游泳特效id
    /// </summary>
    public static int SwimmingEffectID = 28;
    [ID(130)]
    /// <summary>
    /// 决斗面板名
    /// </summary>
    public static string DuelDialogName;
    [ID(131)]
    /// <summary>
    /// 日常副本
    /// </summary>
    public static string RiChangFuBenWhite;
    [ID(132)]
    /// <summary>
    /// 日常副本
    /// </summary>
    public static string RiChangFuBenBlack;
    [ID(133)]
    /// <summary>
    /// 拾取失败重新尝试的时间间隔
    /// </summary>
    public static float BadPickRetryCD;
    /// <summary>
    /// 自动战斗范围的选项
    /// </summary>
    [ID(134)]
    public static int[] autoFightRanges;
    //装备贩卖筛选
    [ID(135)]
    public static Dictionary<int, string> EquipAutoSellFilter = new Dictionary<int, string>();
    //宝石贩卖筛选
    [ID(136)]
    public static Dictionary<int, string> GemAutoSellFilter = new Dictionary<int, string>();

    //菜单功能开启配置
    [ID(137)]
    public static Dictionary<int, string> MenuFuncOpenDic = new Dictionary<int, string>();
    //左上主界面功能开启配置
    [ID(138)]
    public static Dictionary<int, string> MainTopLeftFuncOpenDic = new Dictionary<int, string>();
    //右上角主界面功能开启配置
    [ID(139)]
    public static Dictionary<int, string> MainTopRightFuncOpenDic = new Dictionary<int, string>();
    //队友选中范围
    [ID(140)]
    public static float TeammateSelRange;

    /// <summary>
    /// 安卓默认偏移位置
    /// </summary>
    [ID(141)]
    public static Vector2 androidDefaultOffSet;
    /// <summary>
    /// ios默认偏移位置
    /// </summary>
    [ID(142)]
    public static Vector2 iosDefaultOffSet;
    /// <summary>
    /// 操作偏移位置阈值
    /// </summary>
    [ID(143)]
    public static int CaozuoPosModifyMaxValue;
    [ID(144)]
    /// <summary>
    /// 不能装备盾牌的武器类型
    /// </summary>
    public static int[] CantEquipShieldWeaponTypes;
    public static HashSet<int> CantEquipShieldWeaponTypeHash = new HashSet<int>();
    [ID(145)]
    /// <summary>
    /// 藏宝图挖宝半径
    /// </summary>
    public static int TreasureRadius = 5;
    [ID(146)]
    /// <summary>
    /// 试炼之塔1预览奖励
    /// </summary>
    public static int[] ShiLianTower1Awards;
    [ID(147)]
    /// <summary>
    /// 升级属性展示
    /// </summary>
    public static int[] LvUpShowAttr;
    [ID(148)]
    /// <summary>
    /// 强化共鸣装备位置
    /// </summary>
    public static int[] ResonanceEquipPos;
    /// <summary>
    /// 女神宝库宝箱展示
    /// </summary>
    [ID(149)]
    public static Dictionary<int, int> NvShenBaoKuDisplayDic;

    /// <summary>
    /// 主界面获得物品提示间隔
    /// </summary>
    [ID(150)]
    public static float MainGetItemTipInterval;
    /// <summary>
    /// 宝库物品加速单个时间（分钟）
    /// </summary>
    [ID(151)]
    public static int NvShenBaoKuSpeedUpTime;

    /// <summary>
    /// 抽奖券
    /// </summary>
    [ID(152)]
    public static int[] RaffleTickets;
    /// <summary>
    /// 人物对话关闭对话框
    /// </summary>
    [ID(153)]
    public static string[] TaskCloseDialogs;
    /// <summary>
    /// 新号默认关闭 自动战斗使用普攻的职业
    /// </summary>
    [ID(154)]
    public static int[] DefaultCloseAutoAttackJobs;
    [ID(155)]
    /// <summary>
    /// 受到伤害HUD血条隐藏时间
    /// </summary>
    public static float DamageHudHideTime;
    /// <summary>
    /// 进入之后开启自动战斗的地图
    /// </summary>
    [ID(156)]
    public static int[] MapIntoNeedStartAutoFight;
    [ID(157)]
    /// <summary>
    /// 技能元素简易名称
    /// </summary>
    public static Dictionary<int, string> SkillElementNameDic = new Dictionary<int, string>();
    [ID(158)]
    /// <summary>
    /// 技能元素颜色
    /// </summary>
    public static Dictionary<int, string> SkillElementColorDic = new Dictionary<int, string>();
    [ID(159)]
    /// <summary>
    /// 货币颜色
    /// </summary>
    public static Dictionary<int, string> MoneyColorDic = new Dictionary<int, string>();
    [ID(160)]
    /// <summary>
    /// 背包扩充消耗
    /// </summary>
    public static int[] BagExpandConsume;
    [ID(161)]
    /// <summary>
    /// 试炼之塔自动进入下一层倒计时
    /// </summary>
    public static int ShiLianTowerNextTime = 9;
    [ID(162)]
    /// <summary>
    /// 菜单功能开启配置
    /// </summary>
    public static Dictionary<int, string> DuanZaoFuncOpenDic = new Dictionary<int, string>();
    [ID(163)]
    /// <summary>
    /// 技能自动设置等级
    /// </summary>
    public static int SkillAutoSetLevel = 2;
    [ID(164)]
    /// <summary>
    /// 道具商城主页签
    /// </summary>
    public static string[] ShangChengMainTypeList;
    [ID(165)]
    /// <summary>
    /// 货币栏金币跳转商城
    /// </summary>
    public static int ShangChengGoldType;
    [ID(166)]
    /// <summary>
    /// 货币栏充值跳转商城
    /// </summary>
    public static int ShangChengDiamondType;
    [ID(167)]
    /// <summary>
    /// 附魔顺序
    /// </summary>
    public static int[] ListFuMoIndex;

    [ID(168)]
    /// <summary>
    /// 洗练词条颜色
    /// </summary>
    public static Dictionary<int, string> XilianColor = new Dictionary<int, string>();
    [ID(169)]
    /// <summary>
    /// 需要执行战场显示设置的地图id
    /// </summary>
    public static int[] ZhanChangViewSettingMaps;
    [ID(170)]
    /// <summary>
    /// 女神祝福满，特效id
    /// </summary>
    public static int NvShenZhufuFullEffectID;
    [ID(171)]
    /// <summary>
    /// 技能标签排序
    /// </summary>
    public static int[] SkillTagSort;
    [ID(172)]
    /// <summary>
    /// 技能标签名称
    /// </summary>
    public static string[] SkillTagNames;
    [ID(173)]
    /// <summary>
    /// 摇杆前进锁定半径
    /// </summary>
    public static float JoystickLockRadius = 0.8f;
    [ID(175)]
    /// <summary>
    /// 物品显示元素
    /// </summary>
    public static int[] ItemShowElements;
    [ID(176)]
    /// <summary>
    /// 精力上限
    /// </summary>
    public static int VigourMax;
    [ID(177)]
    /// <summary>
    /// 力量属性对应综述性变化
    /// </summary>
    public static string[] LiLiangAttrChange;
    [ID(178)]
    /// <summary>
    /// 体质属性对应综述性变化
    /// </summary>
    public static string[] TiZhiAttrChange;
    [ID(179)]
    /// <summary>
    /// 智力属性对应综述性变化
    /// </summary>
    public static string[] ZhiLiAttrChange;
    [ID(180)]
    /// <summary>
    /// 精神属性对应综述性变化
    /// </summary>
    public static string[] JingShenAttrChange;
    [ID(181)]
    /// <summary>
    /// 敏捷属性对应综述性变化
    /// </summary>
    public static string[] MinJieAttrChange;
    [ID(182)]
    /// <summary>
    /// 幸运属性对应综述性变化
    /// </summary>
    public static string[] XingYunAttrChange;
    /// <summary>
    /// 转盘大奖展示
    /// </summary>
    [ID(183)]
    public static int[] TurnTableBigAwards;
    /// <summary>
    ///  最大自动拾取范围
    /// </summary>
    [ID(184)]
    public static float AutoPickUpRange;
    [ID(185)]
    /// <summary>
    /// 日常副本跳任务ID
    /// </summary>
    public static int[] RiChangeTaskID;
    [ID(186)]
    /// <summary>
    /// HP药品ID
    /// </summary>
    public static int[] PotionHPItemID;
    [ID(187)]
    /// <summary>
    /// MP药品ID
    /// </summary>
    public static int[] PotionMPItemID;
    [ID(188)]
    /// <summary>
    /// HL药品ID
    /// </summary>
    public static int[] PotionHLItemID;
    [ID(189)]
    /// <summary>
    /// 战场Boss门点寻路范围
    /// </summary>
    public static Dictionary<int, int> ZhanChangBosssDoorRange;
    [ID(190)]
    /// <summary>
    /// 修理NPC ID
    /// </summary>
    public static Dictionary<int, int> RepairNpcID;
    [ID(191)]
    /// <summary>
    /// 修理传送ID
    /// </summary>
    public static Dictionary<int, int> RepairTransID;
    [ID(192)]
    /// <summary>
    /// 公众号
    /// </summary>
    public static string OfficialAccount;
    [ID(193)]
    /// <summary>
    /// 战场关闭的功能ID
    /// </summary>
    public static int[] ZhanChangCloseFunc;
    [ID(194)]
    /// <summary>
    /// 战场说明
    /// </summary>
    public static int[] ZhanChangShuoMingIDs;
    [ID(195)]
    /// <summary>
    /// 竞技场段位
    /// </summary>
    public static string[] ArenaGradeName;
    [ID(196)]
    /// <summary>
    /// 需要检测显示安全区的地图
    /// </summary>
    public static int[] safeAreaCheckMaps;
    [ID(197)]
    /// <summary>
    /// 世界Boss奖励胜利背景下标
    /// </summary>
    public static int[] WorldBossAwradsBg1;
    [ID(198)]
    /// <summary>
    /// 世界Boss奖励失败背景下标
    /// </summary>
    public static int[] WorldBossAwradsBg2;
    [ID(199)]
    /// <summary>
    /// 商城声望动态类型
    /// </summary>
    public static int ShangchengShengWang;
    [ID(200)]
    /// <summary>
    /// 收藏列表
    /// </summary>
    public static int[] ShouCangList;
    [ID(202)]
    /// <summary>
    /// 饰品穿戴位置
    /// </summary>
    public static int[] OrnamentsEquipPart;
    [ID(203)]
    /// <summary>
    /// 砸金蛋轮次名称
    /// </summary>
    public static string[] ZaJinDanLunCiName;
    [ID(204)]
    /// <summary>
    /// 双旦雪人广场制作材料NPC
    /// </summary>
    public static int[] ShuangDanXueRenTaskNpc;
    [ID(205)]
    /// <summary>
    /// 双旦雪人广场堆雪人白人NPC
    /// </summary>
    public static int[] ShuangDanXueRenWhiteNpc;
    [ID(206)]
    /// <summary>
    /// 双旦雪人广场堆雪人黑人NPC
    /// </summary>
    public static int[] ShuangDanXueRenBlackNpc;
    [ID(207)]
    /// <summary>
    /// 双旦雪人广场堆雪人地图传送点ID
    /// </summary>
    public static int[] ShuangDanXueRenMapTransID;
    [ID(209)]
    /// <summary>
    /// 竞技场入口Npc
    /// </summary>
    public static int[] ArenaNpcs;
    [ID(210)]
    /// <summary>
    /// 商城竞技动态类型
    /// </summary>
    public static int ShangchengjingJi;

    [ID(211)]
    //新春集字活动任务NPC传送点白人/黑人
    public static int[] JiZiTaskNpcTransID;
    [ID(212)]
    //新春红包活动任务NPC传送点白人/黑人
    public static int[] HongBaoTaskNpcTransID;
    [ID(213)]
    /// <summary>
    /// 新春概率扭蛋ids
    /// </summary>
    public static int[] NiuDanBoxGaiLvIds;
    [ID(214)]
    /// <summary>
    /// 订立誓约和开启庆典白人/黑人Npc id
    /// </summary>
    public static int[] StartShiYueNpcs;
    [ID(215)]
    /// <summary>
    /// 开启誓约等级
    /// </summary>
    public static int OpenShiYueLevel;
    [ID(217)]
    /// <summary>
    /// 阵营名称
    /// </summary>
    public static Dictionary<int, string> ZhenYingNames = new Dictionary<int, string>();
    /// <summary>
    /// 转盘提示
    /// </summary>
    [ID(218)]
    public static Dictionary<int, string> ZhuanPanTipsDic = new Dictionary<int, string>();
    /// <summary>
    /// 日常奖励提示标题
    /// </summary>
    [ID(219)]
    public static Dictionary<int, string> RiChangTipsTitleDic = new Dictionary<int, string>();
    /// <summary>
    /// 6个基础属性
    /// </summary>
    [ID(220)]
    public static Dictionary<int, string> ShipinZhanshiSX = new Dictionary<int, string>();
    [ID(221)]
    /// <summary>
    /// 誓约戒指ID
    /// </summary>
    public static int[] ShiYueTaskNpcID;
    [ID(222)]
    /// <summary>
    /// 组队试炼限制等级
    /// </summary>
    public static int TeamShiLianLimitLv;
    [ID(223)]
    /// <summary>
    /// 组队试炼NPC
    /// </summary>
    public static int[] TeamShiLianNpcID;
    [ID(224)]
    /// <summary>
    /// 阵营短名
    /// </summary>
    public static string[] ZhenYingShortNames;
    /// <summary>
    /// 主界面底部聊天框宽度
    /// </summary>
    [ID(300)]
    public static int[] BottomChatContentWidth;
}
