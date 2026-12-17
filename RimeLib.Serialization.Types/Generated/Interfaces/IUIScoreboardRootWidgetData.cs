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

/// <summary>UIScoreboardRootWidgetData, in Havana, Warsaw.</summary>
public interface IUIScoreboardRootWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	uint EndOfRoundOffset { get; set; }
	/// <summary>In Havana.</summary>
	string HighValueTargetIconName { get; set; }
	/// <summary>In Havana.</summary>
	float HighValueTargetIconScale { get; set; }
	/// <summary>In Havana.</summary>
	uint NumScoreboardsInRow { get; set; }
}
