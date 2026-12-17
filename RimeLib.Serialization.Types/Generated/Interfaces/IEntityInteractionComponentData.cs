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

/// <summary>EntityInteractionComponentData, in Havana, Venice, Warsaw.</summary>
public interface IEntityInteractionComponentData : IComponentData
{
	/// <summary>In Venice.</summary>
	bool AllowInteractionWithSoldiers { get; set; }
	/// <summary>In Venice.</summary>
	IInteractionTypesData InteractWithTypes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IInteractionData> Interactions { get; set; }
	/// <summary>In Venice.</summary>
	float MaxAmmoCrateTimer { get; set; }
	/// <summary>In Venice.</summary>
	float MaxAmmoPickupTimer { get; set; }
	/// <summary>In Venice.</summary>
	float MaxLookAtAngle { get; set; }
	/// <summary>In Venice.</summary>
	bool OnlyAllowInteractionWithManDownSoldiers { get; set; }
	/// <summary>In Venice.</summary>
	float PickupRadius { get; set; }
	/// <summary>In Venice.</summary>
	EntryInputActionEnum SoldierInteractInputAction { get; set; }
	/// <summary>In Venice.</summary>
	float SoldierInteractRadius { get; set; }
}
