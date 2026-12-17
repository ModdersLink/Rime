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

/// <summary>UIMPLoadingWidgetData, in Havana, Warsaw.</summary>
public interface IUIMPLoadingWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float BlueShiftEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BlueShiftStart { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BreakingNewsFont { get; set; }
	/// <summary>In Havana.</summary>
	float BreakingNewsHighAlpha { get; set; }
	/// <summary>In Havana.</summary>
	float BreakingNewsLowAlpha { get; set; }
	/// <summary>In Havana.</summary>
	float BreakingNewsScrollRate { get; set; }
	/// <summary>In Havana.</summary>
	float BreakingNewsTextSeparation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistortPowerMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistortPowerMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float GreenShiftEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float GreenShiftStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> IconLabelFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LoadHintUpdateFreq { get; set; }
	/// <summary>In Havana.</summary>
	string NextAssignmentLabel { get; set; }
	/// <summary>In Havana.</summary>
	string NextUnlockLabel { get; set; }
	/// <summary>In Havana.</summary>
	string PlayerRankLabel { get; set; }
	/// <summary>In Havana.</summary>
	string RSPExpansionPackLayerName { get; set; }
	/// <summary>In Havana.</summary>
	string RSPHeaderLayerName { get; set; }
	/// <summary>In Havana.</summary>
	string RSPPresetLayerName { get; set; }
	/// <summary>In Havana.</summary>
	string RSPRankingLayerName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RedShiftEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RedShiftStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanlineAlphaMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanlineAlphaMin { get; set; }
	/// <summary>In Havana.</summary>
	string ServerPresetCustom { get; set; }
	/// <summary>In Havana.</summary>
	string ServerPresetHardcore { get; set; }
	/// <summary>In Havana.</summary>
	string ServerPresetNormal { get; set; }
	/// <summary>In Havana.</summary>
	string ServerPresetPerformance { get; set; }
	/// <summary>In Havana.</summary>
	string ServerTickRateLayerName { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> StatsInfoFont { get; set; }
	/// <summary>In Havana.</summary>
	float StatsInfoScrollRate { get; set; }
	/// <summary>In Havana.</summary>
	float StatsInfoTextSeparation { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SubtitleFont { get; set; }
	/// <summary>In Havana.</summary>
	float SubtitleScrollRate { get; set; }
	/// <summary>In Havana.</summary>
	float SubtitleTextSeparation { get; set; }
	/// <summary>In Havana.</summary>
	string UnopenedBattlepackLabel { get; set; }
}
