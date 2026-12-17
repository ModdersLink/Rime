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

/// <summary>AntDrivenComponentData, in Venice, Warsaw.</summary>
public interface IAntDrivenComponentData : IComponentData
{
	/// <summary>In Venice.</summary>
	IAnimationDrivenBinding CharacterGameState { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ResetControllerTreeOnTeleport { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ZeroTrajectoryVelocityOnTeleport { get; set; }
}
