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

/// <summary>OverrideVideoData, in Warsaw.</summary>
public interface IOverrideVideoData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	GamePlatform Platform { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IMovieTextureAsset> Video { get; set; }
}
