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

/// <summary>HavanaAttackAligningDirectiveEntityData, in Havana.</summary>
public interface IHavanaAttackAligningDirectiveEntityData : IHavanaAttackDirectiveEntityData
{
	/// <summary>In Havana.</summary>
	float AlignDistance { get; set; }
	/// <summary>In Havana.</summary>
	float AlignTargetOffset { get; set; }
	/// <summary>In Havana.</summary>
	float AlignedFromAheadDistance { get; set; }
	/// <summary>In Havana.</summary>
	float AlignedFromBehindDistance { get; set; }
	/// <summary>In Havana.</summary>
	float PresentingDistance { get; set; }
	/// <summary>In Havana.</summary>
	float PresentingDistanceMargin { get; set; }
	/// <summary>In Havana.</summary>
	float PresentingTime { get; set; }
}
