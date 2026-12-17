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

/// <summary>HackableComponentData, in Havana.</summary>
public interface IHackableComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	float HackDelay { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 InteractionOffset { get; set; }
	/// <summary>In Havana.</summary>
	TeamId Team { get; set; }
}
