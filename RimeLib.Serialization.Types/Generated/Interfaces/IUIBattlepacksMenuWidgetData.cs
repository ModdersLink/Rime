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

/// <summary>UIBattlepacksMenuWidgetData, in Havana, Warsaw.</summary>
public interface IUIBattlepacksMenuWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> BattlepackStepperCellTemplate { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIElementColor LabelColor { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIElementColor LabelSelectedColor { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> LabelSelectedFill { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SelectedStyleMyPacks { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SelectedStyleStore { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SelectedStyleUpcoming { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> StepperBackgroundNormalFill { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> StepperBackgroundSelectedFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> StepperEmptyFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> StepperOpenButtonStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> StoreStepperCellTemplate { get; set; }
}
