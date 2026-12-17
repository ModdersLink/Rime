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

/// <summary>VisionModifier, in Havana, Warsaw.</summary>
public interface IVisionModifier : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AlwaysSeeHuman { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFlashlightModifier> FlashlightModifier { get; set; }
	/// <summary>In Havana.</summary>
	float SensingAllowedHeightDifferenceWhenInCloseSensing { get; set; }
	/// <summary>In Havana.</summary>
	float SensingCloseSensingDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingConeAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingConeAngleAbove { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingConeAngleBelow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingConeAngleWhenAlerted { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingConeRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingConeRangeWhenAlerted { get; set; }
}
