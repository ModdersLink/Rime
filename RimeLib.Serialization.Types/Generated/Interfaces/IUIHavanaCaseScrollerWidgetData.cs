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

/// <summary>UIHavanaCaseScrollerWidgetData, in Havana.</summary>
public interface IUIHavanaCaseScrollerWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> CaseWidgetTemplate { get; set; }
	/// <summary>In Havana.</summary>
	float InBetweenOffset { get; set; }
	/// <summary>In Havana.</summary>
	float LeftOffset { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PCTabButtonStyleLeft { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PCTabButtonStyleRight { get; set; }
	/// <summary>In Havana.</summary>
	float RightOffset { get; set; }
	/// <summary>In Havana.</summary>
	float TopOffset { get; set; }
}
