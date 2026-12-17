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

/// <summary>UINotificationMessageWidgetData, in Havana, Warsaw.</summary>
public interface IUINotificationMessageWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float FadeDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MessageDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MessageMinDuration { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 YellMessageColor { get; set; }
}
