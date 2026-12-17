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

/// <summary>UIImmediateModeFontConfigurationAsset, in Warsaw.</summary>
public interface IUIImmediateModeFontConfigurationAsset : IAsset
{
	/// <summary>In Warsaw.</summary>
	bool AutoHinting { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IUIImmediateModeFontBundle> FontBundles { get; set; }
	/// <summary>In Warsaw.</summary>
	int FontDpi { get; set; }
	/// <summary>In Warsaw.</summary>
	int GlyphCachePadding { get; set; }
	/// <summary>In Warsaw.</summary>
	bool GlyphCachePremultipliedAlpha { get; set; }
	/// <summary>In Warsaw.</summary>
	int GlyphCacheSize { get; set; }
	/// <summary>In Warsaw.</summary>
	int GlyphCacheSizeLowEnd { get; set; }
	/// <summary>In Warsaw.</summary>
	float GlyphGeometryPadding { get; set; }
}
