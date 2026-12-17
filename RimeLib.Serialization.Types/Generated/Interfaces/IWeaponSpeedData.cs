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

/// <summary>WeaponSpeedData, in Venice, Warsaw.</summary>
public interface IWeaponSpeedData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	float DeploySpeed { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float UnDeploySpeed { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ZoomInSpeed { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ZoomOutSpeed { get; set; }
}
