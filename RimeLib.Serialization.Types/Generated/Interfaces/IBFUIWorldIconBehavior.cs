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

/// <summary>BFUIWorldIconBehavior, in Havana, Warsaw.</summary>
public interface IBFUIWorldIconBehavior : IUIWorldIconBehavior
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIWorldZoneDistanceConfiguration CustomZoneDistanceConfig { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIWorldIconFadeConfiguration DistanceFadeConfig { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> HeightIndicator { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIWorldIconFadeConfiguration IconFadeConfig { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIWorldIconFadeConfiguration LabelFadeConfig { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LowestScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool MagneticToMinimap { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool MagneticToScreen { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIWorldIconFadeConfiguration ProgressFadeConfig { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScaleDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ScaleOrderIcon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIWorldZoneType ScaleZone { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseCustomZoneDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool VisibleBehind { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool VisibleOnDeploy { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool VisibleOnMinimap { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool VisibleOnScreen { get; set; }
}
