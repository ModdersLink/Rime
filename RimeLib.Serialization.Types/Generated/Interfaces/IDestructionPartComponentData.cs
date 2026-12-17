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

/// <summary>DestructionPartComponentData, in Havana, Venice, Warsaw.</summary>
public interface IDestructionPartComponentData : IComponentData
{
	/// <summary>In Venice.</summary>
	DestructionConnectivityType ConnectivityType { get; set; }
	bool Fixed { get; set; }
	bool Fragile { get; set; }
	RefArray<IGameObjectData> Objects { get; set; }
	uint PartIndex { get; set; }
}
