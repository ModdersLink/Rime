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

/// <summary>UITooltipQueueWidgetData, in Havana.</summary>
public interface IUITooltipQueueWidgetData : IUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	ITooltipQueueBackgroundInfo BackgroundInfo { get; set; }
	/// <summary>In Havana.</summary>
	List<ITooltipQueueDataSource> DataSources { get; set; }
	/// <summary>In Havana.</summary>
	float FadeDurationSec { get; set; }
	/// <summary>In Havana.</summary>
	ITooltipQueueIconInfo IconInfo { get; set; }
	/// <summary>In Havana.</summary>
	float SheenDurationSec { get; set; }
	/// <summary>In Havana.</summary>
	string SheenTextureId { get; set; }
	/// <summary>In Havana.</summary>
	ITooltipQueueTextInfo TextInfo { get; set; }
	/// <summary>In Havana.</summary>
	float VerticalOffset { get; set; }
}
