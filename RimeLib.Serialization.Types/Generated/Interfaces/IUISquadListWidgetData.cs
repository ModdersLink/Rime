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

/// <summary>UISquadListWidgetData, in Havana, Warsaw.</summary>
public interface IUISquadListWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float CommanderStatusOffsetX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CommanderStatusOffsetY { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIElementColor DeadColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DecorationLineLength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementLineStyle DecorationLineStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float KitIconOffsetX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> PlayerFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PlayerNameOffsetX { get; set; }
	/// <summary>In Havana.</summary>
	float RequestIconOffsetX { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 RequestIconSize { get; set; }
	/// <summary>In Havana.</summary>
	float RequestTextOffsetX { get; set; }
	/// <summary>In Havana.</summary>
	float RequestTextOffsetY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RowHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementLineStyle SelectionCrossLineStyle { get; set; }
	/// <summary>In Warsaw.</summary>
	string ShowPlayerRanksProfileOption { get; set; }
	/// <summary>In Warsaw.</summary>
	string ShowSquadMateRequestsProfileOption { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SquadBarOffsetX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SquadBarOffsetY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SquadLeaderIconOffsetX { get; set; }
	/// <summary>In Havana.</summary>
	float SquadNameOffsetX { get; set; }
	/// <summary>In Havana.</summary>
	float SquadNameOffsetY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor UnavailabilityColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VoipIconOffsetX { get; set; }
}
