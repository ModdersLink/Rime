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

/// <summary>CoverControlSettings, in Havana, Warsaw.</summary>
public interface ICoverControlSettings : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowSuppression { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> FiringTimes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> IdleTimes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SuppressionThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float TakeCoverWhenDamagedTime { get; set; }
}
