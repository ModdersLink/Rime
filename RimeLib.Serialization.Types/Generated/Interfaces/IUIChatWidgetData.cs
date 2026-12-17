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

/// <summary>UIChatWidgetData, in Havana, Warsaw.</summary>
public interface IUIChatWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 AdminColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> ChannelFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EndFadeOutTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> MessageFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ModeEndFadeOutTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ModeStartFadeOutTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RowSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> SenderFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartFadeOutTime { get; set; }
}
