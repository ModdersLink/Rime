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

/// <summary>SupportedShootingCommonData, in Havana, Venice, Warsaw.</summary>
public interface ISupportedShootingCommonData : IAsset
{
	IAimingConstraintsData AimingConstraints { get; set; }
	ISupportedShootingBinding Binding { get; set; }
	ISupportedShootingProximityChecking Crouch { get; set; }
	ISupportedShootingProximityChecking Stand { get; set; }
}
