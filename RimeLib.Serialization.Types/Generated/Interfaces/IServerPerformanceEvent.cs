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

/// <summary>ServerPerformanceEvent, in Venice, Warsaw.</summary>
public interface IServerPerformanceEvent : IMetricEvent
{
	/// <summary>In Venice, Warsaw.</summary>
	float CPUAverage { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float CPUMemory { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Received { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ReceivedAverage { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Sent { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SentAverage { get; set; }
}
