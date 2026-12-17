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

/// <summary>ConditionalVec3EntityData, in Havana.</summary>
public interface IConditionalVec3EntityData : IConditionalStateEntityData
{
	/// <summary>In Havana.</summary>
	Vec3 ValueIfFalse { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ValueIfTrue { get; set; }
}
