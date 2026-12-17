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

/// <summary>UISpectatorTableTopScreenData, in Havana, Warsaw.</summary>
public interface IUISpectatorTableTopScreenData : IBFUICppScreenData
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIMapWidgetHelperData MapWidgetHelperData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor SelectedObjectBackgroundColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> SelectedObjectFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 SelectedObjectTextOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 SelectedObjectTextPadding { get; set; }
	/// <summary>In Havana.</summary>
	float ZoomTickEventStep { get; set; }
}
