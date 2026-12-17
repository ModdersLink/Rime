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

/// <summary>VegetationEffectSlot, in Havana, Warsaw.</summary>
public interface IVegetationEffectSlot : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IEffectBlueprint> Effect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SizeMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SizeMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StrengthMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StrengthMin { get; set; }
}
