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

/// <summary>UIPremiumGlowWidgetData, in Warsaw.</summary>
public interface IUIPremiumGlowWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	float DefaultFrameRate { get; set; }
	/// <summary>In Warsaw.</summary>
	float FadeInTime { get; set; }
	/// <summary>In Warsaw.</summary>
	RefArray<IUIAnimatedTextureAsset> GlowTextures { get; set; }
}
