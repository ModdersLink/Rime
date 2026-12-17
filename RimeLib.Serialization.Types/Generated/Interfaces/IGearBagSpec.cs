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

/// <summary>GearBagSpec, in Venice.</summary>
public interface IGearBagSpec : IAsset
{
	/// <summary>In Venice.</summary>
	RefArray<IGearBagSpec> ChildSpecs { get; set; }
	/// <summary>In Venice.</summary>
	uint GadgetSlots { get; set; }
	/// <summary>In Venice.</summary>
	uint MaxGadgetsPerSlot { get; set; }
	/// <summary>In Venice.</summary>
	uint MaxPrimaryWeapons { get; set; }
	/// <summary>In Venice.</summary>
	uint MaxSecondaryWeapons { get; set; }
	/// <summary>In Venice.</summary>
	uint MaxSidearms { get; set; }
}
