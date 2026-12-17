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

/// <summary>VehicleLightingComponentData, in Warsaw.</summary>
public interface IVehicleLightingComponentData : IVisualEnvironmentComponentData
{
	/// <summary>In Warsaw.</summary>
	float BlendFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 BottomLight { get; set; }
	/// <summary>In Warsaw.</summary>
	float CameraUpRotation { get; set; }
	/// <summary>In Warsaw.</summary>
	float EndFadeDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	float EndFadeOutDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	bool FirstPersonEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool LockToCameraDirection { get; set; }
	/// <summary>In Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Warsaw.</summary>
	float StartFadeDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	float StartFadeOutDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 TopLight { get; set; }
	/// <summary>In Warsaw.</summary>
	float TopLightDirX { get; set; }
	/// <summary>In Warsaw.</summary>
	float TopLightDirY { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VehicleLightEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	VehicleLightingMode VehicleLightingMode { get; set; }
}
