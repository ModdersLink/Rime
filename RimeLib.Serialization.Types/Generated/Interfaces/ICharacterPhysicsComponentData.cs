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

/// <summary>CharacterPhysicsComponentData, in Venice, Warsaw.</summary>
public interface ICharacterPhysicsComponentData : IComponentData
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ICharacterPhysicsData> CharacterPhysics { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableCollisionOnSpawn { get; set; }
}
