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

/// <summary>UIDeployScreenData, in Havana, Warsaw.</summary>
public interface IUIDeployScreenData : IBFUICppScreenData
{
	/// <summary>In Havana.</summary>
	bool ButtonBarShowDeploy { get; set; }
	/// <summary>In Havana.</summary>
	bool ButtonBarShowSetup { get; set; }
	/// <summary>In Havana.</summary>
	int ButtonBarSortOrderDeploy { get; set; }
	/// <summary>In Havana.</summary>
	int ButtonBarSortOrderRandomDeploy { get; set; }
	/// <summary>In Havana.</summary>
	int ButtonBarSortOrderSelectSpawn { get; set; }
	/// <summary>In Havana.</summary>
	int ButtonBarSortOrderSelectSquadSpawn { get; set; }
	/// <summary>In Havana.</summary>
	int ButtonBarSortOrderSelectVehicle { get; set; }
	/// <summary>In Havana.</summary>
	int ButtonBarSortOrderSelectVehicleBack { get; set; }
	/// <summary>In Havana.</summary>
	int ButtonBarSortOrderSetup { get; set; }
	/// <summary>In Havana.</summary>
	int ButtonBarSortOrderZoom { get; set; }
	/// <summary>In Havana.</summary>
	bool EnableHoverStates { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 MapFocusMargins { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	double ShowDamagedPlayerWarningDuring { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor SpawnPointHoverColor { get; set; }
	/// <summary>In Havana.</summary>
	bool UseNewInputScheme { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor VehicleGridHoverColor { get; set; }
	/// <summary>In Havana.</summary>
	string VehicleGridHoveredTextureName { get; set; }
	/// <summary>In Havana.</summary>
	float VehicleGridSelectedTextBoxSolidAlpha { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> VehicleNameFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIVisualWidgetType VisualWidgetType { get; set; }
}
