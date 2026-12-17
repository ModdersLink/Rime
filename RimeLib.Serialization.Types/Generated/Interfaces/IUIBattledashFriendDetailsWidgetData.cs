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

/// <summary>UIBattledashFriendDetailsWidgetData, in Havana, Warsaw.</summary>
public interface IUIBattledashFriendDetailsWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIBattledashDetailPane> FriendDetailsItems { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> InfoFont { get; set; }
	/// <summary>In Havana.</summary>
	string LegendaryIconPathFormat { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> ListPaneWidget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LoadingIndicatorTimeout { get; set; }
	/// <summary>In Havana.</summary>
	string RankIconPathFormat { get; set; }
}
