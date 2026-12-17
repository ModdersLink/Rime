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

/// <summary>OverlayComponentData, in Havana.</summary>
public interface IOverlayComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> OutOverlayEffectBlueprint { get; set; }
}
