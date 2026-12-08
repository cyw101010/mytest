using System.Collections.Generic;
public class AOTGenericReferences : UnityEngine.MonoBehaviour
{

	// {{ AOT assemblies
	public static readonly IReadOnlyList<string> PatchedAOTAssemblyList = new List<string>
	{
		"DOTween.dll",
		"DragonPlus.Core.dll",
		"DragonPlus.Network.dll",
		"DragonPlus.ResourceManager.dll",
		"DragonPlus.Save.dll",
		"Google.Protobuf.dll",
		"Newtonsoft.Json.dll",
		"StompyRobot.SRF.dll",
		"System.Core.dll",
		"System.dll",
		"UnityEngine.CoreModule.dll",
		"game.EventBus.dll",
		"mscorlib.dll",
	};
	// }}

	// {{ constraint implement type
	// }} 

	// {{ AOT generic types
	// DG.Tweening.Core.DOGetter<UnityEngine.Vector2>
	// DG.Tweening.Core.DOGetter<float>
	// DG.Tweening.Core.DOGetter<int>
	// DG.Tweening.Core.DOSetter<UnityEngine.Vector2>
	// DG.Tweening.Core.DOSetter<float>
	// DG.Tweening.Core.DOSetter<int>
	// DragonPlus.Asset.ResourceLoader.<>c__DisplayClass13_0<object>
	// DragonPlus.Core.EventBus.IEventHandler<object>
	// DragonPlus.Core.EventBus.Listener<object>
	// DragonPlus.Core.SDK<object>
	// DragonPlus.Core.SDKRef<object>
	// DragonPlus.Core.Singleton<object>
	// DragonPlus.Save.StorageDictionary<int,byte>
	// DragonPlus.Save.StorageDictionary<int,int>
	// DragonPlus.Save.StorageDictionary<int,object>
	// DragonPlus.Save.StorageDictionary<object,byte>
	// DragonPlus.Save.StorageDictionary<object,int>
	// DragonPlus.Save.StorageDictionary<object,object>
	// DragonPlus.Save.StorageDictionary<object,uint>
	// DragonPlus.Save.StorageList<int>
	// DragonPlus.Save.StorageList<object>
	// Google.Protobuf.Collections.MapField.<>c<object,object>
	// Google.Protobuf.Collections.MapField.<>c<object,uint>
	// Google.Protobuf.Collections.MapField.<>c__DisplayClass7_0<object,object>
	// Google.Protobuf.Collections.MapField.<>c__DisplayClass7_0<object,uint>
	// Google.Protobuf.Collections.MapField.Codec.MessageAdapter<object,object>
	// Google.Protobuf.Collections.MapField.Codec.MessageAdapter<object,uint>
	// Google.Protobuf.Collections.MapField.Codec<object,object>
	// Google.Protobuf.Collections.MapField.Codec<object,uint>
	// Google.Protobuf.Collections.MapField.DictionaryEnumerator<object,object>
	// Google.Protobuf.Collections.MapField.DictionaryEnumerator<object,uint>
	// Google.Protobuf.Collections.MapField.MapView<object,object,object>
	// Google.Protobuf.Collections.MapField.MapView<object,uint,object>
	// Google.Protobuf.Collections.MapField.MapView<object,uint,uint>
	// Google.Protobuf.Collections.MapField<object,object>
	// Google.Protobuf.Collections.MapField<object,uint>
	// Google.Protobuf.Collections.RepeatedField.<GetEnumerator>d__22<int>
	// Google.Protobuf.Collections.RepeatedField.<GetEnumerator>d__22<object>
	// Google.Protobuf.Collections.RepeatedField.<GetEnumerator>d__22<ulong>
	// Google.Protobuf.Collections.RepeatedField<int>
	// Google.Protobuf.Collections.RepeatedField<object>
	// Google.Protobuf.Collections.RepeatedField<ulong>
	// Google.Protobuf.FieldCodec.<>c<int>
	// Google.Protobuf.FieldCodec.<>c<object>
	// Google.Protobuf.FieldCodec.<>c<uint>
	// Google.Protobuf.FieldCodec.<>c<ulong>
	// Google.Protobuf.FieldCodec.<>c__DisplayClass38_0<int>
	// Google.Protobuf.FieldCodec.<>c__DisplayClass38_0<object>
	// Google.Protobuf.FieldCodec.<>c__DisplayClass38_0<uint>
	// Google.Protobuf.FieldCodec.<>c__DisplayClass38_0<ulong>
	// Google.Protobuf.FieldCodec.<>c__DisplayClass39_0<int>
	// Google.Protobuf.FieldCodec.<>c__DisplayClass39_0<object>
	// Google.Protobuf.FieldCodec.<>c__DisplayClass39_0<uint>
	// Google.Protobuf.FieldCodec.<>c__DisplayClass39_0<ulong>
	// Google.Protobuf.FieldCodec.InputMerger<int>
	// Google.Protobuf.FieldCodec.InputMerger<object>
	// Google.Protobuf.FieldCodec.InputMerger<uint>
	// Google.Protobuf.FieldCodec.InputMerger<ulong>
	// Google.Protobuf.FieldCodec.ValuesMerger<int>
	// Google.Protobuf.FieldCodec.ValuesMerger<object>
	// Google.Protobuf.FieldCodec.ValuesMerger<uint>
	// Google.Protobuf.FieldCodec.ValuesMerger<ulong>
	// Google.Protobuf.FieldCodec<int>
	// Google.Protobuf.FieldCodec<object>
	// Google.Protobuf.FieldCodec<uint>
	// Google.Protobuf.FieldCodec<ulong>
	// Google.Protobuf.IDeepCloneable<int>
	// Google.Protobuf.IDeepCloneable<object>
	// Google.Protobuf.IDeepCloneable<uint>
	// Google.Protobuf.IDeepCloneable<ulong>
	// SRF.Components.SRAutoSingleton<object>
	// SRF.SRList.<GetEnumerator>d__15<object>
	// SRF.SRList<object>
	// System.Action<DragonPlus.Localization.EventLanguageChange>
	// System.Action<EventGuideContinueStart>
	// System.Action<EventGuideFinishFinalStep>
	// System.Action<EventGuideMaskBGClick>
	// System.Action<EventGuideMaskClick>
	// System.Action<Framework.Activity.EventActivityAPIFinish>
	// System.Action<Framework.Activity.EventActivityRemove>
	// System.Action<Framework.Activity.EventActivityResChanged>
	// System.Action<Framework.Activity.EventActivityUpdate>
	// System.Action<Framework.Config.EventABTestAPIFinish>
	// System.Action<Framework.EventUserPropertyChanged>
	// System.Action<Framework.Game.EventAddLive>
	// System.Action<Framework.Game.EventBuyCardSpectacularSucc>
	// System.Action<Framework.Game.EventBuyCatFishingSucc>
	// System.Action<Framework.Game.EventCardSpectacularClaimRewardFinish>
	// System.Action<Framework.Game.EventCloseCardCollectBtn>
	// System.Action<Framework.Game.EventDebugShowRobotID>
	// System.Action<Framework.Game.EventEditTeamDetailSucc>
	// System.Action<Framework.Game.EventFreshManTeamTabRedPoint>
	// System.Action<Framework.Game.EventGMSettingsUpdate>
	// System.Action<Framework.Game.EventGetCard>
	// System.Action<Framework.Game.EventGetRecommendTeamList>
	// System.Action<Framework.Game.EventGetSearchTeamList>
	// System.Action<Framework.Game.EventGetTeamChatList>
	// System.Action<Framework.Game.EventGetTeamTreasureActivityInfoSucc>
	// System.Action<Framework.Game.EventGetTeamTreasureGetFinishReward>
	// System.Action<Framework.Game.EventGetTeamTreasureGetIndexReward>
	// System.Action<Framework.Game.EventGreateTeamSucc>
	// System.Action<Framework.Game.EventInitDebugUI>
	// System.Action<Framework.Game.EventJionTeamSucc>
	// System.Action<Framework.Game.EventKickMember>
	// System.Action<Framework.Game.EventLeaveTeam>
	// System.Action<Framework.Game.EventLivesGroupIteDisappear>
	// System.Action<Framework.Game.EventOnClickGreate>
	// System.Action<Framework.Game.EventOnClickSelectBadge>
	// System.Action<Framework.Game.EventOpenCardCollectBtn>
	// System.Action<Framework.Game.EventPassiveKickedTeam>
	// System.Action<Framework.Game.EventRefreshAskHelpButton>
	// System.Action<Framework.Game.EventRefreshBuyRemoveAds>
	// System.Action<Framework.Game.EventRefreshCardRedDot>
	// System.Action<Framework.Game.EventRefreshCardScore>
	// System.Action<Framework.Game.EventRefreshCardShop>
	// System.Action<Framework.Game.EventRefreshHelpOtherItem>
	// System.Action<Framework.Game.EventRefreshHomeResidentButton>
	// System.Action<Framework.Game.EventRefreshShopRvCoinItem>
	// System.Action<Framework.Game.EventRefreshTeamGiftItem>
	// System.Action<Framework.Game.EventRvDailyRewardSucc>
	// System.Action<Framework.Game.EventSetTeamUIState>
	// System.Action<Framework.Game.EventStateOverturnFinish>
	// System.Action<Framework.Game.EventSuperWinStreakUpdateBoxView>
	// System.Action<Framework.Game.EventSweetCandyBuySucc>
	// System.Action<Framework.Game.EventSweetCandyTipsCancel>
	// System.Action<Framework.Game.EventTeamGiftOfferBuySucc>
	// System.Action<Framework.Game.EventTreasurePeakActorDie>
	// System.Action<Framework.Game.EventTreasurePeakActorMoveEnd>
	// System.Action<Framework.Game.EventTreasurePeakLose>
	// System.Action<Framework.Game.EventTreasurePeakUpDateBoxState>
	// System.Action<Framework.Game.EventTreasurePeakVideoFullChanceCount>
	// System.Action<Framework.Game.EventUseLive>
	// System.Action<Framework.Game.EventVideoSpinStateRewardingBegin>
	// System.Action<Framework.Game.EventVideoSpinStateRewardingEnd>
	// System.Action<Framework.Game.EventVideoSpinToReward>
	// System.Action<Framework.Game.EventWeeklyChallengeBarReawrdShow>
	// System.Action<Framework.Game.EventWeeklyChallengeBuffChanged>
	// System.Action<Framework.Game.EventWeeklyChallengeFirstHelperClose>
	// System.Action<Framework.Game.EventWeeklyChallengeNextWeek>
	// System.Action<Framework.Game.RewardData>
	// System.Action<Framework.Main.EventOnApplicationFocus>
	// System.Action<Framework.Main.EventOnApplicationPause>
	// System.Action<Framework.Main.EventOnApplicationQuit>
	// System.Action<Framework.UI.EVENT_UI_CLOSE>
	// System.Action<Framework.UI.EVENT_UI_CLOSE_ALL_POPUP>
	// System.Action<Framework.UI.EVENT_UI_CLOSE_ALL_VIEW>
	// System.Action<Framework.UI.EventUIPopupClose>
	// System.Action<Framework.UI.EventUIPopupShow>
	// System.Action<Framework.UserGroup.EventUserGroupInfoUpdated>
	// System.Action<Framework.Utils.EventOnBackgroundMusicRestart>
	// System.Action<Framework.Utils.EventSettingsChange>
	// System.Action<Framework.Utils.EventStorageReload>
	// System.Action<Main.Events.EditorEventOpenMatchRotationEditor>
	// System.Action<Main.Events.EventBuyBoostItemGot>
	// System.Action<Main.Events.EventFinishCurrHomeTask>
	// System.Action<Main.Events.EventGameLeftTime>
	// System.Action<Main.Events.EventGameRevive>
	// System.Action<Main.Events.EventGameTimeHide>
	// System.Action<Main.Events.EventMainChangeStateEditor>
	// System.Action<Main.Events.EventMatchGameFail>
	// System.Action<Main.Events.EventMatchGameQuit>
	// System.Action<Main.Events.EventMatchGameRetry>
	// System.Action<Main.Events.EventMatchGameReviveTip>
	// System.Action<Main.Events.EventMatchGameStart>
	// System.Action<Main.Events.EventMatchGameWin>
	// System.Action<Main.Events.EventMatchWinLevelChange>
	// System.Action<MiniGame.EventMiniGameLevelFailRetryClicked>
	// System.Action<MiniGame.EventMiniGameLevelFailed>
	// System.Action<MiniGame.EventMiniGameLevelWin>
	// System.Action<MiniGame.EventMiniGameLevelWinClaimed>
	// System.Action<MiniGame.EventMiniGameSelectionClicked>
	// System.Action<MiniGame.EventMiniGameStoryFinished>
	// System.Action<MiniGame.EventMiniStoryDirectFinish>
	// System.Action<MiniGame.EventMinigameButtonReset>
	// System.Action<MiniGame.EventMinigameEnterSelections>
	// System.Action<MiniGame.EventMinigameLevelUnlock>
	// System.Action<MiniGame.EventMinigameLevelUnlockSuccess>
	// System.Action<MiniGame.EventMinigameProgressChanged>
	// System.Action<MiniGame.EventMinigameStoryStart>
	// System.Action<MiniGame.EventUIChapterClose>
	// System.Action<MiniGame.EventUIChapterOpen>
	// System.Action<Scripts.Install.EventShowSupportUI>
	// System.Action<Scripts.UI.EventOnCreateFaqAnswer>
	// System.Action<Scripts.UI.EventOnCreateFaqQuestion>
	// System.Action<Scripts.UI.EventOnRefreshBindEmailButton>
	// System.Action<Scripts.UI.EventOnRefreshInviteFriendsButton>
	// System.Action<Scripts.UI.EventOnRefreshMailButton>
	// System.Action<Scripts.UI.EventOnRefreshSupportRedPoint>
	// System.Action<Scripts.UI.EventOnScrollviewToEnd>
	// System.Action<Scripts.UI.EventRefreshResourceShow>
	// System.Action<Scripts.UI.EventReviveTipDotActive>
	// System.Action<Scripts.UI.EventUIASMRCoinBarClick>
	// System.Action<Scripts.UI.EventUIASMRCoinBarUpadte>
	// System.Action<Scripts.UI.EventUIGameWinClose>
	// System.Action<Scripts.UI.EventUILevelBtnClick>
	// System.Action<Scripts.UI.EventUILevelBtnTip>
	// System.Action<Scripts.UI.EventUILifeBarClick>
	// System.Action<Scripts.UI.EventUIMainTabClick>
	// System.Action<Scripts.UI.EventUIMoneyBarClick>
	// System.Action<Scripts.UI.EventUIMoneyBarUpdate>
	// System.Action<Scripts.UI.Events.EventCloseMiniGameMain>
	// System.Action<Scripts.UI.Events.EventGameWinVideoClick>
	// System.Action<Scripts.UI.Events.EventOnPlayerInfoChange>
	// System.Action<Scripts.UI.Events.EventOnRefreshLockTips>
	// System.Action<Scripts.UI.Events.EventOnRefreshPortraitRedPoint>
	// System.Action<Scripts.UI.Events.EventUIMiniGameBtnClick>
	// System.Action<Scripts.UI.Events.EventUIMiniGameClose>
	// System.Action<Scripts.UI.Events.EventUIPreBoostUseClose>
	// System.Action<Scripts.UI.Events.EventUIWeeklyChallengeBarProgressingFinish>
	// System.Action<Scripts.UI.Events.EventUIWeeklyChallengeProgressing>
	// System.Action<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Action<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Action<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Action<System.ValueTuple<int,int>>
	// System.Action<System.ValueTuple<int,object>>
	// System.Action<UI.Activity.BattlePass.EventBattlePassCollectReward>
	// System.Action<UI.Activity.BattlePass.EventBattlePassMoveToTargetFinish>
	// System.Action<UI.Activity.BattlePass.EventBattlePassTicketBuy>
	// System.Action<UI.Activity.BattlePass.EventBattlePassUnlockGoldenLock>
	// System.Action<UI.Activity.BattlePass.EventBattlePassUpdateBottomBoxStatus>
	// System.Action<UI.Activity.Christmas.EventChristmasCollectReward>
	// System.Action<UI.Activity.Christmas.EventChristmasMoveToTargetFinish>
	// System.Action<UI.Activity.Christmas.EventChristmasTicketBuy>
	// System.Action<UI.Activity.Christmas.EventChristmasUnlockGoldenLock>
	// System.Action<UI.Activity.Christmas.EventChristmasUpdateBottomBoxStatus>
	// System.Action<UI.Activity.NewYear.EventNewYearCollectReward>
	// System.Action<UI.Activity.NewYear.EventNewYearMoveToTargetFinish>
	// System.Action<UI.Activity.NewYear.EventNewYearTicketBuy>
	// System.Action<UI.Activity.NewYear.EventNewYearUnlockGoldenLock>
	// System.Action<UI.Activity.NewYear.EventNewYearUpdateBottomBoxStatus>
	// System.Action<UI.Activity.TrickOrTreat.EventTrickOrTreatCollectReward>
	// System.Action<UI.Activity.TrickOrTreat.EventTrickOrTreatMoveToTargetFinish>
	// System.Action<UI.Activity.TrickOrTreat.EventTrickOrTreatTicketBuy>
	// System.Action<UI.Activity.TrickOrTreat.EventTrickOrTreatUnlockGoldenLock>
	// System.Action<UI.Activity.TrickOrTreat.EventTrickOrTreatUpdateBottomBoxStatus>
	// System.Action<UnityEngine.EventSystems.RaycastResult>
	// System.Action<UnityEngine.Vector2>
	// System.Action<UnityEngine.Vector3>
	// System.Action<Yarn.ColorGroupConfig>
	// System.Action<Yarn.Event3dMapLoad>
	// System.Action<Yarn.EventAutoRainbowSwitch>
	// System.Action<Yarn.EventGameProgressValue>
	// System.Action<Yarn.EventInputLongTouchRelease>
	// System.Action<Yarn.EventMatch3DBoxPayUnlock>
	// System.Action<Yarn.EventMatch3DBoxUnlock>
	// System.Action<Yarn.EventMatch3DExtraScrewChange>
	// System.Action<Yarn.EventMatch3DGuideItemGot>
	// System.Action<Yarn.EventMatch3DUseBroom>
	// System.Action<Yarn.EventMatch3DUseElectricDrill>
	// System.Action<Yarn.EventMatch3DUseRainbow>
	// System.Action<Yarn.EventMatchItemUnlock>
	// System.Action<Yarn.EventMatchLoadLastLevel>
	// System.Action<Yarn.EventMatchLoadNextLevel>
	// System.Action<Yarn.EventShowLevelTips>
	// System.Action<Yarn.EventWeeklyChangedCollect>
	// System.Action<Yarn.EventYarnCameraChanged>
	// System.Action<Yarn.EventYarnCameraInitFinish>
	// System.Action<Yarn.EventYarnChangeToRainbow>
	// System.Action<Yarn.EventYarnLayerCollectinStart>
	// System.Action<Yarn.EventYarnLayerCollectingFinish>
	// System.Action<Yarn.EventYarnLogLayerStatus>
	// System.Action<byte,int>
	// System.Action<byte,object,int,byte>
	// System.Action<byte,object,object,int>
	// System.Action<byte,object,object>
	// System.Action<byte,object>
	// System.Action<byte>
	// System.Action<float>
	// System.Action<fsm_new.EventAsmrGroupChange>
	// System.Action<fsm_new.EventAsmrStepChange>
	// System.Action<int,byte>
	// System.Action<int,int>
	// System.Action<int,object,object>
	// System.Action<int,object>
	// System.Action<int>
	// System.Action<long>
	// System.Action<object,int>
	// System.Action<object,object>
	// System.Action<object,uint>
	// System.Action<object,ulong>
	// System.Action<object>
	// System.ArraySegment.Enumerator<ushort>
	// System.ArraySegment<ushort>
	// System.ByReference<ushort>
	// System.Collections.Generic.ArraySortHelper<Framework.Game.RewardData>
	// System.Collections.Generic.ArraySortHelper<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Collections.Generic.ArraySortHelper<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.ArraySortHelper<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Collections.Generic.ArraySortHelper<System.ValueTuple<int,int>>
	// System.Collections.Generic.ArraySortHelper<System.ValueTuple<int,object>>
	// System.Collections.Generic.ArraySortHelper<UnityEngine.EventSystems.RaycastResult>
	// System.Collections.Generic.ArraySortHelper<UnityEngine.Vector2>
	// System.Collections.Generic.ArraySortHelper<UnityEngine.Vector3>
	// System.Collections.Generic.ArraySortHelper<Yarn.ColorGroupConfig>
	// System.Collections.Generic.ArraySortHelper<byte>
	// System.Collections.Generic.ArraySortHelper<float>
	// System.Collections.Generic.ArraySortHelper<int>
	// System.Collections.Generic.ArraySortHelper<long>
	// System.Collections.Generic.ArraySortHelper<object>
	// System.Collections.Generic.Comparer<Framework.Game.RewardData>
	// System.Collections.Generic.Comparer<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Collections.Generic.Comparer<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.Comparer<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Collections.Generic.Comparer<System.ValueTuple<int,int>>
	// System.Collections.Generic.Comparer<System.ValueTuple<int,object>>
	// System.Collections.Generic.Comparer<UnityEngine.EventSystems.RaycastResult>
	// System.Collections.Generic.Comparer<UnityEngine.Vector2>
	// System.Collections.Generic.Comparer<UnityEngine.Vector3>
	// System.Collections.Generic.Comparer<Yarn.ColorGroupConfig>
	// System.Collections.Generic.Comparer<byte>
	// System.Collections.Generic.Comparer<float>
	// System.Collections.Generic.Comparer<int>
	// System.Collections.Generic.Comparer<long>
	// System.Collections.Generic.Comparer<object>
	// System.Collections.Generic.Dictionary.Enumerator<MeshEdgeUtils.Edge,int>
	// System.Collections.Generic.Dictionary.Enumerator<float,object>
	// System.Collections.Generic.Dictionary.Enumerator<int,System.ValueTuple<object,object>>
	// System.Collections.Generic.Dictionary.Enumerator<int,byte>
	// System.Collections.Generic.Dictionary.Enumerator<int,float>
	// System.Collections.Generic.Dictionary.Enumerator<int,int>
	// System.Collections.Generic.Dictionary.Enumerator<int,object>
	// System.Collections.Generic.Dictionary.Enumerator<long,object>
	// System.Collections.Generic.Dictionary.Enumerator<object,Scripts.Team.PlayerExtraData>
	// System.Collections.Generic.Dictionary.Enumerator<object,UnityEngine.Quaternion>
	// System.Collections.Generic.Dictionary.Enumerator<object,UnityEngine.Vector3>
	// System.Collections.Generic.Dictionary.Enumerator<object,byte>
	// System.Collections.Generic.Dictionary.Enumerator<object,float>
	// System.Collections.Generic.Dictionary.Enumerator<object,int>
	// System.Collections.Generic.Dictionary.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.Enumerator<object,uint>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<MeshEdgeUtils.Edge,int>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<float,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,System.ValueTuple<object,object>>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,byte>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,float>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,int>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<long,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,Scripts.Team.PlayerExtraData>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,UnityEngine.Quaternion>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,UnityEngine.Vector3>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,byte>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,float>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,int>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,uint>
	// System.Collections.Generic.Dictionary.KeyCollection<MeshEdgeUtils.Edge,int>
	// System.Collections.Generic.Dictionary.KeyCollection<float,object>
	// System.Collections.Generic.Dictionary.KeyCollection<int,System.ValueTuple<object,object>>
	// System.Collections.Generic.Dictionary.KeyCollection<int,byte>
	// System.Collections.Generic.Dictionary.KeyCollection<int,float>
	// System.Collections.Generic.Dictionary.KeyCollection<int,int>
	// System.Collections.Generic.Dictionary.KeyCollection<int,object>
	// System.Collections.Generic.Dictionary.KeyCollection<long,object>
	// System.Collections.Generic.Dictionary.KeyCollection<object,Scripts.Team.PlayerExtraData>
	// System.Collections.Generic.Dictionary.KeyCollection<object,UnityEngine.Quaternion>
	// System.Collections.Generic.Dictionary.KeyCollection<object,UnityEngine.Vector3>
	// System.Collections.Generic.Dictionary.KeyCollection<object,byte>
	// System.Collections.Generic.Dictionary.KeyCollection<object,float>
	// System.Collections.Generic.Dictionary.KeyCollection<object,int>
	// System.Collections.Generic.Dictionary.KeyCollection<object,object>
	// System.Collections.Generic.Dictionary.KeyCollection<object,uint>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<MeshEdgeUtils.Edge,int>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<float,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,System.ValueTuple<object,object>>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,byte>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,float>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,int>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<long,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,Scripts.Team.PlayerExtraData>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,UnityEngine.Quaternion>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,UnityEngine.Vector3>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,byte>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,float>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,int>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,uint>
	// System.Collections.Generic.Dictionary.ValueCollection<MeshEdgeUtils.Edge,int>
	// System.Collections.Generic.Dictionary.ValueCollection<float,object>
	// System.Collections.Generic.Dictionary.ValueCollection<int,System.ValueTuple<object,object>>
	// System.Collections.Generic.Dictionary.ValueCollection<int,byte>
	// System.Collections.Generic.Dictionary.ValueCollection<int,float>
	// System.Collections.Generic.Dictionary.ValueCollection<int,int>
	// System.Collections.Generic.Dictionary.ValueCollection<int,object>
	// System.Collections.Generic.Dictionary.ValueCollection<long,object>
	// System.Collections.Generic.Dictionary.ValueCollection<object,Scripts.Team.PlayerExtraData>
	// System.Collections.Generic.Dictionary.ValueCollection<object,UnityEngine.Quaternion>
	// System.Collections.Generic.Dictionary.ValueCollection<object,UnityEngine.Vector3>
	// System.Collections.Generic.Dictionary.ValueCollection<object,byte>
	// System.Collections.Generic.Dictionary.ValueCollection<object,float>
	// System.Collections.Generic.Dictionary.ValueCollection<object,int>
	// System.Collections.Generic.Dictionary.ValueCollection<object,object>
	// System.Collections.Generic.Dictionary.ValueCollection<object,uint>
	// System.Collections.Generic.Dictionary<MeshEdgeUtils.Edge,int>
	// System.Collections.Generic.Dictionary<float,object>
	// System.Collections.Generic.Dictionary<int,System.ValueTuple<object,object>>
	// System.Collections.Generic.Dictionary<int,byte>
	// System.Collections.Generic.Dictionary<int,float>
	// System.Collections.Generic.Dictionary<int,int>
	// System.Collections.Generic.Dictionary<int,object>
	// System.Collections.Generic.Dictionary<long,object>
	// System.Collections.Generic.Dictionary<object,Scripts.Team.PlayerExtraData>
	// System.Collections.Generic.Dictionary<object,UnityEngine.Quaternion>
	// System.Collections.Generic.Dictionary<object,UnityEngine.Vector3>
	// System.Collections.Generic.Dictionary<object,byte>
	// System.Collections.Generic.Dictionary<object,float>
	// System.Collections.Generic.Dictionary<object,int>
	// System.Collections.Generic.Dictionary<object,object>
	// System.Collections.Generic.Dictionary<object,uint>
	// System.Collections.Generic.EqualityComparer<MeshEdgeUtils.Edge>
	// System.Collections.Generic.EqualityComparer<Scripts.Team.PlayerExtraData>
	// System.Collections.Generic.EqualityComparer<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.EqualityComparer<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.EqualityComparer<System.Collections.Generic.KeyValuePair<object,uint>>
	// System.Collections.Generic.EqualityComparer<System.ValueTuple<int,object>>
	// System.Collections.Generic.EqualityComparer<System.ValueTuple<object,object>>
	// System.Collections.Generic.EqualityComparer<UnityEngine.Quaternion>
	// System.Collections.Generic.EqualityComparer<UnityEngine.Vector3>
	// System.Collections.Generic.EqualityComparer<byte>
	// System.Collections.Generic.EqualityComparer<float>
	// System.Collections.Generic.EqualityComparer<int>
	// System.Collections.Generic.EqualityComparer<long>
	// System.Collections.Generic.EqualityComparer<object>
	// System.Collections.Generic.EqualityComparer<uint>
	// System.Collections.Generic.EqualityComparer<ulong>
	// System.Collections.Generic.HashSet.Enumerator<int>
	// System.Collections.Generic.HashSet.Enumerator<object>
	// System.Collections.Generic.HashSet<int>
	// System.Collections.Generic.HashSet<object>
	// System.Collections.Generic.HashSetEqualityComparer<int>
	// System.Collections.Generic.HashSetEqualityComparer<object>
	// System.Collections.Generic.ICollection<Framework.Game.RewardData>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<MeshEdgeUtils.Edge,int>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<object,object>>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,byte>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,int>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<long,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,Scripts.Team.PlayerExtraData>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,UnityEngine.Quaternion>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector3>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,byte>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,float>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,int>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,uint>>
	// System.Collections.Generic.ICollection<System.ValueTuple<int,int>>
	// System.Collections.Generic.ICollection<System.ValueTuple<int,object>>
	// System.Collections.Generic.ICollection<UnityEngine.EventSystems.RaycastResult>
	// System.Collections.Generic.ICollection<UnityEngine.Vector2>
	// System.Collections.Generic.ICollection<UnityEngine.Vector3>
	// System.Collections.Generic.ICollection<Yarn.ColorGroupConfig>
	// System.Collections.Generic.ICollection<byte>
	// System.Collections.Generic.ICollection<float>
	// System.Collections.Generic.ICollection<int>
	// System.Collections.Generic.ICollection<long>
	// System.Collections.Generic.ICollection<object>
	// System.Collections.Generic.IComparer<Framework.Game.RewardData>
	// System.Collections.Generic.IComparer<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Collections.Generic.IComparer<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.IComparer<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Collections.Generic.IComparer<System.ValueTuple<int,int>>
	// System.Collections.Generic.IComparer<System.ValueTuple<int,object>>
	// System.Collections.Generic.IComparer<UnityEngine.EventSystems.RaycastResult>
	// System.Collections.Generic.IComparer<UnityEngine.Vector2>
	// System.Collections.Generic.IComparer<UnityEngine.Vector3>
	// System.Collections.Generic.IComparer<Yarn.ColorGroupConfig>
	// System.Collections.Generic.IComparer<byte>
	// System.Collections.Generic.IComparer<float>
	// System.Collections.Generic.IComparer<int>
	// System.Collections.Generic.IComparer<long>
	// System.Collections.Generic.IComparer<object>
	// System.Collections.Generic.IDictionary<object,object>
	// System.Collections.Generic.IEnumerable<Framework.Game.RewardData>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<MeshEdgeUtils.Edge,int>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<object,object>>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,byte>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,int>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<long,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,Scripts.Team.PlayerExtraData>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,UnityEngine.Quaternion>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector3>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,byte>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,float>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,int>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,uint>>
	// System.Collections.Generic.IEnumerable<System.ValueTuple<int,int>>
	// System.Collections.Generic.IEnumerable<System.ValueTuple<int,object>>
	// System.Collections.Generic.IEnumerable<UnityEngine.EventSystems.RaycastResult>
	// System.Collections.Generic.IEnumerable<UnityEngine.Vector2>
	// System.Collections.Generic.IEnumerable<UnityEngine.Vector3>
	// System.Collections.Generic.IEnumerable<Yarn.ColorGroupConfig>
	// System.Collections.Generic.IEnumerable<byte>
	// System.Collections.Generic.IEnumerable<float>
	// System.Collections.Generic.IEnumerable<int>
	// System.Collections.Generic.IEnumerable<long>
	// System.Collections.Generic.IEnumerable<object>
	// System.Collections.Generic.IEnumerable<uint>
	// System.Collections.Generic.IEnumerable<ulong>
	// System.Collections.Generic.IEnumerator<Framework.Game.RewardData>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<MeshEdgeUtils.Edge,int>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<object,object>>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,byte>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,int>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<long,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,Scripts.Team.PlayerExtraData>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,UnityEngine.Quaternion>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector3>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,byte>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,float>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,int>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,uint>>
	// System.Collections.Generic.IEnumerator<System.ValueTuple<int,int>>
	// System.Collections.Generic.IEnumerator<System.ValueTuple<int,object>>
	// System.Collections.Generic.IEnumerator<UnityEngine.EventSystems.RaycastResult>
	// System.Collections.Generic.IEnumerator<UnityEngine.Vector2>
	// System.Collections.Generic.IEnumerator<UnityEngine.Vector3>
	// System.Collections.Generic.IEnumerator<Yarn.ColorGroupConfig>
	// System.Collections.Generic.IEnumerator<byte>
	// System.Collections.Generic.IEnumerator<float>
	// System.Collections.Generic.IEnumerator<int>
	// System.Collections.Generic.IEnumerator<long>
	// System.Collections.Generic.IEnumerator<object>
	// System.Collections.Generic.IEnumerator<uint>
	// System.Collections.Generic.IEnumerator<ulong>
	// System.Collections.Generic.IEqualityComparer<MeshEdgeUtils.Edge>
	// System.Collections.Generic.IEqualityComparer<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.IEqualityComparer<float>
	// System.Collections.Generic.IEqualityComparer<int>
	// System.Collections.Generic.IEqualityComparer<long>
	// System.Collections.Generic.IEqualityComparer<object>
	// System.Collections.Generic.IList<Framework.Game.RewardData>
	// System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.IList<System.ValueTuple<int,int>>
	// System.Collections.Generic.IList<System.ValueTuple<int,object>>
	// System.Collections.Generic.IList<UnityEngine.EventSystems.RaycastResult>
	// System.Collections.Generic.IList<UnityEngine.Vector2>
	// System.Collections.Generic.IList<UnityEngine.Vector3>
	// System.Collections.Generic.IList<Yarn.ColorGroupConfig>
	// System.Collections.Generic.IList<byte>
	// System.Collections.Generic.IList<float>
	// System.Collections.Generic.IList<int>
	// System.Collections.Generic.IList<long>
	// System.Collections.Generic.IList<object>
	// System.Collections.Generic.IReadOnlyDictionary<int,int>
	// System.Collections.Generic.KeyValuePair<MeshEdgeUtils.Edge,int>
	// System.Collections.Generic.KeyValuePair<float,object>
	// System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.KeyValuePair<int,System.ValueTuple<object,object>>
	// System.Collections.Generic.KeyValuePair<int,byte>
	// System.Collections.Generic.KeyValuePair<int,float>
	// System.Collections.Generic.KeyValuePair<int,int>
	// System.Collections.Generic.KeyValuePair<int,object>
	// System.Collections.Generic.KeyValuePair<long,object>
	// System.Collections.Generic.KeyValuePair<object,Scripts.Team.PlayerExtraData>
	// System.Collections.Generic.KeyValuePair<object,UnityEngine.Quaternion>
	// System.Collections.Generic.KeyValuePair<object,UnityEngine.Vector3>
	// System.Collections.Generic.KeyValuePair<object,byte>
	// System.Collections.Generic.KeyValuePair<object,float>
	// System.Collections.Generic.KeyValuePair<object,int>
	// System.Collections.Generic.KeyValuePair<object,object>
	// System.Collections.Generic.KeyValuePair<object,uint>
	// System.Collections.Generic.LinkedList.Enumerator<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.LinkedList.Enumerator<System.Collections.Generic.KeyValuePair<object,uint>>
	// System.Collections.Generic.LinkedList<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.LinkedList<System.Collections.Generic.KeyValuePair<object,uint>>
	// System.Collections.Generic.LinkedListNode<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.LinkedListNode<System.Collections.Generic.KeyValuePair<object,uint>>
	// System.Collections.Generic.List.Enumerator<Framework.Game.RewardData>
	// System.Collections.Generic.List.Enumerator<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Collections.Generic.List.Enumerator<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.List.Enumerator<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Collections.Generic.List.Enumerator<System.ValueTuple<int,int>>
	// System.Collections.Generic.List.Enumerator<System.ValueTuple<int,object>>
	// System.Collections.Generic.List.Enumerator<UnityEngine.EventSystems.RaycastResult>
	// System.Collections.Generic.List.Enumerator<UnityEngine.Vector2>
	// System.Collections.Generic.List.Enumerator<UnityEngine.Vector3>
	// System.Collections.Generic.List.Enumerator<Yarn.ColorGroupConfig>
	// System.Collections.Generic.List.Enumerator<byte>
	// System.Collections.Generic.List.Enumerator<float>
	// System.Collections.Generic.List.Enumerator<int>
	// System.Collections.Generic.List.Enumerator<long>
	// System.Collections.Generic.List.Enumerator<object>
	// System.Collections.Generic.List<Framework.Game.RewardData>
	// System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Collections.Generic.List<System.ValueTuple<int,int>>
	// System.Collections.Generic.List<System.ValueTuple<int,object>>
	// System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>
	// System.Collections.Generic.List<UnityEngine.Vector2>
	// System.Collections.Generic.List<UnityEngine.Vector3>
	// System.Collections.Generic.List<Yarn.ColorGroupConfig>
	// System.Collections.Generic.List<byte>
	// System.Collections.Generic.List<float>
	// System.Collections.Generic.List<int>
	// System.Collections.Generic.List<long>
	// System.Collections.Generic.List<object>
	// System.Collections.Generic.ObjectComparer<Framework.Game.RewardData>
	// System.Collections.Generic.ObjectComparer<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Collections.Generic.ObjectComparer<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.ObjectComparer<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Collections.Generic.ObjectComparer<System.ValueTuple<int,int>>
	// System.Collections.Generic.ObjectComparer<System.ValueTuple<int,object>>
	// System.Collections.Generic.ObjectComparer<UnityEngine.EventSystems.RaycastResult>
	// System.Collections.Generic.ObjectComparer<UnityEngine.Vector2>
	// System.Collections.Generic.ObjectComparer<UnityEngine.Vector3>
	// System.Collections.Generic.ObjectComparer<Yarn.ColorGroupConfig>
	// System.Collections.Generic.ObjectComparer<byte>
	// System.Collections.Generic.ObjectComparer<float>
	// System.Collections.Generic.ObjectComparer<int>
	// System.Collections.Generic.ObjectComparer<long>
	// System.Collections.Generic.ObjectComparer<object>
	// System.Collections.Generic.ObjectEqualityComparer<MeshEdgeUtils.Edge>
	// System.Collections.Generic.ObjectEqualityComparer<Scripts.Team.PlayerExtraData>
	// System.Collections.Generic.ObjectEqualityComparer<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.ObjectEqualityComparer<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.ObjectEqualityComparer<System.Collections.Generic.KeyValuePair<object,uint>>
	// System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<int,object>>
	// System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<object,object>>
	// System.Collections.Generic.ObjectEqualityComparer<UnityEngine.Quaternion>
	// System.Collections.Generic.ObjectEqualityComparer<UnityEngine.Vector3>
	// System.Collections.Generic.ObjectEqualityComparer<byte>
	// System.Collections.Generic.ObjectEqualityComparer<float>
	// System.Collections.Generic.ObjectEqualityComparer<int>
	// System.Collections.Generic.ObjectEqualityComparer<long>
	// System.Collections.Generic.ObjectEqualityComparer<object>
	// System.Collections.Generic.ObjectEqualityComparer<uint>
	// System.Collections.Generic.ObjectEqualityComparer<ulong>
	// System.Collections.Generic.Queue.Enumerator<UnityEngine.Vector3>
	// System.Collections.Generic.Queue.Enumerator<object>
	// System.Collections.Generic.Queue<UnityEngine.Vector3>
	// System.Collections.Generic.Queue<object>
	// System.Collections.Generic.SortedDictionary.<>c__DisplayClass34_0<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.SortedDictionary.<>c__DisplayClass34_1<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.SortedDictionary.Enumerator<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.SortedDictionary.KeyCollection.<>c__DisplayClass5_0<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.SortedDictionary.KeyCollection.<>c__DisplayClass6_0<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.SortedDictionary.KeyCollection.Enumerator<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.SortedDictionary.KeyCollection<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.SortedDictionary.KeyValuePairComparer<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.SortedDictionary.ValueCollection.<>c__DisplayClass5_0<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.SortedDictionary.ValueCollection.<>c__DisplayClass6_0<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.SortedDictionary.ValueCollection.Enumerator<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.SortedDictionary.ValueCollection<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.SortedDictionary<int,System.ValueTuple<int,object>>
	// System.Collections.Generic.SortedSet.<>c__DisplayClass52_0<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.SortedSet.<>c__DisplayClass53_0<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.SortedSet.<>c__DisplayClass85_0<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.SortedSet.<Reverse>d__94<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.SortedSet.Enumerator<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.SortedSet.Node<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.SortedSet.TreeSubSet.<>c__DisplayClass9_0<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.SortedSet.TreeSubSet<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.SortedSet<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.SortedSetEqualityComparer<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.Stack.Enumerator<object>
	// System.Collections.Generic.Stack<object>
	// System.Collections.Generic.TreeSet<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.Generic.TreeWalkPredicate<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.ObjectModel.ReadOnlyCollection<Framework.Game.RewardData>
	// System.Collections.ObjectModel.ReadOnlyCollection<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Collections.ObjectModel.ReadOnlyCollection<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Collections.ObjectModel.ReadOnlyCollection<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Collections.ObjectModel.ReadOnlyCollection<System.ValueTuple<int,int>>
	// System.Collections.ObjectModel.ReadOnlyCollection<System.ValueTuple<int,object>>
	// System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.EventSystems.RaycastResult>
	// System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Vector2>
	// System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Vector3>
	// System.Collections.ObjectModel.ReadOnlyCollection<Yarn.ColorGroupConfig>
	// System.Collections.ObjectModel.ReadOnlyCollection<byte>
	// System.Collections.ObjectModel.ReadOnlyCollection<float>
	// System.Collections.ObjectModel.ReadOnlyCollection<int>
	// System.Collections.ObjectModel.ReadOnlyCollection<long>
	// System.Collections.ObjectModel.ReadOnlyCollection<object>
	// System.Comparison<Framework.Game.RewardData>
	// System.Comparison<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Comparison<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Comparison<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Comparison<System.ValueTuple<int,int>>
	// System.Comparison<System.ValueTuple<int,object>>
	// System.Comparison<UnityEngine.EventSystems.RaycastResult>
	// System.Comparison<UnityEngine.Vector2>
	// System.Comparison<UnityEngine.Vector3>
	// System.Comparison<Yarn.ColorGroupConfig>
	// System.Comparison<byte>
	// System.Comparison<float>
	// System.Comparison<int>
	// System.Comparison<long>
	// System.Comparison<object>
	// System.Func<System.Collections.Generic.KeyValuePair<float,object>,float>
	// System.Func<System.Collections.Generic.KeyValuePair<object,object>,System.Collections.DictionaryEntry>
	// System.Func<System.Collections.Generic.KeyValuePair<object,object>,byte>
	// System.Func<System.Collections.Generic.KeyValuePair<object,object>,object>
	// System.Func<System.Collections.Generic.KeyValuePair<object,uint>,System.Collections.DictionaryEntry>
	// System.Func<System.Collections.Generic.KeyValuePair<object,uint>,byte>
	// System.Func<System.Collections.Generic.KeyValuePair<object,uint>,object>
	// System.Func<System.Collections.Generic.KeyValuePair<object,uint>,uint>
	// System.Func<System.ValueTuple<int,object>,byte>
	// System.Func<System.ValueTuple<int,object>,int>
	// System.Func<byte>
	// System.Func<int,byte>
	// System.Func<int,int>
	// System.Func<object,byte>
	// System.Func<object,float>
	// System.Func<object,int>
	// System.Func<object,object>
	// System.Func<object,uint>
	// System.Func<object,ulong>
	// System.Func<object>
	// System.Func<uint,byte>
	// System.Func<uint,int>
	// System.Func<ulong,int>
	// System.Linq.Buffer<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Linq.Buffer<System.Collections.Generic.KeyValuePair<object,uint>>
	// System.Linq.Buffer<object>
	// System.Linq.Enumerable.Iterator<System.ValueTuple<int,object>>
	// System.Linq.Enumerable.Iterator<int>
	// System.Linq.Enumerable.Iterator<object>
	// System.Linq.Enumerable.WhereEnumerableIterator<int>
	// System.Linq.Enumerable.WhereEnumerableIterator<object>
	// System.Linq.Enumerable.WhereSelectArrayIterator<System.ValueTuple<int,object>,int>
	// System.Linq.Enumerable.WhereSelectArrayIterator<object,int>
	// System.Linq.Enumerable.WhereSelectArrayIterator<object,object>
	// System.Linq.Enumerable.WhereSelectEnumerableIterator<System.ValueTuple<int,object>,int>
	// System.Linq.Enumerable.WhereSelectEnumerableIterator<object,int>
	// System.Linq.Enumerable.WhereSelectEnumerableIterator<object,object>
	// System.Linq.Enumerable.WhereSelectListIterator<System.ValueTuple<int,object>,int>
	// System.Linq.Enumerable.WhereSelectListIterator<object,int>
	// System.Linq.Enumerable.WhereSelectListIterator<object,object>
	// System.Linq.EnumerableSorter<System.Collections.Generic.KeyValuePair<float,object>,float>
	// System.Linq.EnumerableSorter<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Linq.OrderedEnumerable.<GetEnumerator>d__1<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Linq.OrderedEnumerable<System.Collections.Generic.KeyValuePair<float,object>,float>
	// System.Linq.OrderedEnumerable<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Nullable<UnityEngine.Color>
	// System.Nullable<int>
	// System.Predicate<Framework.Game.RewardData>
	// System.Predicate<System.Collections.Generic.KeyValuePair<float,object>>
	// System.Predicate<System.Collections.Generic.KeyValuePair<int,System.ValueTuple<int,object>>>
	// System.Predicate<System.Collections.Generic.KeyValuePair<int,float>>
	// System.Predicate<System.ValueTuple<int,int>>
	// System.Predicate<System.ValueTuple<int,object>>
	// System.Predicate<UnityEngine.EventSystems.RaycastResult>
	// System.Predicate<UnityEngine.Vector2>
	// System.Predicate<UnityEngine.Vector3>
	// System.Predicate<Yarn.ColorGroupConfig>
	// System.Predicate<byte>
	// System.Predicate<float>
	// System.Predicate<int>
	// System.Predicate<long>
	// System.Predicate<object>
	// System.ReadOnlySpan.Enumerator<ushort>
	// System.ReadOnlySpan<ushort>
	// System.Span.Enumerator<ushort>
	// System.Span<ushort>
	// System.ValueTuple<byte,byte>
	// System.ValueTuple<float,float>
	// System.ValueTuple<int,int>
	// System.ValueTuple<int,object>
	// System.ValueTuple<object,int,object,byte,int>
	// System.ValueTuple<object,int,object>
	// System.ValueTuple<object,object>
	// UnityEngine.Events.InvokableCall<UnityEngine.Vector2>
	// UnityEngine.Events.InvokableCall<byte>
	// UnityEngine.Events.InvokableCall<float>
	// UnityEngine.Events.InvokableCall<object>
	// UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene,int>
	// UnityEngine.Events.UnityAction<UnityEngine.Vector2>
	// UnityEngine.Events.UnityAction<byte>
	// UnityEngine.Events.UnityAction<float>
	// UnityEngine.Events.UnityAction<object>
	// UnityEngine.Events.UnityEvent<UnityEngine.Vector2>
	// UnityEngine.Events.UnityEvent<byte>
	// UnityEngine.Events.UnityEvent<float>
	// UnityEngine.Events.UnityEvent<object>
	// UnityEngine.ExposedReference<object>
	// }}

	public void RefMethods()
	{
		// object DG.Tweening.TweenSettingsExtensions.OnComplete<object>(object,DG.Tweening.TweenCallback)
		// object DG.Tweening.TweenSettingsExtensions.OnStart<object>(object,DG.Tweening.TweenCallback)
		// object DG.Tweening.TweenSettingsExtensions.SetDelay<object>(object,float)
		// object DG.Tweening.TweenSettingsExtensions.SetEase<object>(object,DG.Tweening.Ease)
		// object DG.Tweening.TweenSettingsExtensions.SetLoops<object>(object,int)
		// object DG.Tweening.TweenSettingsExtensions.SetUpdate<object>(object,DG.Tweening.UpdateType)
		// System.Void DragonPlus.Asset.ResourceLoader.LoadAsync<object>(string,System.Action<object>)
		// object DragonPlus.Asset.ResourceLoader.LoadSync<object>(string)
		// System.Void DragonPlus.Asset.ResourceLoader._LoadAsync<object>(string,System.Type,System.Action<object>)
		// System.Void DragonPlus.Core.EventBus.Dispatch<object>(object)
		// DragonPlus.Core.EventBus.Listener DragonPlus.Core.EventBus.Subscribe<Scripts.Install.EventShowSupportUI>(System.Action<Scripts.Install.EventShowSupportUI>)
		// DragonPlus.Core.EventBus.Listener DragonPlus.Core.EventBus.Subscribe<object>(DragonPlus.Core.EventBus.IEventHandler<object>)
		// bool DragonPlus.Core.EventBus.Unsubscribe<Scripts.Install.EventShowSupportUI>(System.Action<Scripts.Install.EventShowSupportUI>)
		// System.Void DragonPlus.Network.INetwork.Send<object,object>(object,System.Action<object>,System.Action<DragonU3DSDK.Network.API.Protocol.ErrorCode,string,object>)
		// object DragonPlus.Save.IStorage.Get<object>()
		// System.Void Framework.Utils.EventBus.Register<DragonPlus.Localization.EventLanguageChange>(System.Action<DragonPlus.Localization.EventLanguageChange>)
		// System.Void Framework.Utils.EventBus.Register<EventGuideContinueStart>(System.Action<EventGuideContinueStart>)
		// System.Void Framework.Utils.EventBus.Register<EventGuideFinishFinalStep>(System.Action<EventGuideFinishFinalStep>)
		// System.Void Framework.Utils.EventBus.Register<EventGuideMaskBGClick>(System.Action<EventGuideMaskBGClick>)
		// System.Void Framework.Utils.EventBus.Register<EventGuideMaskClick>(System.Action<EventGuideMaskClick>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Activity.EventActivityAPIFinish>(System.Action<Framework.Activity.EventActivityAPIFinish>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Activity.EventActivityRemove>(System.Action<Framework.Activity.EventActivityRemove>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Activity.EventActivityResChanged>(System.Action<Framework.Activity.EventActivityResChanged>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Activity.EventActivityUpdate>(System.Action<Framework.Activity.EventActivityUpdate>)
		// System.Void Framework.Utils.EventBus.Register<Framework.EventUserPropertyChanged>(System.Action<Framework.EventUserPropertyChanged>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventAddLive>(System.Action<Framework.Game.EventAddLive>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventBuyCardSpectacularSucc>(System.Action<Framework.Game.EventBuyCardSpectacularSucc>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventBuyCatFishingSucc>(System.Action<Framework.Game.EventBuyCatFishingSucc>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventCardSpectacularClaimRewardFinish>(System.Action<Framework.Game.EventCardSpectacularClaimRewardFinish>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventCloseCardCollectBtn>(System.Action<Framework.Game.EventCloseCardCollectBtn>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventDebugShowRobotID>(System.Action<Framework.Game.EventDebugShowRobotID>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventEditTeamDetailSucc>(System.Action<Framework.Game.EventEditTeamDetailSucc>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventFreshManTeamTabRedPoint>(System.Action<Framework.Game.EventFreshManTeamTabRedPoint>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventGMSettingsUpdate>(System.Action<Framework.Game.EventGMSettingsUpdate>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventGetCard>(System.Action<Framework.Game.EventGetCard>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventGetRecommendTeamList>(System.Action<Framework.Game.EventGetRecommendTeamList>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventGetSearchTeamList>(System.Action<Framework.Game.EventGetSearchTeamList>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventGetTeamChatList>(System.Action<Framework.Game.EventGetTeamChatList>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventGetTeamTreasureActivityInfoSucc>(System.Action<Framework.Game.EventGetTeamTreasureActivityInfoSucc>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventGetTeamTreasureGetFinishReward>(System.Action<Framework.Game.EventGetTeamTreasureGetFinishReward>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventGetTeamTreasureGetIndexReward>(System.Action<Framework.Game.EventGetTeamTreasureGetIndexReward>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventGreateTeamSucc>(System.Action<Framework.Game.EventGreateTeamSucc>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventInitDebugUI>(System.Action<Framework.Game.EventInitDebugUI>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventJionTeamSucc>(System.Action<Framework.Game.EventJionTeamSucc>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventKickMember>(System.Action<Framework.Game.EventKickMember>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventLeaveTeam>(System.Action<Framework.Game.EventLeaveTeam>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventLivesGroupIteDisappear>(System.Action<Framework.Game.EventLivesGroupIteDisappear>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventOnClickGreate>(System.Action<Framework.Game.EventOnClickGreate>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventOnClickSelectBadge>(System.Action<Framework.Game.EventOnClickSelectBadge>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventOpenCardCollectBtn>(System.Action<Framework.Game.EventOpenCardCollectBtn>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventPassiveKickedTeam>(System.Action<Framework.Game.EventPassiveKickedTeam>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventRefreshAskHelpButton>(System.Action<Framework.Game.EventRefreshAskHelpButton>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventRefreshBuyRemoveAds>(System.Action<Framework.Game.EventRefreshBuyRemoveAds>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventRefreshCardRedDot>(System.Action<Framework.Game.EventRefreshCardRedDot>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventRefreshCardScore>(System.Action<Framework.Game.EventRefreshCardScore>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventRefreshCardShop>(System.Action<Framework.Game.EventRefreshCardShop>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventRefreshHelpOtherItem>(System.Action<Framework.Game.EventRefreshHelpOtherItem>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventRefreshHomeResidentButton>(System.Action<Framework.Game.EventRefreshHomeResidentButton>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventRefreshShopRvCoinItem>(System.Action<Framework.Game.EventRefreshShopRvCoinItem>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventRefreshTeamGiftItem>(System.Action<Framework.Game.EventRefreshTeamGiftItem>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventRvDailyRewardSucc>(System.Action<Framework.Game.EventRvDailyRewardSucc>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventSetTeamUIState>(System.Action<Framework.Game.EventSetTeamUIState>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventStateOverturnFinish>(System.Action<Framework.Game.EventStateOverturnFinish>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventSuperWinStreakUpdateBoxView>(System.Action<Framework.Game.EventSuperWinStreakUpdateBoxView>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventSweetCandyBuySucc>(System.Action<Framework.Game.EventSweetCandyBuySucc>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventSweetCandyTipsCancel>(System.Action<Framework.Game.EventSweetCandyTipsCancel>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventTeamGiftOfferBuySucc>(System.Action<Framework.Game.EventTeamGiftOfferBuySucc>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventTreasurePeakActorDie>(System.Action<Framework.Game.EventTreasurePeakActorDie>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventTreasurePeakActorMoveEnd>(System.Action<Framework.Game.EventTreasurePeakActorMoveEnd>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventTreasurePeakLose>(System.Action<Framework.Game.EventTreasurePeakLose>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventTreasurePeakUpDateBoxState>(System.Action<Framework.Game.EventTreasurePeakUpDateBoxState>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventTreasurePeakVideoFullChanceCount>(System.Action<Framework.Game.EventTreasurePeakVideoFullChanceCount>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventUseLive>(System.Action<Framework.Game.EventUseLive>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventVideoSpinStateRewardingBegin>(System.Action<Framework.Game.EventVideoSpinStateRewardingBegin>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventVideoSpinStateRewardingEnd>(System.Action<Framework.Game.EventVideoSpinStateRewardingEnd>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventVideoSpinToReward>(System.Action<Framework.Game.EventVideoSpinToReward>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventWeeklyChallengeBarReawrdShow>(System.Action<Framework.Game.EventWeeklyChallengeBarReawrdShow>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventWeeklyChallengeBuffChanged>(System.Action<Framework.Game.EventWeeklyChallengeBuffChanged>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventWeeklyChallengeFirstHelperClose>(System.Action<Framework.Game.EventWeeklyChallengeFirstHelperClose>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Game.EventWeeklyChallengeNextWeek>(System.Action<Framework.Game.EventWeeklyChallengeNextWeek>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Main.EventOnApplicationPause>(System.Action<Framework.Main.EventOnApplicationPause>)
		// System.Void Framework.Utils.EventBus.Register<Framework.UI.EVENT_UI_CLOSE>(System.Action<Framework.UI.EVENT_UI_CLOSE>)
		// System.Void Framework.Utils.EventBus.Register<Framework.UI.EVENT_UI_CLOSE_ALL_POPUP>(System.Action<Framework.UI.EVENT_UI_CLOSE_ALL_POPUP>)
		// System.Void Framework.Utils.EventBus.Register<Framework.UI.EVENT_UI_CLOSE_ALL_VIEW>(System.Action<Framework.UI.EVENT_UI_CLOSE_ALL_VIEW>)
		// System.Void Framework.Utils.EventBus.Register<Framework.UserGroup.EventUserGroupInfoUpdated>(System.Action<Framework.UserGroup.EventUserGroupInfoUpdated>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Utils.EventOnBackgroundMusicRestart>(System.Action<Framework.Utils.EventOnBackgroundMusicRestart>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Utils.EventSettingsChange>(System.Action<Framework.Utils.EventSettingsChange>)
		// System.Void Framework.Utils.EventBus.Register<Framework.Utils.EventStorageReload>(System.Action<Framework.Utils.EventStorageReload>)
		// System.Void Framework.Utils.EventBus.Register<Main.Events.EventBuyBoostItemGot>(System.Action<Main.Events.EventBuyBoostItemGot>)
		// System.Void Framework.Utils.EventBus.Register<Main.Events.EventFinishCurrHomeTask>(System.Action<Main.Events.EventFinishCurrHomeTask>)
		// System.Void Framework.Utils.EventBus.Register<Main.Events.EventGameLeftTime>(System.Action<Main.Events.EventGameLeftTime>)
		// System.Void Framework.Utils.EventBus.Register<Main.Events.EventGameRevive>(System.Action<Main.Events.EventGameRevive>)
		// System.Void Framework.Utils.EventBus.Register<Main.Events.EventGameTimeHide>(System.Action<Main.Events.EventGameTimeHide>)
		// System.Void Framework.Utils.EventBus.Register<Main.Events.EventMatchGameFail>(System.Action<Main.Events.EventMatchGameFail>)
		// System.Void Framework.Utils.EventBus.Register<Main.Events.EventMatchGameQuit>(System.Action<Main.Events.EventMatchGameQuit>)
		// System.Void Framework.Utils.EventBus.Register<Main.Events.EventMatchGameRetry>(System.Action<Main.Events.EventMatchGameRetry>)
		// System.Void Framework.Utils.EventBus.Register<Main.Events.EventMatchGameStart>(System.Action<Main.Events.EventMatchGameStart>)
		// System.Void Framework.Utils.EventBus.Register<Main.Events.EventMatchGameWin>(System.Action<Main.Events.EventMatchGameWin>)
		// System.Void Framework.Utils.EventBus.Register<Main.Events.EventMatchWinLevelChange>(System.Action<Main.Events.EventMatchWinLevelChange>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventMiniGameLevelFailRetryClicked>(System.Action<MiniGame.EventMiniGameLevelFailRetryClicked>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventMiniGameLevelWin>(System.Action<MiniGame.EventMiniGameLevelWin>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventMiniGameLevelWinClaimed>(System.Action<MiniGame.EventMiniGameLevelWinClaimed>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventMiniGameSelectionClicked>(System.Action<MiniGame.EventMiniGameSelectionClicked>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventMiniGameStoryFinished>(System.Action<MiniGame.EventMiniGameStoryFinished>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventMiniStoryDirectFinish>(System.Action<MiniGame.EventMiniStoryDirectFinish>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventMinigameButtonReset>(System.Action<MiniGame.EventMinigameButtonReset>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventMinigameEnterSelections>(System.Action<MiniGame.EventMinigameEnterSelections>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventMinigameLevelUnlock>(System.Action<MiniGame.EventMinigameLevelUnlock>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventMinigameLevelUnlockSuccess>(System.Action<MiniGame.EventMinigameLevelUnlockSuccess>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventMinigameProgressChanged>(System.Action<MiniGame.EventMinigameProgressChanged>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventMinigameStoryStart>(System.Action<MiniGame.EventMinigameStoryStart>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventUIChapterClose>(System.Action<MiniGame.EventUIChapterClose>)
		// System.Void Framework.Utils.EventBus.Register<MiniGame.EventUIChapterOpen>(System.Action<MiniGame.EventUIChapterOpen>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventOnCreateFaqAnswer>(System.Action<Scripts.UI.EventOnCreateFaqAnswer>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventOnCreateFaqQuestion>(System.Action<Scripts.UI.EventOnCreateFaqQuestion>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventOnRefreshBindEmailButton>(System.Action<Scripts.UI.EventOnRefreshBindEmailButton>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventOnRefreshInviteFriendsButton>(System.Action<Scripts.UI.EventOnRefreshInviteFriendsButton>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventOnRefreshMailButton>(System.Action<Scripts.UI.EventOnRefreshMailButton>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventOnRefreshSupportRedPoint>(System.Action<Scripts.UI.EventOnRefreshSupportRedPoint>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventOnScrollviewToEnd>(System.Action<Scripts.UI.EventOnScrollviewToEnd>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventRefreshResourceShow>(System.Action<Scripts.UI.EventRefreshResourceShow>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventReviveTipDotActive>(System.Action<Scripts.UI.EventReviveTipDotActive>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventUIASMRCoinBarClick>(System.Action<Scripts.UI.EventUIASMRCoinBarClick>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventUIASMRCoinBarUpadte>(System.Action<Scripts.UI.EventUIASMRCoinBarUpadte>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventUILevelBtnClick>(System.Action<Scripts.UI.EventUILevelBtnClick>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventUILevelBtnTip>(System.Action<Scripts.UI.EventUILevelBtnTip>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventUILifeBarClick>(System.Action<Scripts.UI.EventUILifeBarClick>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventUIMainTabClick>(System.Action<Scripts.UI.EventUIMainTabClick>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventUIMoneyBarClick>(System.Action<Scripts.UI.EventUIMoneyBarClick>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.EventUIMoneyBarUpdate>(System.Action<Scripts.UI.EventUIMoneyBarUpdate>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.Events.EventCloseMiniGameMain>(System.Action<Scripts.UI.Events.EventCloseMiniGameMain>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.Events.EventGameWinVideoClick>(System.Action<Scripts.UI.Events.EventGameWinVideoClick>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.Events.EventOnPlayerInfoChange>(System.Action<Scripts.UI.Events.EventOnPlayerInfoChange>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.Events.EventOnRefreshLockTips>(System.Action<Scripts.UI.Events.EventOnRefreshLockTips>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.Events.EventOnRefreshPortraitRedPoint>(System.Action<Scripts.UI.Events.EventOnRefreshPortraitRedPoint>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.Events.EventUIMiniGameBtnClick>(System.Action<Scripts.UI.Events.EventUIMiniGameBtnClick>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.Events.EventUIMiniGameClose>(System.Action<Scripts.UI.Events.EventUIMiniGameClose>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.Events.EventUIWeeklyChallengeBarProgressingFinish>(System.Action<Scripts.UI.Events.EventUIWeeklyChallengeBarProgressingFinish>)
		// System.Void Framework.Utils.EventBus.Register<Scripts.UI.Events.EventUIWeeklyChallengeProgressing>(System.Action<Scripts.UI.Events.EventUIWeeklyChallengeProgressing>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.BattlePass.EventBattlePassCollectReward>(System.Action<UI.Activity.BattlePass.EventBattlePassCollectReward>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.BattlePass.EventBattlePassMoveToTargetFinish>(System.Action<UI.Activity.BattlePass.EventBattlePassMoveToTargetFinish>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.BattlePass.EventBattlePassTicketBuy>(System.Action<UI.Activity.BattlePass.EventBattlePassTicketBuy>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.BattlePass.EventBattlePassUnlockGoldenLock>(System.Action<UI.Activity.BattlePass.EventBattlePassUnlockGoldenLock>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.BattlePass.EventBattlePassUpdateBottomBoxStatus>(System.Action<UI.Activity.BattlePass.EventBattlePassUpdateBottomBoxStatus>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.Christmas.EventChristmasCollectReward>(System.Action<UI.Activity.Christmas.EventChristmasCollectReward>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.Christmas.EventChristmasMoveToTargetFinish>(System.Action<UI.Activity.Christmas.EventChristmasMoveToTargetFinish>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.Christmas.EventChristmasTicketBuy>(System.Action<UI.Activity.Christmas.EventChristmasTicketBuy>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.Christmas.EventChristmasUnlockGoldenLock>(System.Action<UI.Activity.Christmas.EventChristmasUnlockGoldenLock>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.NewYear.EventNewYearCollectReward>(System.Action<UI.Activity.NewYear.EventNewYearCollectReward>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.NewYear.EventNewYearMoveToTargetFinish>(System.Action<UI.Activity.NewYear.EventNewYearMoveToTargetFinish>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.NewYear.EventNewYearTicketBuy>(System.Action<UI.Activity.NewYear.EventNewYearTicketBuy>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.NewYear.EventNewYearUnlockGoldenLock>(System.Action<UI.Activity.NewYear.EventNewYearUnlockGoldenLock>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.TrickOrTreat.EventTrickOrTreatCollectReward>(System.Action<UI.Activity.TrickOrTreat.EventTrickOrTreatCollectReward>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.TrickOrTreat.EventTrickOrTreatMoveToTargetFinish>(System.Action<UI.Activity.TrickOrTreat.EventTrickOrTreatMoveToTargetFinish>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.TrickOrTreat.EventTrickOrTreatTicketBuy>(System.Action<UI.Activity.TrickOrTreat.EventTrickOrTreatTicketBuy>)
		// System.Void Framework.Utils.EventBus.Register<UI.Activity.TrickOrTreat.EventTrickOrTreatUnlockGoldenLock>(System.Action<UI.Activity.TrickOrTreat.EventTrickOrTreatUnlockGoldenLock>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.Event3dMapLoad>(System.Action<Yarn.Event3dMapLoad>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventAutoRainbowSwitch>(System.Action<Yarn.EventAutoRainbowSwitch>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventGameProgressValue>(System.Action<Yarn.EventGameProgressValue>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventInputLongTouchRelease>(System.Action<Yarn.EventInputLongTouchRelease>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventMatch3DBoxPayUnlock>(System.Action<Yarn.EventMatch3DBoxPayUnlock>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventMatch3DBoxUnlock>(System.Action<Yarn.EventMatch3DBoxUnlock>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventMatch3DExtraScrewChange>(System.Action<Yarn.EventMatch3DExtraScrewChange>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventMatch3DGuideItemGot>(System.Action<Yarn.EventMatch3DGuideItemGot>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventMatch3DUseBroom>(System.Action<Yarn.EventMatch3DUseBroom>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventMatch3DUseElectricDrill>(System.Action<Yarn.EventMatch3DUseElectricDrill>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventMatch3DUseRainbow>(System.Action<Yarn.EventMatch3DUseRainbow>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventMatchItemUnlock>(System.Action<Yarn.EventMatchItemUnlock>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventMatchLoadLastLevel>(System.Action<Yarn.EventMatchLoadLastLevel>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventMatchLoadNextLevel>(System.Action<Yarn.EventMatchLoadNextLevel>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventShowLevelTips>(System.Action<Yarn.EventShowLevelTips>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventWeeklyChangedCollect>(System.Action<Yarn.EventWeeklyChangedCollect>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventYarnCameraChanged>(System.Action<Yarn.EventYarnCameraChanged>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventYarnCameraInitFinish>(System.Action<Yarn.EventYarnCameraInitFinish>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventYarnChangeToRainbow>(System.Action<Yarn.EventYarnChangeToRainbow>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventYarnLayerCollectinStart>(System.Action<Yarn.EventYarnLayerCollectinStart>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventYarnLayerCollectingFinish>(System.Action<Yarn.EventYarnLayerCollectingFinish>)
		// System.Void Framework.Utils.EventBus.Register<Yarn.EventYarnLogLayerStatus>(System.Action<Yarn.EventYarnLogLayerStatus>)
		// System.Void Framework.Utils.EventBus.Register<fsm_new.EventAsmrGroupChange>(System.Action<fsm_new.EventAsmrGroupChange>)
		// System.Void Framework.Utils.EventBus.Register<fsm_new.EventAsmrStepChange>(System.Action<fsm_new.EventAsmrStepChange>)
		// System.Void Framework.Utils.EventBus.Register<object>(System.Action<object>)
		// System.Void Framework.Utils.EventBus.Send<DragonPlus.Localization.EventLanguageChange>(DragonPlus.Localization.EventLanguageChange)
		// System.Void Framework.Utils.EventBus.Send<EventGuideContinueStart>(EventGuideContinueStart)
		// System.Void Framework.Utils.EventBus.Send<EventGuideFinishFinalStep>(EventGuideFinishFinalStep)
		// System.Void Framework.Utils.EventBus.Send<EventGuideMaskBGClick>(EventGuideMaskBGClick)
		// System.Void Framework.Utils.EventBus.Send<EventGuideMaskClick>(EventGuideMaskClick)
		// System.Void Framework.Utils.EventBus.Send<Framework.Activity.EventActivityAPIFinish>(Framework.Activity.EventActivityAPIFinish)
		// System.Void Framework.Utils.EventBus.Send<Framework.Activity.EventActivityRemove>(Framework.Activity.EventActivityRemove)
		// System.Void Framework.Utils.EventBus.Send<Framework.Activity.EventActivityUpdate>(Framework.Activity.EventActivityUpdate)
		// System.Void Framework.Utils.EventBus.Send<Framework.Config.EventABTestAPIFinish>(Framework.Config.EventABTestAPIFinish)
		// System.Void Framework.Utils.EventBus.Send<Framework.EventUserPropertyChanged>(Framework.EventUserPropertyChanged)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventAddLive>(Framework.Game.EventAddLive)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventBuyCardSpectacularSucc>(Framework.Game.EventBuyCardSpectacularSucc)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventBuyCatFishingSucc>(Framework.Game.EventBuyCatFishingSucc)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventCardSpectacularClaimRewardFinish>(Framework.Game.EventCardSpectacularClaimRewardFinish)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventDebugShowRobotID>(Framework.Game.EventDebugShowRobotID)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventEditTeamDetailSucc>(Framework.Game.EventEditTeamDetailSucc)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventFreshManTeamTabRedPoint>(Framework.Game.EventFreshManTeamTabRedPoint)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventGMSettingsUpdate>(Framework.Game.EventGMSettingsUpdate)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventGetCard>(Framework.Game.EventGetCard)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventGetRecommendTeamList>(Framework.Game.EventGetRecommendTeamList)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventGetSearchTeamList>(Framework.Game.EventGetSearchTeamList)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventGetTeamChatList>(Framework.Game.EventGetTeamChatList)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventGetTeamTreasureActivityInfoSucc>(Framework.Game.EventGetTeamTreasureActivityInfoSucc)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventGetTeamTreasureGetFinishReward>(Framework.Game.EventGetTeamTreasureGetFinishReward)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventGetTeamTreasureGetIndexReward>(Framework.Game.EventGetTeamTreasureGetIndexReward)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventGreateTeamSucc>(Framework.Game.EventGreateTeamSucc)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventInitDebugUI>(Framework.Game.EventInitDebugUI)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventJionTeamSucc>(Framework.Game.EventJionTeamSucc)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventKickMember>(Framework.Game.EventKickMember)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventLeaveTeam>(Framework.Game.EventLeaveTeam)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventLivesGroupIteDisappear>(Framework.Game.EventLivesGroupIteDisappear)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventOnClickGreate>(Framework.Game.EventOnClickGreate)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventOnClickSelectBadge>(Framework.Game.EventOnClickSelectBadge)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventPassiveKickedTeam>(Framework.Game.EventPassiveKickedTeam)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventRefreshAskHelpButton>(Framework.Game.EventRefreshAskHelpButton)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventRefreshBuyRemoveAds>(Framework.Game.EventRefreshBuyRemoveAds)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventRefreshCardRedDot>(Framework.Game.EventRefreshCardRedDot)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventRefreshCardScore>(Framework.Game.EventRefreshCardScore)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventRefreshCardShop>(Framework.Game.EventRefreshCardShop)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventRefreshHelpOtherItem>(Framework.Game.EventRefreshHelpOtherItem)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventRefreshHomeResidentButton>(Framework.Game.EventRefreshHomeResidentButton)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventRefreshShopRvCoinItem>(Framework.Game.EventRefreshShopRvCoinItem)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventRefreshTeamGiftItem>(Framework.Game.EventRefreshTeamGiftItem)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventRvDailyRewardSucc>(Framework.Game.EventRvDailyRewardSucc)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventSetTeamUIState>(Framework.Game.EventSetTeamUIState)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventStateOverturnFinish>(Framework.Game.EventStateOverturnFinish)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventSuperWinStreakUpdateBoxView>(Framework.Game.EventSuperWinStreakUpdateBoxView)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventSweetCandyBuySucc>(Framework.Game.EventSweetCandyBuySucc)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventSweetCandyTipsCancel>(Framework.Game.EventSweetCandyTipsCancel)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventTeamGiftOfferBuySucc>(Framework.Game.EventTeamGiftOfferBuySucc)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventTreasurePeakActorDie>(Framework.Game.EventTreasurePeakActorDie)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventTreasurePeakLose>(Framework.Game.EventTreasurePeakLose)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventTreasurePeakUpDateBoxState>(Framework.Game.EventTreasurePeakUpDateBoxState)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventTreasurePeakVideoFullChanceCount>(Framework.Game.EventTreasurePeakVideoFullChanceCount)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventUseLive>(Framework.Game.EventUseLive)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventVideoSpinStateRewardingBegin>(Framework.Game.EventVideoSpinStateRewardingBegin)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventVideoSpinStateRewardingEnd>(Framework.Game.EventVideoSpinStateRewardingEnd)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventVideoSpinToReward>(Framework.Game.EventVideoSpinToReward)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventWeeklyChallengeBarReawrdShow>(Framework.Game.EventWeeklyChallengeBarReawrdShow)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventWeeklyChallengeFirstHelperClose>(Framework.Game.EventWeeklyChallengeFirstHelperClose)
		// System.Void Framework.Utils.EventBus.Send<Framework.Game.EventWeeklyChallengeNextWeek>(Framework.Game.EventWeeklyChallengeNextWeek)
		// System.Void Framework.Utils.EventBus.Send<Framework.Main.EventOnApplicationFocus>(Framework.Main.EventOnApplicationFocus)
		// System.Void Framework.Utils.EventBus.Send<Framework.Main.EventOnApplicationPause>(Framework.Main.EventOnApplicationPause)
		// System.Void Framework.Utils.EventBus.Send<Framework.Main.EventOnApplicationQuit>(Framework.Main.EventOnApplicationQuit)
		// System.Void Framework.Utils.EventBus.Send<Framework.UI.EVENT_UI_CLOSE>(Framework.UI.EVENT_UI_CLOSE)
		// System.Void Framework.Utils.EventBus.Send<Framework.UI.EVENT_UI_CLOSE_ALL_VIEW>(Framework.UI.EVENT_UI_CLOSE_ALL_VIEW)
		// System.Void Framework.Utils.EventBus.Send<Framework.UI.EventUIPopupClose>(Framework.UI.EventUIPopupClose)
		// System.Void Framework.Utils.EventBus.Send<Framework.UI.EventUIPopupShow>(Framework.UI.EventUIPopupShow)
		// System.Void Framework.Utils.EventBus.Send<Framework.UserGroup.EventUserGroupInfoUpdated>(Framework.UserGroup.EventUserGroupInfoUpdated)
		// System.Void Framework.Utils.EventBus.Send<Framework.Utils.EventOnBackgroundMusicRestart>(Framework.Utils.EventOnBackgroundMusicRestart)
		// System.Void Framework.Utils.EventBus.Send<Framework.Utils.EventSettingsChange>(Framework.Utils.EventSettingsChange)
		// System.Void Framework.Utils.EventBus.Send<Framework.Utils.EventStorageReload>(Framework.Utils.EventStorageReload)
		// System.Void Framework.Utils.EventBus.Send<Main.Events.EditorEventOpenMatchRotationEditor>(Main.Events.EditorEventOpenMatchRotationEditor)
		// System.Void Framework.Utils.EventBus.Send<Main.Events.EventBuyBoostItemGot>(Main.Events.EventBuyBoostItemGot)
		// System.Void Framework.Utils.EventBus.Send<Main.Events.EventFinishCurrHomeTask>(Main.Events.EventFinishCurrHomeTask)
		// System.Void Framework.Utils.EventBus.Send<Main.Events.EventGameRevive>(Main.Events.EventGameRevive)
		// System.Void Framework.Utils.EventBus.Send<Main.Events.EventMainChangeStateEditor>(Main.Events.EventMainChangeStateEditor)
		// System.Void Framework.Utils.EventBus.Send<Main.Events.EventMatchGameFail>(Main.Events.EventMatchGameFail)
		// System.Void Framework.Utils.EventBus.Send<Main.Events.EventMatchGameQuit>(Main.Events.EventMatchGameQuit)
		// System.Void Framework.Utils.EventBus.Send<Main.Events.EventMatchGameRetry>(Main.Events.EventMatchGameRetry)
		// System.Void Framework.Utils.EventBus.Send<Main.Events.EventMatchGameReviveTip>(Main.Events.EventMatchGameReviveTip)
		// System.Void Framework.Utils.EventBus.Send<Main.Events.EventMatchGameStart>(Main.Events.EventMatchGameStart)
		// System.Void Framework.Utils.EventBus.Send<Main.Events.EventMatchGameWin>(Main.Events.EventMatchGameWin)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventMiniGameLevelFailRetryClicked>(MiniGame.EventMiniGameLevelFailRetryClicked)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventMiniGameLevelFailed>(MiniGame.EventMiniGameLevelFailed)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventMiniGameLevelWin>(MiniGame.EventMiniGameLevelWin)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventMiniGameLevelWinClaimed>(MiniGame.EventMiniGameLevelWinClaimed)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventMiniGameSelectionClicked>(MiniGame.EventMiniGameSelectionClicked)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventMiniGameStoryFinished>(MiniGame.EventMiniGameStoryFinished)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventMiniStoryDirectFinish>(MiniGame.EventMiniStoryDirectFinish)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventMinigameButtonReset>(MiniGame.EventMinigameButtonReset)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventMinigameEnterSelections>(MiniGame.EventMinigameEnterSelections)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventMinigameLevelUnlock>(MiniGame.EventMinigameLevelUnlock)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventMinigameLevelUnlockSuccess>(MiniGame.EventMinigameLevelUnlockSuccess)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventMinigameProgressChanged>(MiniGame.EventMinigameProgressChanged)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventMinigameStoryStart>(MiniGame.EventMinigameStoryStart)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventUIChapterClose>(MiniGame.EventUIChapterClose)
		// System.Void Framework.Utils.EventBus.Send<MiniGame.EventUIChapterOpen>(MiniGame.EventUIChapterOpen)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventOnCreateFaqAnswer>(Scripts.UI.EventOnCreateFaqAnswer)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventOnCreateFaqQuestion>(Scripts.UI.EventOnCreateFaqQuestion)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventOnRefreshBindEmailButton>(Scripts.UI.EventOnRefreshBindEmailButton)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventOnRefreshInviteFriendsButton>(Scripts.UI.EventOnRefreshInviteFriendsButton)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventOnRefreshMailButton>(Scripts.UI.EventOnRefreshMailButton)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventOnRefreshSupportRedPoint>(Scripts.UI.EventOnRefreshSupportRedPoint)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventOnScrollviewToEnd>(Scripts.UI.EventOnScrollviewToEnd)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventRefreshResourceShow>(Scripts.UI.EventRefreshResourceShow)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventReviveTipDotActive>(Scripts.UI.EventReviveTipDotActive)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventUIASMRCoinBarClick>(Scripts.UI.EventUIASMRCoinBarClick)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventUIASMRCoinBarUpadte>(Scripts.UI.EventUIASMRCoinBarUpadte)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventUIGameWinClose>(Scripts.UI.EventUIGameWinClose)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventUILevelBtnClick>(Scripts.UI.EventUILevelBtnClick)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventUILevelBtnTip>(Scripts.UI.EventUILevelBtnTip)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventUILifeBarClick>(Scripts.UI.EventUILifeBarClick)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventUIMainTabClick>(Scripts.UI.EventUIMainTabClick)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventUIMoneyBarClick>(Scripts.UI.EventUIMoneyBarClick)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.EventUIMoneyBarUpdate>(Scripts.UI.EventUIMoneyBarUpdate)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.Events.EventCloseMiniGameMain>(Scripts.UI.Events.EventCloseMiniGameMain)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.Events.EventGameWinVideoClick>(Scripts.UI.Events.EventGameWinVideoClick)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.Events.EventOnPlayerInfoChange>(Scripts.UI.Events.EventOnPlayerInfoChange)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.Events.EventOnRefreshLockTips>(Scripts.UI.Events.EventOnRefreshLockTips)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.Events.EventOnRefreshPortraitRedPoint>(Scripts.UI.Events.EventOnRefreshPortraitRedPoint)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.Events.EventUIMiniGameBtnClick>(Scripts.UI.Events.EventUIMiniGameBtnClick)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.Events.EventUIMiniGameClose>(Scripts.UI.Events.EventUIMiniGameClose)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.Events.EventUIPreBoostUseClose>(Scripts.UI.Events.EventUIPreBoostUseClose)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.Events.EventUIWeeklyChallengeBarProgressingFinish>(Scripts.UI.Events.EventUIWeeklyChallengeBarProgressingFinish)
		// System.Void Framework.Utils.EventBus.Send<Scripts.UI.Events.EventUIWeeklyChallengeProgressing>(Scripts.UI.Events.EventUIWeeklyChallengeProgressing)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.BattlePass.EventBattlePassCollectReward>(UI.Activity.BattlePass.EventBattlePassCollectReward)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.BattlePass.EventBattlePassMoveToTargetFinish>(UI.Activity.BattlePass.EventBattlePassMoveToTargetFinish)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.BattlePass.EventBattlePassTicketBuy>(UI.Activity.BattlePass.EventBattlePassTicketBuy)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.BattlePass.EventBattlePassUnlockGoldenLock>(UI.Activity.BattlePass.EventBattlePassUnlockGoldenLock)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.BattlePass.EventBattlePassUpdateBottomBoxStatus>(UI.Activity.BattlePass.EventBattlePassUpdateBottomBoxStatus)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.Christmas.EventChristmasCollectReward>(UI.Activity.Christmas.EventChristmasCollectReward)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.Christmas.EventChristmasMoveToTargetFinish>(UI.Activity.Christmas.EventChristmasMoveToTargetFinish)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.Christmas.EventChristmasTicketBuy>(UI.Activity.Christmas.EventChristmasTicketBuy)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.Christmas.EventChristmasUnlockGoldenLock>(UI.Activity.Christmas.EventChristmasUnlockGoldenLock)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.Christmas.EventChristmasUpdateBottomBoxStatus>(UI.Activity.Christmas.EventChristmasUpdateBottomBoxStatus)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.NewYear.EventNewYearCollectReward>(UI.Activity.NewYear.EventNewYearCollectReward)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.NewYear.EventNewYearMoveToTargetFinish>(UI.Activity.NewYear.EventNewYearMoveToTargetFinish)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.NewYear.EventNewYearTicketBuy>(UI.Activity.NewYear.EventNewYearTicketBuy)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.NewYear.EventNewYearUnlockGoldenLock>(UI.Activity.NewYear.EventNewYearUnlockGoldenLock)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.NewYear.EventNewYearUpdateBottomBoxStatus>(UI.Activity.NewYear.EventNewYearUpdateBottomBoxStatus)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.TrickOrTreat.EventTrickOrTreatCollectReward>(UI.Activity.TrickOrTreat.EventTrickOrTreatCollectReward)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.TrickOrTreat.EventTrickOrTreatMoveToTargetFinish>(UI.Activity.TrickOrTreat.EventTrickOrTreatMoveToTargetFinish)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.TrickOrTreat.EventTrickOrTreatTicketBuy>(UI.Activity.TrickOrTreat.EventTrickOrTreatTicketBuy)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.TrickOrTreat.EventTrickOrTreatUnlockGoldenLock>(UI.Activity.TrickOrTreat.EventTrickOrTreatUnlockGoldenLock)
		// System.Void Framework.Utils.EventBus.Send<UI.Activity.TrickOrTreat.EventTrickOrTreatUpdateBottomBoxStatus>(UI.Activity.TrickOrTreat.EventTrickOrTreatUpdateBottomBoxStatus)
		// System.Void Framework.Utils.EventBus.Send<Yarn.Event3dMapLoad>(Yarn.Event3dMapLoad)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventAutoRainbowSwitch>(Yarn.EventAutoRainbowSwitch)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventGameProgressValue>(Yarn.EventGameProgressValue)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventInputLongTouchRelease>(Yarn.EventInputLongTouchRelease)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventMatch3DBoxPayUnlock>(Yarn.EventMatch3DBoxPayUnlock)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventMatch3DBoxUnlock>(Yarn.EventMatch3DBoxUnlock)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventMatch3DExtraScrewChange>(Yarn.EventMatch3DExtraScrewChange)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventMatch3DGuideItemGot>(Yarn.EventMatch3DGuideItemGot)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventMatch3DUseBroom>(Yarn.EventMatch3DUseBroom)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventMatch3DUseElectricDrill>(Yarn.EventMatch3DUseElectricDrill)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventMatch3DUseRainbow>(Yarn.EventMatch3DUseRainbow)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventMatchItemUnlock>(Yarn.EventMatchItemUnlock)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventMatchLoadLastLevel>(Yarn.EventMatchLoadLastLevel)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventMatchLoadNextLevel>(Yarn.EventMatchLoadNextLevel)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventShowLevelTips>(Yarn.EventShowLevelTips)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventWeeklyChangedCollect>(Yarn.EventWeeklyChangedCollect)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventYarnCameraChanged>(Yarn.EventYarnCameraChanged)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventYarnCameraInitFinish>(Yarn.EventYarnCameraInitFinish)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventYarnChangeToRainbow>(Yarn.EventYarnChangeToRainbow)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventYarnLayerCollectinStart>(Yarn.EventYarnLayerCollectinStart)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventYarnLayerCollectingFinish>(Yarn.EventYarnLayerCollectingFinish)
		// System.Void Framework.Utils.EventBus.Send<Yarn.EventYarnLogLayerStatus>(Yarn.EventYarnLogLayerStatus)
		// System.Void Framework.Utils.EventBus.Send<fsm_new.EventAsmrGroupChange>(fsm_new.EventAsmrGroupChange)
		// System.Void Framework.Utils.EventBus.Send<fsm_new.EventAsmrStepChange>(fsm_new.EventAsmrStepChange)
		// System.Void Framework.Utils.EventBus.UnRegister<DragonPlus.Localization.EventLanguageChange>(System.Action<DragonPlus.Localization.EventLanguageChange>)
		// System.Void Framework.Utils.EventBus.UnRegister<EventGuideContinueStart>(System.Action<EventGuideContinueStart>)
		// System.Void Framework.Utils.EventBus.UnRegister<EventGuideFinishFinalStep>(System.Action<EventGuideFinishFinalStep>)
		// System.Void Framework.Utils.EventBus.UnRegister<EventGuideMaskBGClick>(System.Action<EventGuideMaskBGClick>)
		// System.Void Framework.Utils.EventBus.UnRegister<EventGuideMaskClick>(System.Action<EventGuideMaskClick>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Activity.EventActivityAPIFinish>(System.Action<Framework.Activity.EventActivityAPIFinish>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Activity.EventActivityRemove>(System.Action<Framework.Activity.EventActivityRemove>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Activity.EventActivityResChanged>(System.Action<Framework.Activity.EventActivityResChanged>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Activity.EventActivityUpdate>(System.Action<Framework.Activity.EventActivityUpdate>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventAddLive>(System.Action<Framework.Game.EventAddLive>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventBuyCardSpectacularSucc>(System.Action<Framework.Game.EventBuyCardSpectacularSucc>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventBuyCatFishingSucc>(System.Action<Framework.Game.EventBuyCatFishingSucc>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventCardSpectacularClaimRewardFinish>(System.Action<Framework.Game.EventCardSpectacularClaimRewardFinish>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventCloseCardCollectBtn>(System.Action<Framework.Game.EventCloseCardCollectBtn>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventDebugShowRobotID>(System.Action<Framework.Game.EventDebugShowRobotID>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventEditTeamDetailSucc>(System.Action<Framework.Game.EventEditTeamDetailSucc>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventFreshManTeamTabRedPoint>(System.Action<Framework.Game.EventFreshManTeamTabRedPoint>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventGMSettingsUpdate>(System.Action<Framework.Game.EventGMSettingsUpdate>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventGetCard>(System.Action<Framework.Game.EventGetCard>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventGetRecommendTeamList>(System.Action<Framework.Game.EventGetRecommendTeamList>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventGetSearchTeamList>(System.Action<Framework.Game.EventGetSearchTeamList>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventGetTeamChatList>(System.Action<Framework.Game.EventGetTeamChatList>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventGetTeamTreasureActivityInfoSucc>(System.Action<Framework.Game.EventGetTeamTreasureActivityInfoSucc>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventGetTeamTreasureGetFinishReward>(System.Action<Framework.Game.EventGetTeamTreasureGetFinishReward>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventGetTeamTreasureGetIndexReward>(System.Action<Framework.Game.EventGetTeamTreasureGetIndexReward>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventGreateTeamSucc>(System.Action<Framework.Game.EventGreateTeamSucc>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventInitDebugUI>(System.Action<Framework.Game.EventInitDebugUI>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventJionTeamSucc>(System.Action<Framework.Game.EventJionTeamSucc>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventKickMember>(System.Action<Framework.Game.EventKickMember>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventLeaveTeam>(System.Action<Framework.Game.EventLeaveTeam>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventLivesGroupIteDisappear>(System.Action<Framework.Game.EventLivesGroupIteDisappear>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventOnClickGreate>(System.Action<Framework.Game.EventOnClickGreate>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventOnClickSelectBadge>(System.Action<Framework.Game.EventOnClickSelectBadge>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventOpenCardCollectBtn>(System.Action<Framework.Game.EventOpenCardCollectBtn>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventPassiveKickedTeam>(System.Action<Framework.Game.EventPassiveKickedTeam>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventRefreshAskHelpButton>(System.Action<Framework.Game.EventRefreshAskHelpButton>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventRefreshBuyRemoveAds>(System.Action<Framework.Game.EventRefreshBuyRemoveAds>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventRefreshCardRedDot>(System.Action<Framework.Game.EventRefreshCardRedDot>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventRefreshCardScore>(System.Action<Framework.Game.EventRefreshCardScore>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventRefreshCardShop>(System.Action<Framework.Game.EventRefreshCardShop>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventRefreshHelpOtherItem>(System.Action<Framework.Game.EventRefreshHelpOtherItem>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventRefreshHomeResidentButton>(System.Action<Framework.Game.EventRefreshHomeResidentButton>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventRefreshShopRvCoinItem>(System.Action<Framework.Game.EventRefreshShopRvCoinItem>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventRefreshTeamGiftItem>(System.Action<Framework.Game.EventRefreshTeamGiftItem>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventRvDailyRewardSucc>(System.Action<Framework.Game.EventRvDailyRewardSucc>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventSetTeamUIState>(System.Action<Framework.Game.EventSetTeamUIState>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventStateOverturnFinish>(System.Action<Framework.Game.EventStateOverturnFinish>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventSuperWinStreakUpdateBoxView>(System.Action<Framework.Game.EventSuperWinStreakUpdateBoxView>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventSweetCandyBuySucc>(System.Action<Framework.Game.EventSweetCandyBuySucc>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventSweetCandyTipsCancel>(System.Action<Framework.Game.EventSweetCandyTipsCancel>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventTeamGiftOfferBuySucc>(System.Action<Framework.Game.EventTeamGiftOfferBuySucc>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventTreasurePeakActorDie>(System.Action<Framework.Game.EventTreasurePeakActorDie>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventTreasurePeakActorMoveEnd>(System.Action<Framework.Game.EventTreasurePeakActorMoveEnd>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventTreasurePeakLose>(System.Action<Framework.Game.EventTreasurePeakLose>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventTreasurePeakUpDateBoxState>(System.Action<Framework.Game.EventTreasurePeakUpDateBoxState>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventTreasurePeakVideoFullChanceCount>(System.Action<Framework.Game.EventTreasurePeakVideoFullChanceCount>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventUseLive>(System.Action<Framework.Game.EventUseLive>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventVideoSpinStateRewardingBegin>(System.Action<Framework.Game.EventVideoSpinStateRewardingBegin>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventVideoSpinStateRewardingEnd>(System.Action<Framework.Game.EventVideoSpinStateRewardingEnd>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventVideoSpinToReward>(System.Action<Framework.Game.EventVideoSpinToReward>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventWeeklyChallengeBarReawrdShow>(System.Action<Framework.Game.EventWeeklyChallengeBarReawrdShow>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventWeeklyChallengeBuffChanged>(System.Action<Framework.Game.EventWeeklyChallengeBuffChanged>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventWeeklyChallengeFirstHelperClose>(System.Action<Framework.Game.EventWeeklyChallengeFirstHelperClose>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Game.EventWeeklyChallengeNextWeek>(System.Action<Framework.Game.EventWeeklyChallengeNextWeek>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Main.EventOnApplicationPause>(System.Action<Framework.Main.EventOnApplicationPause>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.UI.EVENT_UI_CLOSE>(System.Action<Framework.UI.EVENT_UI_CLOSE>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.UI.EVENT_UI_CLOSE_ALL_POPUP>(System.Action<Framework.UI.EVENT_UI_CLOSE_ALL_POPUP>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.UI.EVENT_UI_CLOSE_ALL_VIEW>(System.Action<Framework.UI.EVENT_UI_CLOSE_ALL_VIEW>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.UserGroup.EventUserGroupInfoUpdated>(System.Action<Framework.UserGroup.EventUserGroupInfoUpdated>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Utils.EventOnBackgroundMusicRestart>(System.Action<Framework.Utils.EventOnBackgroundMusicRestart>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Utils.EventSettingsChange>(System.Action<Framework.Utils.EventSettingsChange>)
		// System.Void Framework.Utils.EventBus.UnRegister<Framework.Utils.EventStorageReload>(System.Action<Framework.Utils.EventStorageReload>)
		// System.Void Framework.Utils.EventBus.UnRegister<Main.Events.EventBuyBoostItemGot>(System.Action<Main.Events.EventBuyBoostItemGot>)
		// System.Void Framework.Utils.EventBus.UnRegister<Main.Events.EventFinishCurrHomeTask>(System.Action<Main.Events.EventFinishCurrHomeTask>)
		// System.Void Framework.Utils.EventBus.UnRegister<Main.Events.EventGameLeftTime>(System.Action<Main.Events.EventGameLeftTime>)
		// System.Void Framework.Utils.EventBus.UnRegister<Main.Events.EventGameRevive>(System.Action<Main.Events.EventGameRevive>)
		// System.Void Framework.Utils.EventBus.UnRegister<Main.Events.EventGameTimeHide>(System.Action<Main.Events.EventGameTimeHide>)
		// System.Void Framework.Utils.EventBus.UnRegister<Main.Events.EventMatchGameFail>(System.Action<Main.Events.EventMatchGameFail>)
		// System.Void Framework.Utils.EventBus.UnRegister<Main.Events.EventMatchGameQuit>(System.Action<Main.Events.EventMatchGameQuit>)
		// System.Void Framework.Utils.EventBus.UnRegister<Main.Events.EventMatchGameRetry>(System.Action<Main.Events.EventMatchGameRetry>)
		// System.Void Framework.Utils.EventBus.UnRegister<Main.Events.EventMatchGameStart>(System.Action<Main.Events.EventMatchGameStart>)
		// System.Void Framework.Utils.EventBus.UnRegister<Main.Events.EventMatchGameWin>(System.Action<Main.Events.EventMatchGameWin>)
		// System.Void Framework.Utils.EventBus.UnRegister<Main.Events.EventMatchWinLevelChange>(System.Action<Main.Events.EventMatchWinLevelChange>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventMiniGameLevelFailRetryClicked>(System.Action<MiniGame.EventMiniGameLevelFailRetryClicked>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventMiniGameLevelWin>(System.Action<MiniGame.EventMiniGameLevelWin>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventMiniGameLevelWinClaimed>(System.Action<MiniGame.EventMiniGameLevelWinClaimed>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventMiniGameSelectionClicked>(System.Action<MiniGame.EventMiniGameSelectionClicked>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventMiniGameStoryFinished>(System.Action<MiniGame.EventMiniGameStoryFinished>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventMiniStoryDirectFinish>(System.Action<MiniGame.EventMiniStoryDirectFinish>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventMinigameButtonReset>(System.Action<MiniGame.EventMinigameButtonReset>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventMinigameEnterSelections>(System.Action<MiniGame.EventMinigameEnterSelections>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventMinigameLevelUnlock>(System.Action<MiniGame.EventMinigameLevelUnlock>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventMinigameLevelUnlockSuccess>(System.Action<MiniGame.EventMinigameLevelUnlockSuccess>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventMinigameProgressChanged>(System.Action<MiniGame.EventMinigameProgressChanged>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventMinigameStoryStart>(System.Action<MiniGame.EventMinigameStoryStart>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventUIChapterClose>(System.Action<MiniGame.EventUIChapterClose>)
		// System.Void Framework.Utils.EventBus.UnRegister<MiniGame.EventUIChapterOpen>(System.Action<MiniGame.EventUIChapterOpen>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventOnCreateFaqAnswer>(System.Action<Scripts.UI.EventOnCreateFaqAnswer>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventOnCreateFaqQuestion>(System.Action<Scripts.UI.EventOnCreateFaqQuestion>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventOnRefreshBindEmailButton>(System.Action<Scripts.UI.EventOnRefreshBindEmailButton>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventOnRefreshInviteFriendsButton>(System.Action<Scripts.UI.EventOnRefreshInviteFriendsButton>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventOnRefreshMailButton>(System.Action<Scripts.UI.EventOnRefreshMailButton>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventOnRefreshSupportRedPoint>(System.Action<Scripts.UI.EventOnRefreshSupportRedPoint>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventOnScrollviewToEnd>(System.Action<Scripts.UI.EventOnScrollviewToEnd>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventRefreshResourceShow>(System.Action<Scripts.UI.EventRefreshResourceShow>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventReviveTipDotActive>(System.Action<Scripts.UI.EventReviveTipDotActive>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventUIASMRCoinBarClick>(System.Action<Scripts.UI.EventUIASMRCoinBarClick>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventUIASMRCoinBarUpadte>(System.Action<Scripts.UI.EventUIASMRCoinBarUpadte>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventUILevelBtnClick>(System.Action<Scripts.UI.EventUILevelBtnClick>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventUILevelBtnTip>(System.Action<Scripts.UI.EventUILevelBtnTip>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventUILifeBarClick>(System.Action<Scripts.UI.EventUILifeBarClick>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventUIMainTabClick>(System.Action<Scripts.UI.EventUIMainTabClick>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventUIMoneyBarClick>(System.Action<Scripts.UI.EventUIMoneyBarClick>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.EventUIMoneyBarUpdate>(System.Action<Scripts.UI.EventUIMoneyBarUpdate>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.Events.EventCloseMiniGameMain>(System.Action<Scripts.UI.Events.EventCloseMiniGameMain>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.Events.EventGameWinVideoClick>(System.Action<Scripts.UI.Events.EventGameWinVideoClick>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.Events.EventOnPlayerInfoChange>(System.Action<Scripts.UI.Events.EventOnPlayerInfoChange>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.Events.EventOnRefreshLockTips>(System.Action<Scripts.UI.Events.EventOnRefreshLockTips>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.Events.EventOnRefreshPortraitRedPoint>(System.Action<Scripts.UI.Events.EventOnRefreshPortraitRedPoint>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.Events.EventUIMiniGameBtnClick>(System.Action<Scripts.UI.Events.EventUIMiniGameBtnClick>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.Events.EventUIMiniGameClose>(System.Action<Scripts.UI.Events.EventUIMiniGameClose>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.Events.EventUIWeeklyChallengeBarProgressingFinish>(System.Action<Scripts.UI.Events.EventUIWeeklyChallengeBarProgressingFinish>)
		// System.Void Framework.Utils.EventBus.UnRegister<Scripts.UI.Events.EventUIWeeklyChallengeProgressing>(System.Action<Scripts.UI.Events.EventUIWeeklyChallengeProgressing>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.BattlePass.EventBattlePassCollectReward>(System.Action<UI.Activity.BattlePass.EventBattlePassCollectReward>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.BattlePass.EventBattlePassMoveToTargetFinish>(System.Action<UI.Activity.BattlePass.EventBattlePassMoveToTargetFinish>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.BattlePass.EventBattlePassTicketBuy>(System.Action<UI.Activity.BattlePass.EventBattlePassTicketBuy>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.BattlePass.EventBattlePassUnlockGoldenLock>(System.Action<UI.Activity.BattlePass.EventBattlePassUnlockGoldenLock>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.BattlePass.EventBattlePassUpdateBottomBoxStatus>(System.Action<UI.Activity.BattlePass.EventBattlePassUpdateBottomBoxStatus>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.Christmas.EventChristmasCollectReward>(System.Action<UI.Activity.Christmas.EventChristmasCollectReward>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.Christmas.EventChristmasMoveToTargetFinish>(System.Action<UI.Activity.Christmas.EventChristmasMoveToTargetFinish>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.Christmas.EventChristmasTicketBuy>(System.Action<UI.Activity.Christmas.EventChristmasTicketBuy>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.Christmas.EventChristmasUnlockGoldenLock>(System.Action<UI.Activity.Christmas.EventChristmasUnlockGoldenLock>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.NewYear.EventNewYearCollectReward>(System.Action<UI.Activity.NewYear.EventNewYearCollectReward>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.NewYear.EventNewYearMoveToTargetFinish>(System.Action<UI.Activity.NewYear.EventNewYearMoveToTargetFinish>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.NewYear.EventNewYearTicketBuy>(System.Action<UI.Activity.NewYear.EventNewYearTicketBuy>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.NewYear.EventNewYearUnlockGoldenLock>(System.Action<UI.Activity.NewYear.EventNewYearUnlockGoldenLock>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.TrickOrTreat.EventTrickOrTreatCollectReward>(System.Action<UI.Activity.TrickOrTreat.EventTrickOrTreatCollectReward>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.TrickOrTreat.EventTrickOrTreatMoveToTargetFinish>(System.Action<UI.Activity.TrickOrTreat.EventTrickOrTreatMoveToTargetFinish>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.TrickOrTreat.EventTrickOrTreatTicketBuy>(System.Action<UI.Activity.TrickOrTreat.EventTrickOrTreatTicketBuy>)
		// System.Void Framework.Utils.EventBus.UnRegister<UI.Activity.TrickOrTreat.EventTrickOrTreatUnlockGoldenLock>(System.Action<UI.Activity.TrickOrTreat.EventTrickOrTreatUnlockGoldenLock>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.Event3dMapLoad>(System.Action<Yarn.Event3dMapLoad>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventAutoRainbowSwitch>(System.Action<Yarn.EventAutoRainbowSwitch>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventGameProgressValue>(System.Action<Yarn.EventGameProgressValue>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventInputLongTouchRelease>(System.Action<Yarn.EventInputLongTouchRelease>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventMatch3DBoxPayUnlock>(System.Action<Yarn.EventMatch3DBoxPayUnlock>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventMatch3DBoxUnlock>(System.Action<Yarn.EventMatch3DBoxUnlock>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventMatch3DExtraScrewChange>(System.Action<Yarn.EventMatch3DExtraScrewChange>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventMatch3DGuideItemGot>(System.Action<Yarn.EventMatch3DGuideItemGot>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventMatch3DUseBroom>(System.Action<Yarn.EventMatch3DUseBroom>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventMatch3DUseElectricDrill>(System.Action<Yarn.EventMatch3DUseElectricDrill>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventMatch3DUseRainbow>(System.Action<Yarn.EventMatch3DUseRainbow>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventMatchItemUnlock>(System.Action<Yarn.EventMatchItemUnlock>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventMatchLoadLastLevel>(System.Action<Yarn.EventMatchLoadLastLevel>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventMatchLoadNextLevel>(System.Action<Yarn.EventMatchLoadNextLevel>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventShowLevelTips>(System.Action<Yarn.EventShowLevelTips>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventWeeklyChangedCollect>(System.Action<Yarn.EventWeeklyChangedCollect>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventYarnCameraChanged>(System.Action<Yarn.EventYarnCameraChanged>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventYarnCameraInitFinish>(System.Action<Yarn.EventYarnCameraInitFinish>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventYarnChangeToRainbow>(System.Action<Yarn.EventYarnChangeToRainbow>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventYarnLayerCollectinStart>(System.Action<Yarn.EventYarnLayerCollectinStart>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventYarnLayerCollectingFinish>(System.Action<Yarn.EventYarnLayerCollectingFinish>)
		// System.Void Framework.Utils.EventBus.UnRegister<Yarn.EventYarnLogLayerStatus>(System.Action<Yarn.EventYarnLogLayerStatus>)
		// System.Void Framework.Utils.EventBus.UnRegister<fsm_new.EventAsmrGroupChange>(System.Action<fsm_new.EventAsmrGroupChange>)
		// System.Void Framework.Utils.EventBus.UnRegister<fsm_new.EventAsmrStepChange>(System.Action<fsm_new.EventAsmrStepChange>)
		// System.Void Framework.Utils.EventBus.UnRegister<object>(System.Action<object>)
		// Scripts.Team.PlayerExtraData Newtonsoft.Json.JsonConvert.DeserializeObject<Scripts.Team.PlayerExtraData>(string)
		// Scripts.Team.PlayerExtraData Newtonsoft.Json.JsonConvert.DeserializeObject<Scripts.Team.PlayerExtraData>(string,Newtonsoft.Json.JsonSerializerSettings)
		// Scripts.Team.TeamEnergyGiftExtraData Newtonsoft.Json.JsonConvert.DeserializeObject<Scripts.Team.TeamEnergyGiftExtraData>(string)
		// Scripts.Team.TeamEnergyGiftExtraData Newtonsoft.Json.JsonConvert.DeserializeObject<Scripts.Team.TeamEnergyGiftExtraData>(string,Newtonsoft.Json.JsonSerializerSettings)
		// object Newtonsoft.Json.JsonConvert.DeserializeObject<object>(string)
		// object Newtonsoft.Json.JsonConvert.DeserializeObject<object>(string,Newtonsoft.Json.JsonSerializerSettings)
		// int SRF.SRFIListExtensions.Random<int>(System.Collections.Generic.IList<int>)
		// object SRF.SRFIListExtensions.Random<object>(System.Collections.Generic.IList<object>)
		// object System.Activator.CreateInstance<object>()
		// object[] System.Array.Empty<object>()
		// int System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int,int>(System.Collections.Generic.IReadOnlyDictionary<int,int>,int)
		// int System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int,int>(System.Collections.Generic.IReadOnlyDictionary<int,int>,int,int)
		// bool System.Enum.TryParse<int>(string,bool,int&)
		// bool System.Enum.TryParse<int>(string,int&)
		// bool System.Linq.Enumerable.All<object>(System.Collections.Generic.IEnumerable<object>,System.Func<object,bool>)
		// bool System.Linq.Enumerable.Contains<object>(System.Collections.Generic.IEnumerable<object>,object)
		// bool System.Linq.Enumerable.Contains<object>(System.Collections.Generic.IEnumerable<object>,object,System.Collections.Generic.IEqualityComparer<object>)
		// int System.Linq.Enumerable.Count<object>(System.Collections.Generic.IEnumerable<object>,System.Func<object,bool>)
		// System.Collections.Generic.KeyValuePair<object,object> System.Linq.Enumerable.ElementAt<System.Collections.Generic.KeyValuePair<object,object>>(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,object>>,int)
		// object System.Linq.Enumerable.First<object>(System.Collections.Generic.IEnumerable<object>)
		// object System.Linq.Enumerable.Last<object>(System.Collections.Generic.IEnumerable<object>)
		// int System.Linq.Enumerable.Max<object>(System.Collections.Generic.IEnumerable<object>,System.Func<object,int>)
		// System.Linq.IOrderedEnumerable<System.Collections.Generic.KeyValuePair<float,object>> System.Linq.Enumerable.OrderByDescending<System.Collections.Generic.KeyValuePair<float,object>,float>(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<float,object>>,System.Func<System.Collections.Generic.KeyValuePair<float,object>,float>)
		// System.Collections.Generic.IEnumerable<int> System.Linq.Enumerable.Select<System.ValueTuple<int,object>,int>(System.Collections.Generic.IEnumerable<System.ValueTuple<int,object>>,System.Func<System.ValueTuple<int,object>,int>)
		// System.Collections.Generic.IEnumerable<int> System.Linq.Enumerable.Select<object,int>(System.Collections.Generic.IEnumerable<object>,System.Func<object,int>)
		// System.Collections.Generic.IEnumerable<object> System.Linq.Enumerable.Select<object,object>(System.Collections.Generic.IEnumerable<object>,System.Func<object,object>)
		// System.Collections.Generic.KeyValuePair<object,uint>[] System.Linq.Enumerable.ToArray<System.Collections.Generic.KeyValuePair<object,uint>>(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,uint>>)
		// object[] System.Linq.Enumerable.ToArray<object>(System.Collections.Generic.IEnumerable<object>)
		// System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<float,object>> System.Linq.Enumerable.ToList<System.Collections.Generic.KeyValuePair<float,object>>(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<float,object>>)
		// System.Collections.Generic.List<float> System.Linq.Enumerable.ToList<float>(System.Collections.Generic.IEnumerable<float>)
		// System.Collections.Generic.List<int> System.Linq.Enumerable.ToList<int>(System.Collections.Generic.IEnumerable<int>)
		// System.Collections.Generic.List<object> System.Linq.Enumerable.ToList<object>(System.Collections.Generic.IEnumerable<object>)
		// System.Collections.Generic.IEnumerable<int> System.Linq.Enumerable.Iterator<System.ValueTuple<int,object>>.Select<int>(System.Func<System.ValueTuple<int,object>,int>)
		// System.Collections.Generic.IEnumerable<int> System.Linq.Enumerable.Iterator<object>.Select<int>(System.Func<object,int>)
		// System.Collections.Generic.IEnumerable<object> System.Linq.Enumerable.Iterator<object>.Select<object>(System.Func<object,object>)
		// System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,object>(System.Runtime.CompilerServices.TaskAwaiter&,object&)
		// System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<object>(object&)
		// object& System.Runtime.CompilerServices.Unsafe.As<object,object>(object&)
		// System.Void* System.Runtime.CompilerServices.Unsafe.AsPointer<object>(object&)
		// object UnityEngine.Component.GetComponent<object>()
		// object UnityEngine.Component.GetComponentInParent<object>()
		// object[] UnityEngine.Component.GetComponentsInChildren<object>()
		// object[] UnityEngine.Component.GetComponentsInChildren<object>(bool)
		// object UnityEngine.GameObject.AddComponent<object>()
		// object UnityEngine.GameObject.GetComponent<object>()
		// object UnityEngine.GameObject.GetComponentInChildren<object>()
		// object UnityEngine.GameObject.GetComponentInChildren<object>(bool)
		// object[] UnityEngine.GameObject.GetComponentsInChildren<object>()
		// object[] UnityEngine.GameObject.GetComponentsInChildren<object>(bool)
		// object UnityEngine.Object.Instantiate<object>(object)
		// object UnityEngine.Object.Instantiate<object>(object,UnityEngine.Transform)
		// object UnityEngine.Object.Instantiate<object>(object,UnityEngine.Transform,bool)
		// object UnityEngine.Object.Instantiate<object>(object,UnityEngine.Vector3,UnityEngine.Quaternion)
		// object UnityEngine.Resources.Load<object>(string)
		// string string.Join<int>(string,System.Collections.Generic.IEnumerable<int>)
		// string string.JoinCore<int>(System.Char*,int,System.Collections.Generic.IEnumerable<int>)
	}
}