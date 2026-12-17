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

/// <summary>PerformanceEvent, in Venice, Warsaw.</summary>
public interface IPerformanceEvent : IMetricEvent
{
	/// <summary>In Venice, Warsaw.</summary>
	float AllocCPUMemory { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float AllocGPUMemory { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float CPUAverage { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int DrawCallCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FreeCPUMemory { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FreeGPUMemory { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float GPUAverage { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	GUID PerformanceLink { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string PerformanceLocation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Position { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int PrimitiveCount { get; set; }
}
