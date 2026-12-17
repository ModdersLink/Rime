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

/// <summary>GameObjectData, in Havana, Venice, Warsaw.</summary>
public interface IGameObjectData : IGameDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	uint Flags { get; set; }
	/// <summary>In Venice.</summary>
	ushort IndexInBlueprint { get; set; }
	/// <summary>In Venice.</summary>
	sbyte IsEventConnectionTarget { get; set; }
	/// <summary>In Venice.</summary>
	sbyte IsPropertyConnectionTarget { get; set; }
}
