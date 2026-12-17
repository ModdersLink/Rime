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

/// <summary>UISpectatorPlayerBarWidgetData, in Havana, Warsaw.</summary>
public interface IUISpectatorPlayerBarWidgetData : IUISpectatorWidgetData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> HighlightFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> HighlightFontStyle { get; set; }
}
