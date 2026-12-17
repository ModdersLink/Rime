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

/// <summary>TextureCompressSettings, in Venice, Warsaw.</summary>
public interface ITextureCompressSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	float DebugDrawAlphaOverlayScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DebugDrawEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TextureCompressJobPoolSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	TextureCompressQualityMode ViewMode { get; set; }
}
