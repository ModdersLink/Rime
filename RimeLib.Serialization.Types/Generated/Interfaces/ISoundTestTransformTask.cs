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

/// <summary>SoundTestTransformTask, in Venice, Warsaw.</summary>
public interface ISoundTestTransformTask : ISoundTestTaskSpec
{
	/// <summary>In Venice, Warsaw.</summary>
	SoundTestTransformBehavior Behavior { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 InitialPosition { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RelativeListener { get; set; }
}
