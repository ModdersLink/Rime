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

/// <summary>ConditionalUIntEntityData, in Havana.</summary>
public interface IConditionalUIntEntityData : IConditionalStateEntityData
{
	/// <summary>In Havana.</summary>
	uint ValueIfFalse { get; set; }
	/// <summary>In Havana.</summary>
	uint ValueIfTrue { get; set; }
}
