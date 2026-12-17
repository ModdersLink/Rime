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

/// <summary>CharacterPoseConstraintsData, in Venice, Warsaw.</summary>
public interface ICharacterPoseConstraintsData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	bool CrouchPose { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PronePose { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StandPose { get; set; }
}
