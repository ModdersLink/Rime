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

/// <summary>UIPassengerListWidgetData, in Havana, Warsaw.</summary>
public interface IUIPassengerListWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	bool AlignLeft { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AlignTop { get; set; }
	/// <summary>In Warsaw.</summary>
	float ClassOffsetX { get; set; }
	/// <summary>In Warsaw.</summary>
	float ExtraIconOffsetX { get; set; }
	/// <summary>In Warsaw.</summary>
	float IconsScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> PlayerFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PlayerNameOffsetX { get; set; }
	/// <summary>In Warsaw.</summary>
	float RankOffsetX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RoleIconOffsetX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RowHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	string ShowPlayerClassProfileOption { get; set; }
	/// <summary>In Warsaw.</summary>
	string ShowPlayerRanksProfileOption { get; set; }
	/// <summary>In Warsaw.</summary>
	string UseOpacitySettingProfileOption { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIDataSource VehicleDataSource { get; set; }
}
