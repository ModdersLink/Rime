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

/// <summary>ThreadSettings, in Warsaw.</summary>
public interface IThreadSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	int JobThreadPriority { get; set; }
	/// <summary>In Warsaw.</summary>
	int MaxLiveEditProcessorCount { get; set; }
	/// <summary>In Warsaw.</summary>
	int MaxProcessorCount { get; set; }
	/// <summary>In Warsaw.</summary>
	int MinFreeProcessorCount { get; set; }
	/// <summary>In Warsaw.</summary>
	int ProcessorCount { get; set; }
}
