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

/// <summary>ClothStatesSetup, in Warsaw.</summary>
public interface IClothStatesSetup : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint EmptyState { get; set; }
	/// <summary>In Warsaw.</summary>
	List<uint> States { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IClothStateSetupTransitionLookup> StatesTransitionLookups { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IClothStateSetupTransition> StatesTransitions { get; set; }
}
