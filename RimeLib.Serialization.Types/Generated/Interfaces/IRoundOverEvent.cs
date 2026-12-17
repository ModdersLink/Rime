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

/// <summary>RoundOverEvent, in Venice, Warsaw.</summary>
public interface IRoundOverEvent : IMetricEvent
{
	/// <summary>In Venice, Warsaw.</summary>
	int TicketsLeft { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int WinningTeam { get; set; }
}
