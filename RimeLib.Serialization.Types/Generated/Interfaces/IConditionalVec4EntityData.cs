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

/// <summary>ConditionalVec4EntityData, in Havana.</summary>
public interface IConditionalVec4EntityData : IConditionalStateEntityData
{
	/// <summary>In Havana.</summary>
	Vec4 ValueIfFalse { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 ValueIfTrue { get; set; }
}
