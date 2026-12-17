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

/// <summary>UISpChapterIntrodutionWidgetData, in Warsaw.</summary>
public interface IUISpChapterIntrodutionWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> BackgroundFill { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec2 BackgroundMargin { get; set; }
}
