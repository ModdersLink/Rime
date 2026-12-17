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

/// <summary>SphereCollisionData, in Havana, Venice, Warsaw.</summary>
public interface ISphereCollisionData : IEbxSerializable
{
	float CounterNormalBrakeForceMod { get; set; }
	bool Enabled { get; set; }
	float ExtraRadius { get; set; }
}
