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

/// <summary>LandingFlapData, in Venice, Warsaw.</summary>
public interface ILandingFlapData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	float ActivationHeight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ActivationVelocity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HeightTolerance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float VelocityTolerance { get; set; }
}
