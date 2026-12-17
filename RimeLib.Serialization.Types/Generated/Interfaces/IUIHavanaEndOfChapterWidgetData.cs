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

/// <summary>UIHavanaEndOfChapterWidgetData, in Havana.</summary>
public interface IUIHavanaEndOfChapterWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	string NextEpisodeCountdownNowSID { get; set; }
	/// <summary>In Havana.</summary>
	string NextEpisodeCountdownOneSecondSID { get; set; }
	/// <summary>In Havana.</summary>
	string NextEpisodeCountdownSecondsSID { get; set; }
	/// <summary>In Havana.</summary>
	string NextEpisodeInstallingSID { get; set; }
	/// <summary>In Havana.</summary>
	float ScreenDisplayTime { get; set; }
}
