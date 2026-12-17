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

/// <summary>UIServerBrowserFiltersWidgetData, in Havana, Warsaw.</summary>
public interface IUIServerBrowserFiltersWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	List<ICellTemplateData> CellTemplates { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementScrollbarStyle> ScrollBarStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollbarMargin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollbarWidth { get; set; }
}
