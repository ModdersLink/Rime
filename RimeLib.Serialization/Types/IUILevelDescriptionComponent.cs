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
	/// UILevelDescriptionComponent, declared in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUILevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <summary>
		/// The type of UILevelDescriptionComponent.HintAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGameTipAsset?: 'GameTipAsset' from Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union HintAssetUnion(IGameTipAsset?, IDataContainer?);

		/// <summary>
		/// The type of UILevelDescriptionComponent.CreditsAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUICreditsAsset?&gt;: 'UICreditsAsset[]' from Casablanca, Glacier, Kingston, PVZGW1, Tunguska, Venice.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union CreditsAssetsUnion(IList<IUICreditsAsset?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of UILevelDescriptionComponent.LoadingMusic, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from DAI, Venice.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union LoadingMusicUnion(ISoundAsset?, IDataContainer?);

		/// <remarks>
		/// LoadingMusicPath: 'CString' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Venice, Warsaw, none in Glacier.<br/>
		/// Default: "" in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string LoadingMusicPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HintAsset: 'GameTipAsset' in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		HintAssetUnion HintAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreditsAssets: 'UICreditsAsset[]' in Casablanca, Glacier, Kingston, PVZGW1, Tunguska, Venice, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, MOHW, PVZGW1, Tunguska, Venice.<br/>
		/// </remarks>
		CreditsAssetsUnion CreditsAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimapData: 'UIMinimapData' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in DAI, MOHW, Venice, Blittable in Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { WorldRotation: 0.0, AirRadarRange: 700.0 } in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, { Detail: { ColorTint: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, OutlineColor: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, DistanceField: null, AlphaThreshold: 0.496, DistanceScale: 5.0, OutlineInner: 0.0, OutlineOuter: 0.0 }, Vegetation: { ColorTint: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, OutlineColor: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, DistanceField: null, AlphaThreshold: 0.496, DistanceScale: 5.0, OutlineInner: 0.0, OutlineOuter: 0.0 }, CombatAreaColor: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, FadeTexture: null, AirRadarFadeTexture: null, WorldCenter: { x: 0.0, y: 0.0 }, WorldSize: 4096.0, WorldRotation: 0.0, WorldRange: 100.0, CombatAreaFadeSpeed: 1.0, CombatAreaAlphaThreshold: 0.496, CombatAreaDistanceScale: 5.0, CombatAreaMultiplyTexture: null, CombatAreaMultiplyWrapAmount: { x: 30.0, y: 30.0 }, AirRadarRange: 700.0, UseCombatAreaTexture: true } in DAI, { AirRadarRange: 700.0, WorldRotation: 0.0, CameraLowLimit: 50.0, CameraZoomSafetySpan: 50.0, CameraHighLimit: 1000.0, UseAutomaticCameraZoomLimits: true } in Glacier, { WorldCenter: { x: 0.0, y: 0.0 }, CombatAreaColor: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, DetailTextureTint: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, CombatAreaMultiplyWrapAmount: { x: 30.0, y: 30.0 }, Vegetation: { ColorTint: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, OutlineColor: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, DistanceScale: 5.0, AlphaThreshold: 0.496, OutlineInner: 0.0, OutlineOuter: 0.0, DistanceField: null }, FadeTexture: null, StreamingMinimapDelay: 1.0, AirRadarFadeTexture: null, DetailTexture: null, Detail: { ColorTint: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, OutlineColor: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, DistanceScale: 5.0, AlphaThreshold: 0.496, OutlineInner: 0.0, OutlineOuter: 0.0, DistanceField: null }, StreamingMinimapTransitionSpeed: 1.0, WorldRotation: 0.0, WorldRange: 100.0, CombatAreaDistanceScale: 5.0, CombatAreaFadeSpeed: 1.0, CombatAreaAlphaThreshold: 0.496, CombatAreaMultiplyTexture: null, WorldSize: 4096.0, AirRadarRange: 700.0, CombatAreaScale: 1.0, UseStreamingMinimap: false, UseCombatAreaTexture: true } in Venice.<br/>
		/// </remarks>
		IUIMinimapData MinimapData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapNavigationData: 'UIMapNavigationData' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, PVZGW3, Blittable in Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: { NearestZoomRange: 200.0, ManualViewCenter: { x: 0.0, y: 0.0 }, ManualViewRange: 500.0, PanSpeed: 170.0, UseAutoView: true } in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, { ManualViewCenter: { X: 0.0, Y: 0.0 }, PanSpeed: 170.0, ManualViewRange: 500.0, NearestZoomRange: 200.0, UseAutoView: true } in Kingston, { ManualViewCenter: { x: 0.0, y: 0.0 }, NearestZoomRange: 200.0, ManualViewRange: 500.0, PanSpeed: 170.0, UseAutoView: true } in PVZGW3.<br/>
		/// </remarks>
		IUIMapNavigationData MapNavigationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SortIndex: 'Int32' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: -1 in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int SortIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GPSPosition: 'UIGPSPosition' in Casablanca, DAI, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in DAI, Havana, Kingston, PVZGW1, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { Latitude: 0.0, Longitude: 0.0, SeaLevelOffset: 0.0 } in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw, { SeaLevelOffset: 0.0, Latitude: 0.0, Longitude: 0.0 } in Kingston.<br/>
		/// </remarks>
		IUIGPSPosition GPSPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelLoadData: 'UILevelLoadData' in Casablanca, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUILevelLoadData? LevelLoadData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelCompletedStatData: 'UILevelStatData' in Casablanca, DAI, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, DAI, Glacier, Kingston, Tunguska.<br/>
		/// Default: { StatEasy: "", StatMedium: "", StatHard: "", StatHardcore: "" } in Casablanca, DAI, Tunguska, { StatHard: "", StatHardcore: "", StatEasy: "", StatMedium: "" } in Glacier, { StatHardcore: "", StatEasy: "", StatMedium: "", StatHard: "" } in Kingston.<br/>
		/// </remarks>
		IUILevelStatData LevelCompletedStatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentLevelTimeStatData: 'CString' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		string CurrentLevelTimeStatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastLevelCompletionTimeStatData: 'CString' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		string LastLevelCompletionTimeStatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BestLevelCompletionTimeStatData: 'CString' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		string BestLevelCompletionTimeStatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentLevelKillsStatData: 'CString' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		string CurrentLevelKillsStatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastLevelKillsStatData: 'CString' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		string LastLevelKillsStatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BestLevelKillsStatData: 'CString' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		string BestLevelKillsStatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentLevelAccuracyStatData: 'CString' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		string CurrentLevelAccuracyStatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastLevelAccuracyStatData: 'CString' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		string LastLevelAccuracyStatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BestLevelAccuracyStatData: 'CString' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		string BestLevelAccuracyStatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeAwardCodes: 'CString[]' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<string> ChallengeAwardCodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CodexAwardCodes: 'CString[]' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<string> CodexAwardCodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelConsumableUnlocksIds: 'UInt32[]' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<uint> LevelConsumableUnlocksIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SectorDecalTerrainFadeDistance: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float SectorDecalTerrainFadeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsMenuLevel: 'Boolean' in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, DAI, Glacier, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool IsMenuLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPlaygroundLevel: 'Boolean' in Casablanca, Glacier, Havana, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Havana, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool IsPlaygroundLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsStartupLevel: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool IsStartupLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingMusicAutomaticStop: 'Boolean' in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Kingston, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool LoadingMusicAutomaticStop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingMusic: 'SoundAsset' in DAI, Venice, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, MOHW, Venice.<br/>
		/// </remarks>
		LoadingMusicUnion LoadingMusic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelImagePath: 'CString' in DAI, Havana, MOHW, PVZGW1, PVZGW2, Talladega, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, MOHW, PVZGW1, PVZGW2, Talladega, Venice, Warsaw.<br/>
		/// Default: "" in DAI, Havana, MOHW, PVZGW1, PVZGW2, Talladega, Venice, Warsaw.<br/>
		/// </remarks>
		string LevelImagePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenshotPath: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string ScreenshotPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocationName: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		ILocalizedStringReference LocationName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelScoreStatData: 'UILevelStatData' in DAI, Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw.<br/>
		/// Default: { StatEasy: "", StatMedium: "", StatHard: "", StatHardcore: "" } in DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw.<br/>
		/// </remarks>
		IUILevelStatData LevelScoreStatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimapGamemodeTextureAtlasAsset: 'MinimapGamemodeInfoTextureAtlasAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMinimapGamemodeInfoTextureAtlasAsset? MinimapGamemodeTextureAtlasAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommanderSetup: 'CommanderLevelData' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		ICommanderLevelData? CommanderSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelCompledStatData: 'UILevelStatData' in Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw.<br/>
		/// Flags: none in Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw.<br/>
		/// Default: { StatEasy: "", StatMedium: "", StatHard: "", StatHardcore: "" } in Havana, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw.<br/>
		/// </remarks>
		IUILevelStatData LevelCompledStatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EpisodeTabSID: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "" in Havana.<br/>
		/// </remarks>
		string EpisodeTabSID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingInstallGroup: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "" in Havana.<br/>
		/// </remarks>
		string StreamingInstallGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingInstallGroupAlt: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "" in Havana.<br/>
		/// </remarks>
		string StreamingInstallGroupAlt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HubMatchData: 'HubMatchData[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IHubMatchData> HubMatchData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelAwardCodes: 'CString[]' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IList<string> LevelAwardCodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Warrants: 'WarrantData[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IWarrantData?> Warrants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreSortOverride: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool IgnoreSortOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// levelImage: 'TextureAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ITextureAsset? levelImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelLocationMarkerImage: 'SvgImage' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ISvgImage? LevelLocationMarkerImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelLocationImage: 'SvgImage' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ISvgImage? LevelLocationImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelLocationTexture: 'TextureAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ITextureAsset? LevelLocationTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptionInfo: 'UILevelDescriptionAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IUILevelDescriptionAsset? DescriptionInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingMusicFinishPlaying: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool LoadingMusicFinishPlaying
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingImagePath: 'CString' in MOHW, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, Venice.<br/>
		/// Default: "" in MOHW, Venice.<br/>
		/// </remarks>
		string LoadingImagePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SPLoadingAssetPath: 'CString' in MOHW, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, Venice.<br/>
		/// Default: "" in MOHW, Venice.<br/>
		/// </remarks>
		string SPLoadingAssetPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MPLoadingAssetPath: 'CString' in MOHW, PVZGW1, PVZGW2, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, PVZGW1, PVZGW2, Venice.<br/>
		/// Default: "" in MOHW, PVZGW1, PVZGW2, Venice.<br/>
		/// </remarks>
		string MPLoadingAssetPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootMovieClipAssetPath: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string RootMovieClipAssetPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PauseImagePath: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string PauseImagePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingWaitTime: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float LoadingWaitTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadScreenTeardownDelay: 'PlatformScalableFloat' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Default: 5.0, Xenon: 10.0, Ps3: 10.0, Gen4a: 5.0, Gen4b: 5.0 } in PVZGW1, { Default: 5.0, Xenon: 10.0, Ps3: 10.0, Gen4a: 5.0, Gen4b: 5.0, Android: 5.0, iOS: 5.0, OSX: 5.0, Linux: 5.0 } in PVZGW2, { Xenon: 10.0, Ps3: 10.0, Gen4a: 5.0, iOS: 5.0, Default: 5.0, Gen4b: 5.0, OSX: 5.0, Android: 5.0, Linux: 5.0, Nx: 5.0 } in PVZGW3.<br/>
		/// </remarks>
		IPlatformScalableFloat LoadScreenTeardownDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldOnLoadComplete: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool HoldOnLoadComplete
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelCoopDescription: 'UILevelCoopDescription[]' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<IUILevelCoopDescription> LevelCoopDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelLoadDataOverrides: 'UILevelLoadOverrideData[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IUILevelLoadOverrideData> LevelLoadDataOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RichPresenceStringId: 'OnlineRichPresenceString' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IOnlineRichPresenceString? RichPresenceStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
