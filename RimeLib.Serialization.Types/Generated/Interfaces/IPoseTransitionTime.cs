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

/// <summary>PoseTransitionTime, in Havana, Venice, Warsaw.</summary>
public interface IPoseTransitionTime : IEbxSerializable
{
	CharacterPoseType ToPose { get; set; }
	float TransitionTime { get; set; }
}
