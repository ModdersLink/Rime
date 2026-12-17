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

/// <summary>UICustomizeSlotsWidgetData, in Warsaw.</summary>
public interface IUICustomizeSlotsWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	bool HasFocus { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> NormalSlotTemplate { get; set; }
	/// <summary>In Warsaw.</summary>
	int SelectedSlot { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> SelectedSlotTemplate { get; set; }
	/// <summary>In Warsaw.</summary>
	int SelectedState { get; set; }
	/// <summary>In Warsaw.</summary>
	int SelectedTab { get; set; }
	/// <summary>In Warsaw.</summary>
	float SlotSpacing { get; set; }
}
