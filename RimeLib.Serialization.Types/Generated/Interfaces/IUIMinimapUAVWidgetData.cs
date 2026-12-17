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

/// <summary>UIMinimapUAVWidgetData, in Havana, Warsaw.</summary>
public interface IUIMinimapUAVWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 ArrowSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ArrowTextue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor BackgroundColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ColorScanlineSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ColorScanlineTextureId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ColorScanlineUVWrap { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ColorScanlineVertical { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EnemyColorScanlineAlpha { get; set; }
	/// <summary>In Havana.</summary>
	IUIDDOSFeedback EnemyDDOSFeedback { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> EnemyJamStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUILogicBombFeedback EnemyLogicBombFeedback { get; set; }
	/// <summary>In Havana.</summary>
	List<IUIPingCircle> EnemyPingCircles { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> EnemyPingLifetimeStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> EnemyScanStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EnemyScanlineAlpha { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 Expand { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FriendlyColorScanlineAlpha { get; set; }
	/// <summary>In Havana.</summary>
	IUIDDOSFeedback FriendlyDDOSFeedback { get; set; }
	/// <summary>In Havana.</summary>
	List<IUIHotspotCircle> FriendlyHotspotCircles { get; set; }
	/// <summary>In Havana.</summary>
	List<IUIHotspotCrosshair> FriendlyHotspotCrosshairs { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> FriendlyHotspotLifetimeStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> FriendlyInfantryScanStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> FriendlyJamStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUILogicBombFeedback FriendlyLogicBombFeedback { get; set; }
	/// <summary>In Havana.</summary>
	List<IUIPingCircle> FriendlyPingCircles { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> FriendlyPingLifetimeStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> FriendlyRadarScanStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> FriendlyScanStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FriendlyScanlineAlpha { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> FriendlyVehicleScanStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanlineSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ScanlineTextureId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanlineUVWrap { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ScanlineVertical { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ShapeId { get; set; }
	/// <summary>In Havana.</summary>
	IUITraceFeedback TraceFeedback { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIVisualWidgetType VisualWidgetType { get; set; }
}
