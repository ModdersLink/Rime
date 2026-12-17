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

/// <summary>UIHavanaCustomizeReputationInfoWidgetData, in Havana.</summary>
public interface IUIHavanaCustomizeReputationInfoWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	IReputationElementInfo HighlightedStyle { get; set; }
	/// <summary>In Havana.</summary>
	List<string> PerkCodeAccessIdentifiers { get; set; }
	/// <summary>In Havana.</summary>
	IReputationElementInfo SelectedNotChosenStyle { get; set; }
	/// <summary>In Havana.</summary>
	IReputationElementInfo SelectedStyle { get; set; }
	/// <summary>In Havana.</summary>
	IReputationElementInfo UnavailableStyle { get; set; }
	/// <summary>In Havana.</summary>
	IReputationElementInfo UnselectedStyle { get; set; }
}
