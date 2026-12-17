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

/// <summary>UISquadDeployListWidgetData, in Havana, Warsaw.</summary>
public interface IUISquadDeployListWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	List<ISquadIcon> ExistingSquadIcons { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> RowTemplate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementScrollbarStyle> ScrollBarStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollbarMargin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollbarWidth { get; set; }
}
