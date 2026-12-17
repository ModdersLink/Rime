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

/// <summary>MovieTrackKeyframe, in Warsaw.</summary>
public interface IMovieTrackKeyframe : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	float Length { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IMovieTextureAsset> Movie { get; set; }
	/// <summary>In Warsaw.</summary>
	float Time { get; set; }
}
