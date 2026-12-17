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

/// <summary>TurretControlConstantData, in Venice.</summary>
public interface ITurretControlConstantData : IAsset
{
	/// <summary>In Venice.</summary>
	float FastLookSpeed { get; set; }
	/// <summary>In Venice.</summary>
	float NormalLookSpeed { get; set; }
	/// <summary>In Venice.</summary>
	float SearchLookSpeed { get; set; }
	/// <summary>In Venice.</summary>
	float SlowLookSpeed { get; set; }
}
