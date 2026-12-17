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

/// <summary>AnimationConfigurationShootModuleData, in Venice, Warsaw.</summary>
public interface IAnimationConfigurationShootModuleData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	float KickbackFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	float KickbackSpeedFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ZoomedKickbackFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	float ZoomedKickbackSpeedFactor { get; set; }
}
