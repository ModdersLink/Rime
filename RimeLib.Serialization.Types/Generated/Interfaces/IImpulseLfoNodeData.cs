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

/// <summary>ImpulseLfoNodeData, in Havana.</summary>
public interface IImpulseLfoNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort AmpCurve { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort DefaultValue { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort EndWaveLength { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Finished { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort FreqCurve { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort ImpulseLength { get; set; }
	/// <summary>In Havana.</summary>
	LfoWaveMode Mode { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Phase { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Start { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort StartMax { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort StartMin { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort StartWaveLength { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Stop { get; set; }
	/// <summary>In Havana.</summary>
	TimeMode TimeMode { get; set; }
}
