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

/// <summary>LocalWindForceSphereComponentData, in Havana, Warsaw.</summary>
public interface ILocalWindForceSphereComponentData : ILocalWindForceComponentBaseData
{
	/// <summary>In Havana.</summary>
	float KillInnerRadius { get; set; }
	/// <summary>In Havana.</summary>
	float KillOuterRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Radius { get; set; }
}
