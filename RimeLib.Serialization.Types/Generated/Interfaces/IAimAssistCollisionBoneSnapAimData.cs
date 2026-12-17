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

/// <summary>AimAssistCollisionBoneSnapAimData, in Havana, Warsaw.</summary>
public interface IAimAssistCollisionBoneSnapAimData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float Bounding_LengthScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Bounding_RadiusScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Point_LengthScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAimAssistCollisionBonePrioritiesData Point_Priorities { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAimAssistCollisionBonePrioritiesData Point_Priorities_BoneUnderReticle { get; set; }
}
