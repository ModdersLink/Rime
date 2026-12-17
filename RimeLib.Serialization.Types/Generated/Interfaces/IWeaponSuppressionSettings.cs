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

/// <summary>WeaponSuppressionSettings, in Havana, Warsaw.</summary>
public interface IWeaponSuppressionSettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float ContinuousSuppressionTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SuppressionAreaSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SuppressionValue { get; set; }
}
