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

/// <summary>UIGunmasterScoreboardWidgetData, in Warsaw.</summary>
public interface IUIGunmasterScoreboardWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	uint CellSpacing { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> HeaderFill { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIScoreboardColumnStyle LevelColumnStyle { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFontStyle> LocalPlayerSquadNumbersFont { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIScoreboardColumnStyle NameColumnStyle { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIScoreboardColumnStyle NumberColumnStyle { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFontStyle> NumbersFont { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> ScoreColumnFill { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFontStyle> SelectedPlayerNumbersFont { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementTableStyle> TableStyle { get; set; }
	/// <summary>In Warsaw.</summary>
	float TeamNameLeftPadding { get; set; }
}
