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

/// <summary>UIHavanaSkillMatchScoreboardWidgetData, in Havana.</summary>
public interface IUIHavanaSkillMatchScoreboardWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	uint CellSpacing { get; set; }
	/// <summary>In Havana.</summary>
	uint FloatPrecision { get; set; }
	/// <summary>In Havana.</summary>
	bool IsPremium { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LocalPlayerFill { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LocalPlayerFont { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LocalPlayerNumbersFont { get; set; }
	/// <summary>In Havana.</summary>
	ISkillMatchScoreboardColumnInfo NameColumnInfo { get; set; }
	/// <summary>In Havana.</summary>
	string NameHeaderText { get; set; }
	/// <summary>In Havana.</summary>
	ISkillMatchScoreboardColumnInfo NumberColumnInfo { get; set; }
	/// <summary>In Havana.</summary>
	string NumberHeaderText { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> NumbersFont { get; set; }
	/// <summary>In Havana.</summary>
	float PreScrollTime { get; set; }
	/// <summary>In Havana.</summary>
	uint RowsAroundSelf { get; set; }
	/// <summary>In Havana.</summary>
	float ScrollDA { get; set; }
	/// <summary>In Havana.</summary>
	float ScrollDB { get; set; }
	/// <summary>In Havana.</summary>
	float ScrollTime { get; set; }
	/// <summary>In Havana.</summary>
	uint ScrollbarMargin { get; set; }
	/// <summary>In Havana.</summary>
	uint ScrollbarWidth { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SelectedPlayerFill { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SelectedPlayerFont { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SelectedPlayerNumbersFont { get; set; }
	/// <summary>In Havana.</summary>
	ISkillMatchScoreboardColumnInfo SkillColumnInfo { get; set; }
	/// <summary>In Havana.</summary>
	string SkillHeaderText { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 SkillIconSize { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TableStyle { get; set; }
	/// <summary>In Havana.</summary>
	uint TotalRowsVisible { get; set; }
	/// <summary>In Havana.</summary>
	bool UseTextColorization { get; set; }
}
