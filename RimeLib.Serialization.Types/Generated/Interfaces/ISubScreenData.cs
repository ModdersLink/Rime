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

/// <summary>SubScreenData, in Venice.</summary>
public interface ISubScreenData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float IconSize { get; set; }
	/// <summary>In Venice.</summary>
	float ProjectionAngleX { get; set; }
	/// <summary>In Venice.</summary>
	float ProjectionAngleY { get; set; }
	/// <summary>In Venice.</summary>
	float ProjectionAngleZ { get; set; }
	/// <summary>In Venice.</summary>
	float RenderTargetApectRatio { get; set; }
	/// <summary>In Venice.</summary>
	int RenderTargetIndex { get; set; }
	/// <summary>In Venice.</summary>
	float ScaleIconSizeByDepthStrength { get; set; }
	/// <summary>In Venice.</summary>
	Vec3 ScreenPosition { get; set; }
	/// <summary>In Venice.</summary>
	float ScreenSize { get; set; }
	/// <summary>In Venice.</summary>
	bool UseRenderTarget { get; set; }
}
