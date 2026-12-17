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

/// <summary>AimAssistNodeSnapPointComponentData, in Warsaw.</summary>
public interface IAimAssistNodeSnapPointComponentData : IGameComponentData
{
	/// <summary>In Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Warsaw.</summary>
	uint Priority { get; set; }
	/// <summary>In Warsaw.</summary>
	uint Priority_UnderReticle { get; set; }
	/// <summary>In Warsaw.</summary>
	float UnderReticleCapsuleLength { get; set; }
	/// <summary>In Warsaw.</summary>
	float UnderReticleSphereRadius { get; set; }
}
