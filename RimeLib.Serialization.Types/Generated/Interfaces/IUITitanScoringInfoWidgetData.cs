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

/// <summary>UITitanScoringInfoWidgetData, in Warsaw.</summary>
public interface IUITitanScoringInfoWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	List<ITitanScoringInfoState> States { get; set; }
	/// <summary>In Warsaw.</summary>
	string Team1CarrierHealthPercentProperty { get; set; }
	/// <summary>In Warsaw.</summary>
	string Team1CarrierStateProperty { get; set; }
	/// <summary>In Warsaw.</summary>
	string Team2CarrierHealthPercentProperty { get; set; }
	/// <summary>In Warsaw.</summary>
	string Team2CarrierStateProperty { get; set; }
}
