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

/// <summary>UIKitLoadoutSlotWidgetData, in Havana, Warsaw.</summary>
public interface IUIKitLoadoutSlotWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	bool BackgroundClickableOnlyIfValidInfo { get; set; }
	/// <summary>In Havana.</summary>
	bool BackgroundHandlesClicks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> HighlightedColor { get; set; }
	/// <summary>In Havana.</summary>
	bool ImageHandlesClicks { get; set; }
	/// <summary>In Havana.</summary>
	bool LabelHandlesClicks { get; set; }
	/// <summary>In Havana.</summary>
	bool UseLargeTexture { get; set; }
}
