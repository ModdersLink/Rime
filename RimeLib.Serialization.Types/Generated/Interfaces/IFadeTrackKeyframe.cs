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

/// <summary>FadeTrackKeyframe, in Havana, Warsaw.</summary>
public interface IFadeTrackKeyframe : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	FadeTrackKeyframeType FadeType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Length { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Time { get; set; }
}
