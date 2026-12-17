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

/// <summary>HavanaBoundingBoxComponentData, in Havana.</summary>
public interface IHavanaBoundingBoxComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	Vec3 MaxBounds { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 MinBounds { get; set; }
}
