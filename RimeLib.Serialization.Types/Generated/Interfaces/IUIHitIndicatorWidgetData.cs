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

/// <summary>UIHitIndicatorWidgetData, in Havana, Warsaw.</summary>
public interface IUIHitIndicatorWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	float BaseShowTime { get; set; }
	/// <summary>In Havana.</summary>
	float DamageToSecondsFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IUIHitIndicatorIcon> HitIndicatorIcons { get; set; }
	/// <summary>In Havana.</summary>
	float MaxShowTime { get; set; }
	/// <summary>In Havana.</summary>
	float OffsetDuration { get; set; }
	/// <summary>In Havana.</summary>
	float StartOffset { get; set; }
	/// <summary>In Havana.</summary>
	float TimeBeforeFadeOut { get; set; }
}
