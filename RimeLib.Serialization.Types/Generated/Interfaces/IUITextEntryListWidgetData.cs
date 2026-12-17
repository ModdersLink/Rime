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

/// <summary>UITextEntryListWidgetData, in Havana, Warsaw.</summary>
public interface IUITextEntryListWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	List<string> Entries { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor EntryFontColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> EntryFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint EntryHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> EntryRowFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Header { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor HeaderFontColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> HeaderFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint HeaderHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> HeaderRowFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint RowSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollBarMargin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementScrollbarStyle> ScrollBarStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollBarWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIInputAction ScrollDownAction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScrollSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIInputAction ScrollUpAction { get; set; }
}
