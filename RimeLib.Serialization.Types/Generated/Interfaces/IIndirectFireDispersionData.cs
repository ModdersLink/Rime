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

/// <summary>IndirectFireDispersionData, in Havana, Warsaw.</summary>
public interface IIndirectFireDispersionData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float DecreasePerSecond { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DispersionAimMove { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DispersionAimMoveThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DispersionDeployment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DispersionFiring { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinAngle { get; set; }
}
