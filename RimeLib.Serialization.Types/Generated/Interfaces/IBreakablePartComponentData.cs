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

/// <summary>BreakablePartComponentData, in Havana, Venice, Warsaw.</summary>
public interface IBreakablePartComponentData : IDestructionPartComponentData
{
	bool Collapsable { get; set; }
	bool DestroyNearbyStaticEntities { get; set; }
	uint HealthPercentage { get; set; }
}
