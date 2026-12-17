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

/// <summary>UIHavanaMinimapVisualWidgetData, in Havana.</summary>
public interface IUIHavanaMinimapVisualWidgetData : IUIMinimapVisualWidgetData
{
	/// <summary>In Havana.</summary>
	IUIElementColor HostageAreaColor { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor HostageLineColor { get; set; }
	/// <summary>In Havana.</summary>
	float HotwireAreaAlpha { get; set; }
	/// <summary>In Havana.</summary>
	bool RenderHostageArea { get; set; }
	/// <summary>In Havana.</summary>
	bool RenderHotwireArea { get; set; }
	/// <summary>In Havana.</summary>
	bool RenderScriptableAreas { get; set; }
}
