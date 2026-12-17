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

/// <summary>AIAimingConstraintsData, in Havana, Venice, Warsaw.</summary>
public interface IAIAimingConstraintsData : IDataContainer
{
	/// <summary>In Venice.</summary>
	float MaxPitch { get; set; }
	/// <summary>In Venice.</summary>
	float MaxYaw { get; set; }
	/// <summary>In Venice.</summary>
	float MinPitch { get; set; }
	/// <summary>In Venice.</summary>
	float MinYaw { get; set; }
}
