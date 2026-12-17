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

/// <summary>UIHavanaEoRGearWidgetData, in Havana.</summary>
public interface IUIHavanaEoRGearWidgetData : IUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	uint NumBestItems { get; set; }
	/// <summary>In Havana.</summary>
	uint RandomPoolMaxItems { get; set; }
	/// <summary>In Havana.</summary>
	float RandomPoolPercentOffset { get; set; }
}
