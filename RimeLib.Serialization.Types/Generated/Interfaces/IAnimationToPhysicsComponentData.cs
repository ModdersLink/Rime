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

/// <summary>AnimationToPhysicsComponentData, in Havana.</summary>
public interface IAnimationToPhysicsComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	bool AutoDisable { get; set; }
	/// <summary>In Havana.</summary>
	bool AutoEnabled { get; set; }
	/// <summary>In Havana.</summary>
	float MinSpeed { get; set; }
}
