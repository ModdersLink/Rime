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

/// <summary>AwarenessTargetInfo, in Havana, Warsaw.</summary>
public interface IAwarenessTargetInfo : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool MustBeInsideFrustum { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Priority { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TargetRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	AwarenessTargetType TargetType { get; set; }
}
