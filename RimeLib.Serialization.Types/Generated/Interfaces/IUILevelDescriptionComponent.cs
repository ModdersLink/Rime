///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>UILevelDescriptionComponent, in Havana, Venice, Warsaw.</summary>
public interface IUILevelDescriptionComponent : ILevelDescriptionComponent
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> CommanderSetup { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IUICreditsAsset> CreditsAssets { get; set; }
	/// <summary>In Havana.</summary>
	string EpisodeTabSID { get; set; }
	IUIGPSPosition GPSPosition { get; set; }
	CtrRef<IGameTipAsset> HintAsset { get; set; }
	/// <summary>In Havana.</summary>
	List<IHubMatchData> HubMatchData { get; set; }
	/// <summary>In Havana.</summary>
	bool IgnoreSortOverride { get; set; }
	bool IsMenuLevel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsPlaygroundLevel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> LevelAwardCodes { get; set; }
	IUILevelStatData LevelCompledStatData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> LevelConsumableUnlocksIds { get; set; }
	string LevelImagePath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUILevelLoadData> LevelLoadData { get; set; }
	IUILevelStatData LevelScoreStatData { get; set; }
	/// <summary>In Venice.</summary>
	string LoadingImagePath { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundAsset> LoadingMusic { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LoadingMusicAutomaticStop { get; set; }
	string LoadingMusicPath { get; set; }
	/// <summary>In Venice.</summary>
	string MPLoadingAssetPath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIMapNavigationData MapNavigationData { get; set; }
	IUIMinimapData MinimapData { get; set; }
	/// <summary>In Venice.</summary>
	string SPLoadingAssetPath { get; set; }
	int SortIndex { get; set; }
	/// <summary>In Havana.</summary>
	string StreamingInstallGroup { get; set; }
	/// <summary>In Havana.</summary>
	string StreamingInstallGroupAlt { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Warrants { get; set; }
}
