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

/// <summary>UIHavanaCaseWidgetData, in Havana.</summary>
public interface IUIHavanaCaseWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	int CaseID { get; set; }
	/// <summary>In Havana.</summary>
	float InBetweenOffset { get; set; }
	/// <summary>In Havana.</summary>
	bool IsDynamic { get; set; }
	/// <summary>In Havana.</summary>
	float LeftOffset { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PIPTemplate { get; set; }
	/// <summary>In Havana.</summary>
	float RightOffset { get; set; }
	/// <summary>In Havana.</summary>
	float TopOffset { get; set; }
}
