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

/// <summary>UICommanderStatusWidgetData, in Havana, Warsaw.</summary>
public interface IUICommanderStatusWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> BackgroundFillData { get; set; }
	/// <summary>In Warsaw.</summary>
	float NameTextXOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	float VoipIconXOffset { get; set; }
}
