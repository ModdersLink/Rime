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

/// <summary>UIHavanaEoRAssignmentsWidgetData, in Havana.</summary>
public interface IUIHavanaEoRAssignmentsWidgetData : IUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	IEorAwardsStyle ActiveStyle { get; set; }
	/// <summary>In Havana.</summary>
	string AwardTableName { get; set; }
	/// <summary>In Havana.</summary>
	IEorAwardsStyle CompletedStyle { get; set; }
	/// <summary>In Havana.</summary>
	string HiddenRequirementText { get; set; }
	/// <summary>In Havana.</summary>
	IEorAwardsStyle InactiveStyle { get; set; }
	/// <summary>In Havana.</summary>
	uint MaxDisplayedAwards { get; set; }
	/// <summary>In Havana.</summary>
	uint MinNonCompletedAwardsShown { get; set; }
	/// <summary>In Havana.</summary>
	string PrerequisitesHeaderName { get; set; }
	/// <summary>In Havana.</summary>
	string PrerequisitesTableName { get; set; }
	/// <summary>In Havana.</summary>
	float RandomPoolPercentOffset { get; set; }
	/// <summary>In Havana.</summary>
	string RequirementsHeaderName { get; set; }
	/// <summary>In Havana.</summary>
	string RequirementsTableName { get; set; }
	/// <summary>In Havana.</summary>
	string RewardName { get; set; }
	/// <summary>In Havana.</summary>
	string RewardsHeaderName { get; set; }
	/// <summary>In Havana.</summary>
	string RewardsIconName { get; set; }
}
