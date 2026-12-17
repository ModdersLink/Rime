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

/// <summary>UIOptionsListWidgetData, in Havana, Warsaw.</summary>
public interface IUIOptionsListWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	string ActivationString { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> CampaignCompletedHard { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> CampaignCompletedNormal { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIOptionsOption> Options { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> SelectorTemplate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> SliderTemplate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TabName { get; set; }
}
