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

/// <summary>DestructionControllerComponentData, in Havana, Venice, Warsaw.</summary>
public interface IDestructionControllerComponentData : IComponentData
{
	/// <summary>In Venice.</summary>
	bool AttachToNearbyObjects { get; set; }
	RefArray<IObjectBlueprint> DebrisClusters { get; set; }
}
