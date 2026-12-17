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

/// <summary>UIHavanaCustomizeClassSelectionWidgetData, in Havana.</summary>
public interface IUIHavanaCustomizeClassSelectionWidgetData : IUIHavanaCustomizeSlotsSubWidgetData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TemplateNameInactiveStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TemplateNameSelectedStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TemplateNameStyle { get; set; }
}
