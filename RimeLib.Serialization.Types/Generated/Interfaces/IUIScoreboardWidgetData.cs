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

/// <summary>UIScoreboardWidgetData, in Havana, Warsaw.</summary>
public interface IUIScoreboardWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	uint CellSpacing { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DeadPlayerFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIScoreboardColumnStyle DeathsColumnStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EndOfRoundPreScrollTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EndOfRoundScrollDA { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EndOfRoundScrollDB { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EndOfRoundScrollTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> EnemyHeaderFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> FriendlyHeaderFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIScoreboardColumnStyle KillsColumnStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> LocalPlayerFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> LocalPlayerNumberFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> LocalPlayerSquadFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> LocalPlayerSquadNumbersFont { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LocalPlayerSquadRankNumbersFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIScoreboardColumnStyle NameColumnStyle { get; set; }
	/// <summary>In Havana.</summary>
	string NemesisIconName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIScoreboardColumnStyle NumberColumnStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> NumbersFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor PingColumnFontColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIScoreboardColumnStyle PingColumnStyle { get; set; }
	/// <summary>In Havana.</summary>
	float PlayerNameDetailImageMargin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIScoreboardColumnStyle RankColumnStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> RankNumbersFont { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 RankSuitIconSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> ScoreColumnFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIScoreboardColumnStyle ScoreColumnStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollbarMargin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollbarWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> SelectedPlayerFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> SelectedPlayerFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> SelectedPlayerNotSpectatableFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> SelectedPlayerNumbersFont { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SelectedPlayerRankNumbersFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> SpectatorHeaderFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementTableStyle> TableStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TeamNameLeftPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIScoreboardColumnStyle VoipColumnStyle { get; set; }
}
