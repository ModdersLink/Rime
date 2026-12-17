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

/// <summary>BlockSpottingComponentData, in Havana, Warsaw.</summary>
public interface IBlockSpottingComponentData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBlockSpottingEntityData> BlockSpottingEntity { get; set; }
	/// <summary>In Havana.</summary>
	bool BlockSpottingEntityManagesItsOwnLifeTime { get; set; }
}
