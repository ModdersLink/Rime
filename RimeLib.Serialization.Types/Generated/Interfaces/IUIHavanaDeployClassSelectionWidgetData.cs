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

/// <summary>UIHavanaDeployClassSelectionWidgetData, in Havana.</summary>
public interface IUIHavanaDeployClassSelectionWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	string BackgroundElementPrefix { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BackgroundSelectedStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BackgroundStyle { get; set; }
	/// <summary>In Havana.</summary>
	string LabelElementPrefix { get; set; }
	/// <summary>In Havana.</summary>
	UIElementAlignment LabelHorizAlignment { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LabelSelectedStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LabelStyle { get; set; }
	/// <summary>In Havana.</summary>
	UIElementAlignment LabelVertAlignment { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaDeployClassCyclingButton LeftButton { get; set; }
	/// <summary>In Havana.</summary>
	uint NumTabs { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor ProgressionColor { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaDeployClassCyclingButton RightButton { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> StatbarStyle { get; set; }
	/// <summary>In Havana.</summary>
	string TabDoubleClickEvent { get; set; }
	/// <summary>In Havana.</summary>
	string TabKitIconTexturePrefix { get; set; }
	/// <summary>In Havana.</summary>
	string TabKitIconTextureSuffix { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TabWidgetTemplate { get; set; }
	/// <summary>In Havana.</summary>
	float TeamMembersRefreshTime { get; set; }
}
