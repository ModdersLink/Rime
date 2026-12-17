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

/// <summary>AnimatedPoseTransition, in Warsaw.</summary>
public interface IAnimatedPoseTransition : IPoseTransitionBase
{
	/// <summary>In Warsaw.</summary>
	float AnimationBlendInTime { get; set; }
	/// <summary>In Warsaw.</summary>
	IAntRef TransitionAnimation { get; set; }
	/// <summary>In Warsaw.</summary>
	float TransitionAnimationDuration { get; set; }
}
