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

/// <summary>ArtilleryDispersionData, in Warsaw.</summary>
public interface IArtilleryDispersionData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	float DecreasePerSecond { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DispersionActive { get; set; }
	/// <summary>In Warsaw.</summary>
	float DispersionAimMove { get; set; }
	/// <summary>In Warsaw.</summary>
	float DispersionAimMoveThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float DispersionDeployment { get; set; }
	/// <summary>In Warsaw.</summary>
	float DispersionFiring { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxDispersion { get; set; }
}
