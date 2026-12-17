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

/// <summary>UIHavanaEvidenceWidgetData, in Havana.</summary>
public interface IUIHavanaEvidenceWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	float CaseScrollerSheenDelay { get; set; }
	/// <summary>In Havana.</summary>
	float DelayBeforeFade { get; set; }
	/// <summary>In Havana.</summary>
	float FadeInDuration { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PCTabButtonStyleLeft { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PCTabButtonStyleRight { get; set; }
}
