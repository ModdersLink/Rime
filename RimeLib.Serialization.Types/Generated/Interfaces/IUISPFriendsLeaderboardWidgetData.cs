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

/// <summary>UISPFriendsLeaderboardWidgetData, in Warsaw.</summary>
public interface IUISPFriendsLeaderboardWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	IUIElementColor OwnScoreColor { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> RowTemplate { get; set; }
	/// <summary>In Warsaw.</summary>
	int ScrollBarMargin { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementScrollbarStyle> ScrollBarStyle { get; set; }
	/// <summary>In Warsaw.</summary>
	int ScrollBarWidth { get; set; }
}
