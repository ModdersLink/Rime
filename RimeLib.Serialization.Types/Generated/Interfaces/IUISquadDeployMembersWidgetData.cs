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

/// <summary>UISquadDeployMembersWidgetData, in Havana, Warsaw.</summary>
public interface IUISquadDeployMembersWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	float AntiSpamPopupTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IBFUIColorizationData BadSettings { get; set; }
	/// <summary>In Havana.</summary>
	float MinLeaveDisbandSquadPopupDisplayTime { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ICustomOptionData> QuickmatchData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> RowTemplate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementScrollbarStyle> ScrollBarStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollbarMargin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollbarWidth { get; set; }
}
