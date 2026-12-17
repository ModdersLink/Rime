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

/// <summary>AimAssistCollisionBoneData, in Havana, Warsaw.</summary>
public interface IAimAssistCollisionBoneData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float LengthScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAimAssistCollisionBoneSnapAimData SnapAim { get; set; }
}
