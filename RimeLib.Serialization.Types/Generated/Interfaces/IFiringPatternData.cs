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

/// <summary>FiringPatternData, in Havana, Warsaw.</summary>
public interface IFiringPatternData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	int Delay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Id { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IntensityClass Intensity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ulong Pattern { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SingleShot { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	FiringWeaponClass WeaponClass { get; set; }
}
