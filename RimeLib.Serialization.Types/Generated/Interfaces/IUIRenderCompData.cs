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

/// <summary>UIRenderCompData, in Venice.</summary>
public interface IUIRenderCompData : IUIComponentData
{
	/// <summary>In Venice.</summary>
	float AlphaAnimationSpeed { get; set; }
	/// <summary>In Venice.</summary>
	float AlphaMax { get; set; }
	/// <summary>In Venice.</summary>
	float AlphaMin { get; set; }
	/// <summary>In Venice.</summary>
	float AlphaOffset { get; set; }
	/// <summary>In Venice.</summary>
	Vec4 BackgroundRect0 { get; set; }
	/// <summary>In Venice.</summary>
	Vec4 BackgroundRect1 { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ITextureAsset> BgTexture1 { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ITextureAsset> BgTexture2 { get; set; }
}
