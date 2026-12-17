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

/// <summary>UICustomEmblemWidgetData, in Havana, Warsaw.</summary>
public interface IUICustomEmblemWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	int PlayerId { get; set; }
	/// <summary>In Havana.</summary>
	bool UseKillerPlayer { get; set; }
	/// <summary>In Havana.</summary>
	bool UsePlayerId { get; set; }
}
