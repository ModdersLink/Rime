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

/// <summary>SoldierHeadCollisionPoseData, in Venice, Warsaw.</summary>
public interface ISoldierHeadCollisionPoseData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 IdleOffset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 MovingForwardOffset { get; set; }
}
