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

/// <summary>RoundEvent, in Venice, Warsaw.</summary>
public interface IRoundEvent : IMetricEvent
{
	/// <summary>In Venice, Warsaw.</summary>
	int JuiceSessionId { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string LevelName { get; set; }
}
