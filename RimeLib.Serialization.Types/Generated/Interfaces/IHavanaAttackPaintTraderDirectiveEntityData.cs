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

/// <summary>HavanaAttackPaintTraderDirectiveEntityData, in Havana.</summary>
public interface IHavanaAttackPaintTraderDirectiveEntityData : IHavanaAttackAligningDirectiveEntityData
{
	/// <summary>In Havana.</summary>
	float AttackLength { get; set; }
	/// <summary>In Havana.</summary>
	float AttackSpeed { get; set; }
	/// <summary>In Havana.</summary>
	PaintTraderType AttackType { get; set; }
	/// <summary>In Havana.</summary>
	float TimeBetweenAttacks { get; set; }
}
