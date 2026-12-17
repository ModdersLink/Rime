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

/// <summary>ProceduralAwareness2TargetQueryComponentData, in Havana.</summary>
public interface IProceduralAwareness2TargetQueryComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	IProceduralAwareness2TargetQueryComponentBinding Binding { get; set; }
	/// <summary>In Havana.</summary>
	List<uint> FilterHash { get; set; }
}
