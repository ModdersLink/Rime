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

/// <summary>WeaponEntityData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponEntityData : ISpatialEntityData
{
	CtrRef<IGameAIWeaponData> AIData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ClientRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ClientRuntimeTransformationCount { get; set; }
	RefArray<IGameObjectData> Components { get; set; }
	CtrRef<IWeaponData> CustomWeaponType { get; set; }
	bool Enabled { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ServerRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ServerRuntimeTransformationCount { get; set; }
	WeaponClassEnum WeaponClass { get; set; }
	CtrRef<IWeaponFiringData> WeaponFiring { get; set; }
	List<IWeaponStateData> WeaponStates { get; set; }
}
