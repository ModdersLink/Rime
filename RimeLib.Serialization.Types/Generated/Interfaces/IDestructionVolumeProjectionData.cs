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

/// <summary>DestructionVolumeProjectionData, in Venice.</summary>
public interface IDestructionVolumeProjectionData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	Vec3 Normal { get; set; }
	/// <summary>In Venice.</summary>
	float TangentAngle { get; set; }
}
