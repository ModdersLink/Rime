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

/// <summary>UICommanderSquadStatusWidgetData, in Havana, Warsaw.</summary>
public interface IUICommanderSquadStatusWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> PlayerFont { get; set; }
	/// <summary>In Havana.</summary>
	IPerkFeedback PromoteFeedback { get; set; }
	/// <summary>In Havana.</summary>
	float PromoteFeedbackDuration { get; set; }
	/// <summary>In Havana.</summary>
	IPerkFeedback RerouteFeedback { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int RowSpacing { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ScrollBarStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SelectedCellFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SquadBarHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SquadBarOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementStatbarStyle> SquadBarStyleSelected { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementStatbarStyle> SquadBarStyleUnselected { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> SquadIconBackgroundData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 SquadIconBackgroundSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> SquadIconMutinyBackgroundData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> SquadInfoBackgroundData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 SquadInfoBackgroundSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> SquadInfoMutinyBackgroundData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int SquadLeaderSpace { get; set; }
	/// <summary>In Havana.</summary>
	float SquadLeaderVOIPIconXOffset { get; set; }
	/// <summary>In Havana.</summary>
	float SquadLeaderVOIPIconYOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int SquadMemberSpace { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int TextPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor UnavailabilityColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> UnselectedCellFill { get; set; }
}
