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

/// <summary>HavanaSupportedShootingComponentData, in Havana.</summary>
public interface IHavanaSupportedShootingComponentData : ISupportedShootingComponentData, IGameComponentData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ConstraintData { get; set; }
}
