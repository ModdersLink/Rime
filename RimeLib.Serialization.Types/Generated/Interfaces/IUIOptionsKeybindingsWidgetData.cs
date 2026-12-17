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

/// <summary>UIOptionsKeybindingsWidgetData, in Havana, Warsaw.</summary>
public interface IUIOptionsKeybindingsWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	string ActivationString { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AutoScrollSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIOptionTableColumn> Columns { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> HeaderFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> HeaderFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor HeaderFontColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HeaderHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> Headers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> RowButtonStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RowHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollBarMargin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementScrollbarStyle> ScrollBarStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollBarWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TabName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIOptionKeyBindingsType> Types { get; set; }
}
