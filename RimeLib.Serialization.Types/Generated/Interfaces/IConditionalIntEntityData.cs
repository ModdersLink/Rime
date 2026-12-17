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

/// <summary>ConditionalIntEntityData, in Havana.</summary>
public interface IConditionalIntEntityData : IConditionalStateEntityData
{
	/// <summary>In Havana.</summary>
	int ValueIfFalse { get; set; }
	/// <summary>In Havana.</summary>
	int ValueIfTrue { get; set; }
}
