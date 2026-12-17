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

/// <summary>AnimationSignalEntityData, in Havana, Venice, Warsaw.</summary>
public interface IAnimationSignalEntityData : IEntityData
{
	/// <summary>In Havana.</summary>
	bool ApplyToSpecificPlayer { get; set; }
	bool Continuous { get; set; }
	IAntRef FloatGameState { get; set; }
	IAntRef IntGameState { get; set; }
	/// <summary>In Venice.</summary>
	Realm Realm { get; set; }
	bool Reset { get; set; }
	IAntRef Signal { get; set; }
	float ValueFloat { get; set; }
	int ValueInt { get; set; }
}
