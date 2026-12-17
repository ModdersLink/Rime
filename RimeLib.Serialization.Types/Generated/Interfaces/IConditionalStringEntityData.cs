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

/// <summary>ConditionalStringEntityData, in Havana.</summary>
public interface IConditionalStringEntityData : IConditionalStateEntityData
{
	/// <summary>In Havana.</summary>
	string ValueIfFalse { get; set; }
	/// <summary>In Havana.</summary>
	string ValueIfTrue { get; set; }
}
