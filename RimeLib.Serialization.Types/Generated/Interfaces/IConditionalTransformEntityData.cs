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

/// <summary>ConditionalTransformEntityData, in Havana.</summary>
public interface IConditionalTransformEntityData : IConditionalStateEntityData
{
	/// <summary>In Havana.</summary>
	LinearTransform ValueIfFalse { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform ValueIfTrue { get; set; }
}
