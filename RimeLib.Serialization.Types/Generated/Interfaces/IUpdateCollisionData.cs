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

/// <summary>UpdateCollisionData, in Havana, Warsaw.</summary>
public interface IUpdateCollisionData : IProcessorData
{
	/// <summary>In Havana.</summary>
	bool EnableForMP { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	EmitterCollisionMethod Method { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	EmitterCollisionPriority Priority { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Randomness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ReflectionBias { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RestSpeedThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Restitution { get; set; }
}
