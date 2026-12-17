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

/// <summary>HavanaTeleportAreaEntityData, in Havana.</summary>
public interface IHavanaTeleportAreaEntityData : ITeleportAreaEntityData
{
	/// <summary>In Havana.</summary>
	bool MoveCarriablesOut { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform MoveOutTransform { get; set; }
}
