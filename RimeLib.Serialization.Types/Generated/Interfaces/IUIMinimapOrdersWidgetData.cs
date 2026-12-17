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

/// <summary>UIMinimapOrdersWidgetData, in Havana, Warsaw.</summary>
public interface IUIMinimapOrdersWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> AttackOrderSquadStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> AttackOrderStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> DefendOrderSquadStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> DefendOrderStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EndpointBuffer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 EndpointStickBorderBuffer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FullscreenMapMode { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> HotspotOrderStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> PendingOrderStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowAllSquadOrders { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartpointBuffer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 StartpointStickBorderBuffer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> UnselectedAttackOrderStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> UnselectedDefendOrderStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapLineStyle> UnselectedPendingOrderStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIVisualWidgetType VisualWidgetType { get; set; }
}
