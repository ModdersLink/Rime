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

/// <summary>MovementComponentData, in Havana, Venice, Warsaw.</summary>
public interface IMovementComponentData : IComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool ClientSidePhysicsControlled { get; set; }
	IMovementComponentBinding MovementBinding { get; set; }
}
