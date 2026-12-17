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

/// <summary>ShootingData, in Havana, Warsaw.</summary>
public interface IShootingData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float KeepFiringAtAITime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float KeepFiringAtPlayerTime { get; set; }
}
