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

/// <summary>UIHavanaEoROverviewWidgetData, in Havana.</summary>
public interface IUIHavanaEoROverviewWidgetData : IUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	IUIElementColor GameModeLossColor { get; set; }
	/// <summary>In Havana.</summary>
	string GameModeTexture { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor GameModeWinColor { get; set; }
}
