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

/// <summary>KitStateEvent, in Venice, Warsaw.</summary>
public interface IKitStateEvent : IMetricEvent
{
	/// <summary>In Venice, Warsaw.</summary>
	string Kit { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SecondsAsKit { get; set; }
}
