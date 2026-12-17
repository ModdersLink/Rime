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

/// <summary>BreakInComponentData, in Havana.</summary>
public interface IBreakInComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	Vec3 InteractionOffset { get; set; }
	/// <summary>In Havana.</summary>
	float LockDelay { get; set; }
	/// <summary>In Havana.</summary>
	bool Locked { get; set; }
	/// <summary>In Havana.</summary>
	bool LockingAllowed { get; set; }
}
