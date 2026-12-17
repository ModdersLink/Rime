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

/// <summary>UIAvailableSquadsWidgetData, in Havana, Warsaw.</summary>
public interface IUIAvailableSquadsWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	uint CellSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint DeathsCellWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> Font { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> FontLocalSquad { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint KillsCellWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> ListBackgroundFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint RowHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScoreCellWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollbarMargin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollbarWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> SelectedRowFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> SelectedRowFillNoFocus { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> SelectedRowFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> SelectedRowFontLocalSquad { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> SelectedRowFontNoFocus { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> SelectedRowFontNoFocusLocalSquad { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor SelectedSquadDisabledColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SquadPlayersIconWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementTableStyle> TableStyle { get; set; }
}
