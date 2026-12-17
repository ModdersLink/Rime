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

/// <summary>EmitterExclusionVolumeBoundingSphereSoA, in Havana, Warsaw.</summary>
public interface IEmitterExclusionVolumeBoundingSphereSoA : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 PosX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 PosY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 PosZ { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 RadiusSqr { get; set; }
}
