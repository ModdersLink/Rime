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

/// <summary>ConditionalFloatEntityData, in Havana.</summary>
public interface IConditionalFloatEntityData : IConditionalStateEntityData
{
	/// <summary>In Havana.</summary>
	float ValueIfFalse { get; set; }
	/// <summary>In Havana.</summary>
	float ValueIfTrue { get; set; }
}
