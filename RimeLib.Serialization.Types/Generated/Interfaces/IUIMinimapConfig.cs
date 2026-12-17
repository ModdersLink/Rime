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

/// <summary>UIMinimapConfig, in Venice.</summary>
public interface IUIMinimapConfig : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float CameraInterpolationTime { get; set; }
	/// <summary>In Venice.</summary>
	float CameraPanSensitivity { get; set; }
	/// <summary>In Venice.</summary>
	float CombatAreaCameraDelay { get; set; }
	/// <summary>In Venice.</summary>
	float CombatAreaFadeSpeed { get; set; }
	/// <summary>In Venice.</summary>
	bool DisableDefaultState { get; set; }
	/// <summary>In Venice.</summary>
	float MaxVelocity { get; set; }
	/// <summary>In Venice.</summary>
	float MinVelocity { get; set; }
	/// <summary>In Venice.</summary>
	float VelocityModifier { get; set; }
	/// <summary>In Venice.</summary>
	List<IUIMinimapZoomConfig> ZoomStates { get; set; }
}
