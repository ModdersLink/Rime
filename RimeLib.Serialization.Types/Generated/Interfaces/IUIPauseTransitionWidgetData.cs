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

/// <summary>UIPauseTransitionWidgetData, in Havana, Warsaw.</summary>
public interface IUIPauseTransitionWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float BlueShiftPower { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistortOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistortPower { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float GreenShiftPower { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RedShiftPower { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShiftOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TransitionLength { get; set; }
}
