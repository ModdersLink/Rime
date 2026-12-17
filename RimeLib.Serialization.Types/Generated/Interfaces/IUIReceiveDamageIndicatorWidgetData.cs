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

/// <summary>UIReceiveDamageIndicatorWidgetData, in Havana, Warsaw.</summary>
public interface IUIReceiveDamageIndicatorWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float DamageToOpacity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DisplayTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DisplayTimeFullAlpha { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Phase1Duration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Phase2Alpha { get; set; }
}
