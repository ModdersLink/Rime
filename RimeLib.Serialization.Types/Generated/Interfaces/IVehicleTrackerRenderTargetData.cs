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

/// <summary>VehicleTrackerRenderTargetData, in Venice.</summary>
public interface IVehicleTrackerRenderTargetData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	Vec2 PositionOffset { get; set; }
	/// <summary>In Venice.</summary>
	float RenderTargetApectRatio { get; set; }
	/// <summary>In Venice.</summary>
	int RenderTargetIndex { get; set; }
	/// <summary>In Venice.</summary>
	float ScaleSize { get; set; }
	/// <summary>In Venice.</summary>
	bool UseRenderTarget { get; set; }
}
