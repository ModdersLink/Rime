///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// BFUISystemConfigAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUISystemConfigAsset :
		IDiceUISystemConfigAsset
	{
		/// <remarks>
		/// HudShakeSettings: 'BFUIHudShakeSettings' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { AimTrackingSettings: { YAngleCurve: null, XAngleCurve: null, YScale: 50.0, FilterSize: 3, XScale: 80.0, DampeningFactorX: 0.3, DampeningFactorY: 0.7, YDisplacementFactor: 0.4, YAngleMax: 90.0, YAngleThreshold: 0.0, XAngleMax: 90.0, XAngleThreshold: 0.0 }, ViewSwaySettings: { YSwayCurve: null, XSwayCurve: null, FilterSize: 1, XSwayThreshold: 0.0, XSwayMax: 1.0, YSwayThreshold: 0.0, YScale: 10.0, XScale: 10.0, YSwayMax: 1.0 }, CameraShakeSettings: { XAngleCurve: null, YAngleCurve: null, XScale: 100.0, XAngleThreshold: 0.0, YAngleMax: 10.0, YScale: 100.0, XAngleMax: 10.0, YAngleThreshold: 0.0 }, Enabled: true } in Glacier, { AimTrackingSettings: { XAngleCurve: null, YAngleCurve: null, DampeningFactorX: 0.3, YAngleThreshold: 0.0, XScale: 80.0, XAngleThreshold: 0.0, DampeningFactorY: 0.7, FilterSize: 3, YScale: 50.0, YDisplacementFactor: 0.4, XAngleMax: 90.0, YAngleMax: 90.0 }, ViewSwaySettings: { XSwayCurve: null, YSwayCurve: null, XScale: 10.0, YSwayThreshold: 0.0, XSwayThreshold: 0.0, FilterSize: 1, YSwayMax: 1.0, YScale: 10.0, XSwayMax: 1.0 }, CameraShakeSettings: { YAngleCurve: null, XAngleCurve: null, XScale: 100.0, XAngleThreshold: 0.0, YAngleThreshold: 0.0, YScale: 100.0, XAngleMax: 10.0, YAngleMax: 10.0 }, Enabled: true } in Kingston.<br/>
		/// </remarks>
		IBFUIHudShakeSettings HudShakeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalizationConfig: 'BFUILocalizationConfig' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { TimeString: "LOCALIZER_TIME_FORMAT", NumberString: "LOCALIZER_NUMBER", CurrencyString: "LOCALIZER_CURRENCY", DateString: "LOCALIZER_DATE_FORMAT" } in Glacier.<br/>
		/// </remarks>
		IBFUILocalizationConfig LocalizationConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputModeSettings: 'BFUIInputModeSettings' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { _field_0xe19e2791: { SettingReference: { Item: null }, FallbackValue: false }, _field_0x9609a10d: 0.5, TimeToHoldInputMode: 1.0, TimeDifferenceToSwitch: 0.3 } in Glacier, { TimeToHoldInputMode: 1.0, TimeDifferenceToSwitch: 0.3 } in Kingston.<br/>
		/// </remarks>
		IBFUIInputModeSettings InputModeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldIconCfg: 'UIWorldIconConfiguration' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { DefaultNametagCfg: null, MinVerticalDistanceToCheckAboveBelow: 2.5 } in Glacier, { StdColors: { Neutral: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, SquadMember2: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, DebugColor: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Enemy: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Rarity2: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Rarity5: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Team1: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, SquadMemberName: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Squad: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Team4: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, TeamMemberName: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Admin: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Self: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Foreground: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, EnemyPlayerName: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Rarity4: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Team: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Rarity3: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Team3: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Accent: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Commander: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, SquadMember5: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, CommoRose: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, SquadMember3: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, SquadMember4: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, SquadMember1: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Caution: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Team2: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Spectator: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Rarity1: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 } }, LockingCfg: { TextColor: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Effect: null, LockedText: "SHOOT", Font: null, LockedGuidingText: "HOLD", DefaultChevronIcon: "locking.square", NotLockedGuidingText: "LOST", DefaultTargetIcon: "locking.brackets", PulseDuration: 1.0, LockingBlinkRate: 0.175, TextScale: 1.0, PulseTargetChevronSpacing: 10, UnavalibleAlpha: 0.0, LockedQuadSpacing: 0, DistanceScale: 60.0, LockingQuadSpacingStart: 0, TextOffset: 0.0, DistanceMaxScaleMod: 0.8, DistanceTextOffset: 64, LockTextOffset: 64 }, InteractionDistanceIcon: { InteractionIconOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, IconBehavior: null, ProgressbarScale: 1.0, ProgressbarWidth: 2.0 }, DakarInteractionDistanceIcon: { InteractionIconOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, IconBehavior: null, ProgressbarScale: 1.0, ProgressbarWidth: 2.0 }, FortificationDensity: { LowIconName: "", IconBehavior: null, MediumIconName: "", HighIconName: "", SphereQueryRadius: 50.0, LowThreshold: 4, HighThreshold: 11 }, Fortification: { IconName: "", BuiltIconBehavior: null, BuiltIconName: "", IconBehavior: null, BackgroundScale: 1.0, BackgroundOpacity: 0.15, SphereQueryRadius: 50.0 }, VehicleResupplyAmmo: { InteractAsset: null, IconName: "", IconBehavior: null, LowOnAmmoThreshold: 0.0, MaxNumIcons: 0 }, VehicleRepairDamage: { InteractAsset: null, IconName: "", IconBehavior: null, LowOnAmmoThreshold: 0.0, MaxNumIcons: 0 }, ShieldIconCfg: { VehicleShieldIcon: "base", PortableGadgetIcon: "grenade", PortableShieldIcon: "grenade.dir", BlinkRate: 0.175 }, DakarNametagCfg: null, CoopNametagCfg: null, ColorBlindModes: null, MapFont: null, HudEffect: null, DefaultNametagCfg: null, MapEffect: null, HardcoreNametagCfg: null, _field_0xfe7b4a66: null, HudFont: null, ObjectiveIconCfg: { LabelAndDistanceGradientSize: { X: 1000.0, Y: 300.0 }, LabelOffsetY: 67.0, IconGradientScale: 1.0, IconGradientOpacity: 0.15, DistanceOffsetY: 45.0, LabelAndDistanceGradientOffset: 55.0, LookAtFadeInStep: 0.334, NoSquadOrderAlpha: 0.3, TextAlpha: 1.0, LookAtGradientFadeOutStep: 0.02, CapturePulseAlphaModifier: 1.0, HealthTextPadding: 0.0, LookAtGradientFadeInStep: 0.05, LookAtFadeOutStep: 0.1, HealthOffsetY: -40.0, CapturePulseStrength: 0.6, CapturePulseRate: 1.0, HealthIconOffsetY: 0.0, StageIconOffsetY: -40.0, LabelAndDistanceGradientOpacity: 0.3, HealthNeutralTextColor: true }, GrenadeCfg: { MagneticEdgeOffsetMultiplierFar: 0.0, IconVerticalOffset: 0.3, MaxScaleAtDist: 0.0, MinScaleAtDist: 12.0, MagneticEdgeNearDist: 12.0, MagneticEdgeFarDist: 16.0, FadeStartDist: 15.0, WarningFadeStartDist: 5.0, MagneticEdgeOffsetMultiplierNear: 3.0, MinScale: 0.4, DisappearDist: 20.0, WarningDisappearDist: 8.0, MaxScale: 1.2 }, SoldierResupply: { CooldownIconAlpha: 0.5, MaxNumIcons: 0, LowOnHealthVehicleThreshold: 0.65, LowOnAmmoThreshold: 0.0, MaxNumAmmoIcons: 0, MaxNumHealthIcons: 0, LowOnHealthThreshold: 0.0 }, SpectatorOverviewNoBordersClipMarginsCfg: { Bottom: 0.0, Left: 0.0, Top: 0.0, Right: 0.0 }, Deploy3DClipMarginsCfg: { Bottom: 0.0, Left: 0.0, Top: 0.0, Right: 0.0 }, SpectatorOverviewClipMarginsCfg: { Bottom: 0.0, Left: 0.0, Top: 0.0, Right: 0.0 }, ClipMarginsCfg: { Bottom: 0.0, Left: 0.0, Top: 0.0, Right: 0.0 }, ZoneDistanceCfg: { CriticalDistance: 0.0, CloseDistance: 0.0 }, OcclusionResupplyAlpha: 0.25, OcclusionBombAlpha: 0.25, ClipCornerRadius: 150.0, MinVerticalDistanceToCheckAboveBelow: 2.5, OcclusionCapturePointAlpha: 0.25, RequestIconBlinkRate: 0.25, OcclusionFortificationAlpha: 0.25, OcclusionAlphaFadeSpeeed: 1.0, KitIconVisibilityTime: 7.0, OcclusionHQAlpha: 0.25, _field_0xc483ac94: 1.0, OcclusionProjectileAlpha: 0.25, OcclusionNametagAlpha: 0.25, OcclusionVehicleAlpha: 0.25, _field_0x3e4d7cd4: { _field_0x7d59b9b4: { _field_0xb6d6f480: true, CapturePointIconsEnabled: true, _field_0x163d1ad3: true, VehicleIconsEnabled: true, _field_0xdb1d7920: true, _field_0xa3b981df: true, PlayerIconsEnabled: true, MiscIconsEnabled: true }, _field_0x2494621d: { MiscIconsEnabled: true, VehicleIconsEnabled: true, CapturePointIconsEnabled: true, _field_0xa3b981df: true, PlayerIconsEnabled: true } }, _field_0xcaedff03: { VehicleIconsEnabled: true, GrenadeIconsEnabled: true, TrackPlayerIconsEnabled: true, ResupplyIconsEnabled: true, ProjectileIconsEnabled: true, PlayerIconsEnabled: true, VehicleInteractionIconsEnabled: true, InteractionIconsEnabled: true, PickupIconsEnabled: true, ReconstructionIconsEnabled: true }, OcclusionFadeEnabled: false, AllowAIWorldPlayerIcons: false } in Kingston.<br/>
		/// </remarks>
		IUIWorldIconConfiguration WorldIconCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwardMessageManagerConfig: '_type_0x163589f5' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0x163589f5? AwardMessageManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairManagerConfig: 'BFUICrosshairConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUICrosshairConfigAsset? CrosshairManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurveyManagerConfig: 'BFUISurveyManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUISurveyManagerConfigAsset? SurveyManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SinglePlayerInfoManagerConfig: 'BFUISinglePlayerInfoManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUISinglePlayerInfoManagerConfigAsset? SinglePlayerInfoManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterCollectionViewManagerConfig: 'BFUICharacterCollectionViewManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUICharacterCollectionViewManagerConfigAsset? CharacterCollectionViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsoleCursorScreenData: 'BFUIConsoleCursorScreenData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIConsoleCursorScreenData? ConsoleCursorScreenData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreViewManagerConfig: 'BFUIStoreViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIStoreViewManagerConfigAsset? StoreViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameBrowsingManagerConfig: 'BFUIGameBrowsingManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIGameBrowsingManagerConfigAsset? GameBrowsingManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerformanceStatsConfig: 'BFUIPerformanceStatsConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIPerformanceStatsConfigAsset? PerformanceStatsConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LegalTextManagerConfig: 'BFUILegalTextManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUILegalTextManagerConfigAsset? LegalTextManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrossLaunchViewManagerConfig: 'BFUICrossLaunchViewManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUICrossLaunchViewManagerConfigAsset? CrossLaunchViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuResourceManagerConfig: 'BFUIMenuResourceManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIMenuResourceManagerConfigAsset? MenuResourceManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadOrderManagerConfig: 'BFUISquadOrderManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUISquadOrderManagerConfigAsset? SquadOrderManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadNameMapping: 'BFUISquadNameMappingAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUISquadNameMappingAsset? SquadNameMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompassManagerConfig: 'BFUICompassConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUICompassConfigAsset? CompassManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerScoreLogConfig: 'BFUIScoreLogConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIScoreLogConfigAsset? PlayerScoreLogConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DivisionManagerConfig: 'BFUIDivisionManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIDivisionManagerConfigAsset? DivisionManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponStateManagerConfig: 'BFUIWeaponStateManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIWeaponStateManagerConfigAsset? WeaponStateManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponAttachmentsLayeredIconsViewManagerConfig: 'BFUIWeaponAttachmentsLayeredIconsViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIWeaponAttachmentsLayeredIconsViewManagerConfigAsset? WeaponAttachmentsLayeredIconsViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModBuilderConfig: 'BFUIModBuilderConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIModBuilderConfigAsset? ModBuilderConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadIdentityMapping: 'BFUISquadIdentityMappingAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUISquadIdentityMappingAsset? SquadIdentityMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WatermarkManagerConfig: 'BFUIWatermarkManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIWatermarkManagerConfigAsset? WatermarkManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EquippedFieldPathConfig: 'BFUIEquippedFieldPathConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIEquippedFieldPathConfigAsset? EquippedFieldPathConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiGadgetsManagerConfig: 'BFUIMultiGadgetsManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIMultiGadgetsManagerConfigAsset? MultiGadgetsManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamManagerConfig: 'BFUITeamViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUITeamViewManagerConfigAsset? TeamManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommunityGamesManagerConfig: 'BFUICommunityGamesManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUICommunityGamesManagerConfigAsset? CommunityGamesManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputIconManagerConfig: 'InputIconManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IInputIconManagerConfigAsset? InputIconManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CosmeticCollectionConfig: 'BFUICosmeticCollectionViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUICosmeticCollectionViewManagerConfigAsset? CosmeticCollectionConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModerationManagerConfig: 'BFUIModerationManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIModerationManagerConfigAsset? ModerationManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExperienceBrowsingManagerConfig: 'BFUIExperienceBrowsingManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIExperienceBrowsingManagerConfigAsset? ExperienceBrowsingManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresentableItem3DViewerViewManagerConfig: 'BFUIPresentableItem3DViewerViewManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIPresentableItem3DViewerViewManagerConfigAsset? PresentableItem3DViewerViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuManagerConfig: 'BFUIMenuManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIMenuManagerConfigAsset? MenuManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1890163a: 'BFUIThinQuestsManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIThinQuestsManagerConfigAsset? _field_0x1890163a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreditsManagerConfig: 'BFUICreditsManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUICreditsManagerConfigAsset? CreditsManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CinematicsManagerConfig: 'BFUICinematicsManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUICinematicsManagerConfigAsset? CinematicsManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitIndicationMessageManagerConfig: 'BFUIHitIndicationMessageManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIHitIndicationMessageManagerConfigAsset? HitIndicationMessageManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SocialPlayerConfig: 'BFUISocialPlayerViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUISocialPlayerViewManagerConfigAsset? SocialPlayerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityCategoryMappingConfig: 'BFUIAbilityCategoryMappingAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIAbilityCategoryMappingAsset? AbilityCategoryMappingConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerAbilityManagerConfig: 'BFUIPlayerAbilityManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIPlayerAbilityManagerConfigAsset? PlayerAbilityManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllablesManagerConfig: 'BFUIControllablesManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIControllablesManagerConfigAsset? ControllablesManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuNarrationManagerConfig: 'BFUIMenuNarrationManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIMenuNarrationManagerConfigAsset? MenuNarrationManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateManagerConfig: 'BFUIStateManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIStateManagerConfigAsset? StateManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotificationsManagerConfig: 'BFUINotificationsManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUINotificationsManagerConfigAsset? NotificationsManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerfNotificationsManagerConfig: 'BFUIPerfNotificationsConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIPerfNotificationsConfigAsset? PerfNotificationsManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimapConfig: 'BFUIMinimapConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIMinimapConfigAsset? MinimapConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorManagerConfig: 'BFUISpectatorViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUISpectatorViewManagerConfigAsset? SpectatorManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattlepassManagerConfig: 'BFUIBattlepassManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIBattlepassManagerConfigAsset? BattlepassManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingDebugViewManagerConfig: 'BFUILoadingDebugViewManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUILoadingDebugViewManagerConfigAsset? LoadingDebugViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndOfRoundManagerConfig: 'BFUIEndOfRoundManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIEndOfRoundManagerConfigAsset? EndOfRoundManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x855584f1: 'BFUIPlatoonSManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIPlatoonSManagerConfigAsset? _field_0x855584f1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillFeedManagerConfig: 'BFUIKillFeedManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIKillFeedManagerConfigAsset? KillFeedManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartyUpViewManagerConfig: 'BFUIPartyUpViewManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIPartyUpViewManagerConfigAsset? PartyUpViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraniteLootLoadoutCrateViewManagerConfig: 'BFUIGraniteLootLoadoutCrateViewManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIGraniteLootLoadoutCrateViewManagerConfigAsset? GraniteLootLoadoutCrateViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrialViewManagerConfig: 'BFUITrialViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUITrialViewManagerConfigAsset? TrialViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivityManagerConfig: 'BFUIActivityManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIActivityManagerConfigAsset? ActivityManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputActionMap: 'BFUIInputActionMapAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIInputActionMapAsset? InputActionMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponCustomizationViewManagerConfig: 'BFUIWeaponCustomizationViewManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIWeaponCustomizationViewManagerConfigAsset? WeaponCustomizationViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChatManagerConfig: 'BFUIChatManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIChatManagerConfigAsset? ChatManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldLogManagerConfig: 'BFUIWorldLogManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIWorldLogManagerConfigAsset? WorldLogManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TutorialManagerConfig: 'BFUITutorialManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUITutorialManagerConfigAsset? TutorialManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubtitleManagerConfig: 'BFUISubtitleManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUISubtitleManagerConfigAsset? SubtitleManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DLCFunctionsManagerConfig: 'BFUIDLCFunctionsManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIDLCFunctionsManagerConfigAsset? DLCFunctionsManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewsViewManagerConfig: 'BFUINewsViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUINewsViewManagerConfigAsset? NewsViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf2b32dc3: '_type_0xa9026e64' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0xa9026e64? _field_0xf2b32dc3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengesViewManagerConfig: 'BFUIChallengesViewManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIChallengesViewManagerConfigAsset? ChallengesViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x85da45de: '_type_0xb44c0f77' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0xb44c0f77? _field_0x85da45de
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PipManagerConfig: '_type_0x4fde455d' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0x4fde455d? PipManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PictureInPictureCameraManagerConfig: 'BFUIPictureInPictureCameraManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIPictureInPictureCameraManagerConfigAsset? PictureInPictureCameraManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployManagerConfig: 'BFUIDeployManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIDeployManagerConfigAsset? DeployManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerPairingManagerConfigAsset: 'BFUIControllerPairingManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIControllerPairingManagerConfigAsset? ControllerPairingManagerConfigAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OptionsManagerConfig: 'BFUIOptionsManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIOptionsManagerConfigAsset? OptionsManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeObjectivesManagerConfig: 'BFUIGameModeObjectivesManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIGameModeObjectivesManagerConfigAsset? GameModeObjectivesManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SafeAndFairPlayManagerConfig: 'BFUISafeAndFairPlayManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUISafeAndFairPlayManagerConfigAsset? SafeAndFairPlayManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuestManagerConfig: 'BFUIQuestManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIQuestManagerConfigAsset? QuestManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommoRoseConfig: 'BFUICommoRoseManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUICommoRoseManagerConfigAsset? CommoRoseConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhotonManagerConfig: 'BFUIPhotonManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIPhotonManagerConfigAsset? PhotonManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImageLoaderManagerConfig: 'BFUIImageLoaderManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIImageLoaderManagerConfigAsset? ImageLoaderManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayMenuViewManagerConfig: 'BFUIPlayMenuViewManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIPlayMenuViewManagerConfigAsset? PlayMenuViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PortalProgressionConfig: 'BFUIPortalProgressionConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIPortalProgressionConfigAsset? PortalProgressionConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerCardManagerConfig: 'BFUIPlayerCardManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIPlayerCardManagerConfigAsset? PlayerCardManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwardManagerConfig: 'BFUIAwardManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIAwardManagerConfigAsset? AwardManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PortalCustomLobbyConfig: 'BFUIPortalCustomLobbyManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIPortalCustomLobbyManagerConfigAsset? PortalCustomLobbyConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadoutViewManagerConfig: 'BFUILoadoutViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUILoadoutViewManagerConfigAsset? LoadoutViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeaderboardManagerConfig: 'BFUILeaderboardManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUILeaderboardManagerConfigAsset? LeaderboardManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerCardMetadataManagerConfig: 'BFUIPlayerCardMetadataManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIPlayerCardMetadataManagerConfigAsset? PlayerCardMetadataManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StormManagerConfig: 'BFUIStormManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIStormManagerConfigAsset? StormManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeeplinkManagerConfig: 'BFUIDeeplinkManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIDeeplinkManagerConfigAsset? DeeplinkManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc44f8dc5: '_type_0x9f93ecf2' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0x9f93ecf2? _field_0xc44f8dc5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RimeTextureManagerConfig: 'BFUIRimeTextureManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIRimeTextureManagerConfigAsset? RimeTextureManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9943e96c: 'BFUIXPModifierManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIXPModifierManagerConfigAsset? _field_0x9943e96c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemCardConfig: 'BFUIMemCardConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIMemCardConfigAsset? MemCardConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierManagerConfig: 'BFUISoldierManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUISoldierManagerConfigAsset? SoldierManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7abcaf09: 'BFUICollectionEventsViewManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUICollectionEventsViewManagerConfigAsset? _field_0x7abcaf09
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingScreenManagerConfig: 'BFUILoadingScreenManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUILoadingScreenManagerConfigAsset? LoadingScreenManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehiclesManagerConfig: 'BFUIVehiclesManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIVehiclesManagerConfigAsset? VehiclesManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InGameTutorialManagerConfig: '_type_0x0860798f' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0x0860798f? InGameTutorialManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoipManagerConfig: 'BFUIVoipViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIVoipViewManagerConfigAsset? VoipManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategorizationTagClassificationManagerConfig: 'BFUICategorizationTagClassificationManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUICategorizationTagClassificationManagerConfigAsset? CategorizationTagClassificationManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdminViewConfig: 'BFUIAdminViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIAdminViewManagerConfigAsset? AdminViewConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerProfileManagerConfig: 'BFUIPlayerProfileManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIPlayerProfileManagerConfigAsset? PlayerProfileManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartyManagerConfig: 'BFUIPartyViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIPartyViewManagerConfigAsset? PartyManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomSpectatorManagerConfig: 'BFUICustomSpectatorViewManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUICustomSpectatorViewManagerConfigAsset? CustomSpectatorManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadManagerConfig: 'BFUISquadViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUISquadViewManagerConfigAsset? SquadManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenInfoManagerConfig: 'BFUIScreenInfoManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIScreenInfoManagerConfigAsset? ScreenInfoManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleCustomizationsViewManagerConfig: 'BFUIVehicleCustomizationsViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIVehicleCustomizationsViewManagerConfigAsset? VehicleCustomizationsViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingViewManagerConfig: 'BFUIMatchmakingViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIMatchmakingViewManagerConfigAsset? MatchmakingViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleCollectionViewManagerConfig: 'BFUIVehicleCollectionViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIVehicleCollectionViewManagerConfigAsset? VehicleCollectionViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeFilterConfig: '_type_0x0fad15bb' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0x0fad15bb? GameModeFilterConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageLogConfig: 'BFUIDamageLogManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIDamageLogManagerConfigAsset? DamageLogConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ErrorHandlingManagerConfig: 'BFUIErrorHandlingManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIErrorHandlingManagerConfigAsset? ErrorHandlingManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockingManagerConfig: 'BFUILockingManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUILockingManagerConfigAsset? LockingManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockTypeMapping: 'BFUIUnlockTypeMappingAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIUnlockTypeMappingAsset? UnlockTypeMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MockConfigs: 'BFUIMockConfigurations' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIMockConfigurations? MockConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WalletViewManagerConfig: 'BFUIWalletViewManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUIWalletViewManagerConfigAsset? WalletViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraniteAmmoCollectionViewManagerConfig: 'BFUIGraniteAmmoCollectionViewManagerConfigAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIGraniteAmmoCollectionViewManagerConfigAsset? GraniteAmmoCollectionViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotificationMessageManagerConfig: 'BFUINotificationMessageManagerConfigAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IBFUINotificationMessageManagerConfigAsset? NotificationMessageManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconAtlas: 'UIMinimapIconTextureAtlasAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IUIMinimapIconTextureAtlasAsset? IconAtlas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1a8a95bf: '_type_0xe85ee91b' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		I_type_0xe85ee91b? _field_0x1a8a95bf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x88e43129: 'BFUIHZGadgetCollectionViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIHZGadgetCollectionViewManagerConfigAsset? _field_0x88e43129
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x220cd8c0: 'BFUIHZWeaponCollectionViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIHZWeaponCollectionViewManagerConfigAsset? _field_0x220cd8c0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimapManagerConfig: 'BFUIMinimapManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIMinimapManagerConfigAsset? MinimapManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9f4be3e1: 'BFUICharacterSelectionViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUICharacterSelectionViewManagerConfigAsset? _field_0x9f4be3e1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponAttachmentsViewManagerConfig: 'BFUIWeaponAttachmentsViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIWeaponAttachmentsViewManagerConfigAsset? WeaponAttachmentsViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x521b252e: 'BFUIDeploymentRestrictionViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIDeploymentRestrictionViewManagerConfigAsset? _field_0x521b252e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreboardManagerConfig: 'BFUIScoreboardManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIScoreboardManagerConfigAsset? ScoreboardManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendsManagerConfig: 'BFUIFriendsViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIFriendsViewManagerConfigAsset? FriendsManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinusMenuViewManagerConfig: 'BFUIMinusMenuViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIMinusMenuViewManagerConfigAsset? MinusMenuViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlusMenuViewManagerConfig: 'BFUIPlusMenuViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIPlusMenuViewManagerConfigAsset? PlusMenuViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotificationViewManagerConfig: 'BFUINotificationViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUINotificationViewManagerConfigAsset? NotificationViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x60a3bf78: 'BFUIGameHintsManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIGameHintsManagerConfigAsset? _field_0x60a3bf78
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlayerManagerConfig: 'BFUILocalPlayerManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUILocalPlayerManagerConfigAsset? LocalPlayerManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponCollectionViewManagerConfig: 'BFUIWeaponCollectionViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIWeaponCollectionViewManagerConfigAsset? WeaponCollectionViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x74660a6d: '_type_0xf47f4e0b' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		I_type_0xf47f4e0b? _field_0x74660a6d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x92ac88fa: 'BFUIHZSquadMemberInfoViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIHZSquadMemberInfoViewManagerConfigAsset? _field_0x92ac88fa
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BFUIAnalogStickInputListenerElementEntityToActionUrlType_FullscreenVideo: 'BFUIPlayerManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIPlayerManagerConfigAsset? BFUIAnalogStickInputListenerElementEntityToActionUrlType_FullscreenVideo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerksConfig: 'BFUIPerksViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIPerksViewManagerConfigAsset? PerksConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x43581d99: 'BFUIGameModeTutorialManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIGameModeTutorialManagerConfigAsset? _field_0x43581d99
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x55910ee4: 'BFUIPurchaseStationConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIPurchaseStationConfigAsset? _field_0x55910ee4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2334b84f: 'BFUICallInsManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUICallInsManagerConfigAsset? _field_0x2334b84f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7c6bbeb6: 'BFUIExperienceEventManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIExperienceEventManagerConfigAsset? _field_0x7c6bbeb6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa3cdcb5b: 'BFUIHZCurrencyViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIHZCurrencyViewManagerConfigAsset? _field_0xa3cdcb5b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x907da288: 'BFUIPersonalLogConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIPersonalLogConfigAsset? _field_0x907da288
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DroneCollectionViewManagerConfig: 'BFUIDroneCollectionViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIDroneCollectionViewManagerConfigAsset? DroneCollectionViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa98b6f35: '_type_0x46de9048' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		I_type_0x46de9048? _field_0xa98b6f35
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7332ff14: '_type_0x72d6a5bb' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		I_type_0x72d6a5bb? _field_0x7332ff14
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GadgetCollectionViewManagerConfig: 'BFUIGadgetCollectionViewManagerConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIGadgetCollectionViewManagerConfigAsset? GadgetCollectionViewManagerConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputActionMarkupConfig: 'BFUIInputActionMarkupConfigAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IBFUIInputActionMarkupConfigAsset? InputActionMarkupConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
