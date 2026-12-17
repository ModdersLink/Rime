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

/// <summary>UIHavanaTableWidgetData, in Havana.</summary>
public interface IUIHavanaTableWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	float AutoScrollSpeed { get; set; }
	/// <summary>In Havana.</summary>
	uint CellSpacing { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawNavigationButtons { get; set; }
	/// <summary>In Havana.</summary>
	bool IsVertical { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ItemButtonStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ItemTemplate { get; set; }
	/// <summary>In Havana.</summary>
	float ItemsScrollbarHeight { get; set; }
	/// <summary>In Havana.</summary>
	float ItemsScrollbarMargin { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ItemsScrollbarStyle { get; set; }
	/// <summary>In Havana.</summary>
	float ItemsScrollbarWidth { get; set; }
	/// <summary>In Havana.</summary>
	float NavButtonSize { get; set; }
	/// <summary>In Havana.</summary>
	float NavPadding { get; set; }
	/// <summary>In Havana.</summary>
	float PCNavButtonSize { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PCTabButtonLeftStyle { get; set; }
	/// <summary>In Havana.</summary>
	string PCTabButtonLeftText { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PCTabButtonRightStyle { get; set; }
	/// <summary>In Havana.</summary>
	string PCTabButtonRightText { get; set; }
	/// <summary>In Havana.</summary>
	float SelectAnimationDuration { get; set; }
	/// <summary>In Havana.</summary>
	float TableBuffer { get; set; }
	/// <summary>In Havana.</summary>
	bool UseDPad { get; set; }
	/// <summary>In Havana.</summary>
	bool UseStick { get; set; }
	/// <summary>In Havana.</summary>
	bool UseTabButtons { get; set; }
}
