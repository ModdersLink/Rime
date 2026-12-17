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

/// <summary>MovieTrackData, in Warsaw.</summary>
public interface IMovieTrackData : IGuideTrackData
{
	/// <summary>In Warsaw.</summary>
	RefArray<IMovieTrackKeyframe> Keyframes { get; set; }
}
