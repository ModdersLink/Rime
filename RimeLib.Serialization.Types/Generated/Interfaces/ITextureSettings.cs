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

/// <summary>TextureSettings, in Venice, Warsaw.</summary>
public interface ITextureSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool LoadingEnabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RenderTexturesEnabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint SkipMipmapCount { get; set; }
}
