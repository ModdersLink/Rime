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

/// <summary>HavanaAttackBlockerDirectiveEntityData, in Havana.</summary>
public interface IHavanaAttackBlockerDirectiveEntityData : IHavanaAttackDirectiveEntityData
{
	/// <summary>In Havana.</summary>
	float MinSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float ReactionTime { get; set; }
	/// <summary>In Havana.</summary>
	float SpeedFraction { get; set; }
}
