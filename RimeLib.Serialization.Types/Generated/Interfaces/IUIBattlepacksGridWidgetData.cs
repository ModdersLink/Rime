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

/// <summary>UIBattlepacksGridWidgetData, in Havana.</summary>
public interface IUIBattlepacksGridWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	bool AdjustItemSpacing { get; set; }
	/// <summary>In Havana.</summary>
	bool AlwaysShowScrollbar { get; set; }
	/// <summary>In Havana.</summary>
	float AnimationSpeed { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 CellSize { get; set; }
	/// <summary>In Havana.</summary>
	int CellSpacing { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ScrollBarStyle { get; set; }
	/// <summary>In Havana.</summary>
	uint ScrollbarMarginBottom { get; set; }
	/// <summary>In Havana.</summary>
	uint ScrollbarMarginRight { get; set; }
	/// <summary>In Havana.</summary>
	uint ScrollbarMarginTop { get; set; }
	/// <summary>In Havana.</summary>
	uint ScrollbarWidth { get; set; }
}
