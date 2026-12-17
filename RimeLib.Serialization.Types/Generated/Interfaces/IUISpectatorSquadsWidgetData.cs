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

/// <summary>UISpectatorSquadsWidgetData, in Havana, Warsaw.</summary>
public interface IUISpectatorSquadsWidgetData : IUISpectatorWidgetData
{
	/// <summary>In Havana, Warsaw.</summary>
	float AnimTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor DisabledKitIconColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> DisabledPlayerFontStyle { get; set; }
	/// <summary>In Havana.</summary>
	UISpectatorSquadPlayerStyle LeftSquadBoxPlayerStyle { get; set; }
	/// <summary>In Havana.</summary>
	float PlayerObjectiveIconMargin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PlayerSpacingY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> PlayerTemplate { get; set; }
	/// <summary>In Havana.</summary>
	UISpectatorSquadPlayerStyle RightSquadBoxPlayerStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SquadNarrowWidth { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SquadScrollBarStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SquadSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SquadTeamSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> SquadTemplate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SquadboxExtensionUsesTeamColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SquadboxHeaderUsesTeamColor { get; set; }
}
