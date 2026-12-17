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

/// <summary>UIHavanaEoRAssignmentsTableItemWidgetData, in Havana.</summary>
public interface IUIHavanaEoRAssignmentsTableItemWidgetData : IUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	IUIElementColor ActiveProgressBarColor { get; set; }
	/// <summary>In Havana.</summary>
	string AssignmentLockedName { get; set; }
	/// <summary>In Havana.</summary>
	string AssignmentName { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor CompletedProgressBarColor { get; set; }
	/// <summary>In Havana.</summary>
	string ImageBackground { get; set; }
	/// <summary>In Havana.</summary>
	string ImageName { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor InactiveProgressBarColor { get; set; }
	/// <summary>In Havana.</summary>
	string ProgressBar { get; set; }
	/// <summary>In Havana.</summary>
	string ProgressBarBackground { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ProgressBarStyle { get; set; }
}
