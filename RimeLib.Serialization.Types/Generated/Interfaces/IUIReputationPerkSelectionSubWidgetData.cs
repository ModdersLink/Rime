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

/// <summary>UIReputationPerkSelectionSubWidgetData, in Havana.</summary>
public interface IUIReputationPerkSelectionSubWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BackgroundStyle { get; set; }
	/// <summary>In Havana.</summary>
	string HackerIconFirstTexture { get; set; }
	/// <summary>In Havana.</summary>
	float HackerIconPulseTime { get; set; }
	/// <summary>In Havana.</summary>
	string HackerIconSecondTexture { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LabelStyle { get; set; }
}
