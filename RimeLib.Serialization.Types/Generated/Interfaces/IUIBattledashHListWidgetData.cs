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

/// <summary>UIBattledashHListWidgetData, in Warsaw.</summary>
public interface IUIBattledashHListWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	float BlinkFrequency { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> ElementWidget { get; set; }
	/// <summary>In Warsaw.</summary>
	float FlashTime { get; set; }
	/// <summary>In Warsaw.</summary>
	UIBattlelogDataSource ListDataSource { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IUIBattledashHorisontalListData> ListItems { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinAlpha { get; set; }
	/// <summary>In Warsaw.</summary>
	float Padding { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> StepperEmptyFill { get; set; }
	/// <summary>In Warsaw.</summary>
	string WidgetIdentifier { get; set; }
}
