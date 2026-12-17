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

/// <summary>WidgetMovieData, in Warsaw.</summary>
public interface IWidgetMovieData : IAsset
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IMovieTextureAsset> Video { get; set; }
}
