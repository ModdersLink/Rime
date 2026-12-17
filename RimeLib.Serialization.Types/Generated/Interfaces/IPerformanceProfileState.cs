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

/// <summary>PerformanceProfileState, in Venice, Warsaw.</summary>
public interface IPerformanceProfileState : IMetricState
{
	/// <summary>In Venice, Warsaw.</summary>
	uint GpuMemMB { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string GraphicAdapterName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Platform { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ProcessorClock { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ProcessorCoreCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ProcessorCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TotalMemMB { get; set; }
}
