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

/// <summary>CyclicLfoNodeData, in Havana.</summary>
public interface ICyclicLfoNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Amp { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Delay { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Max { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Min { get; set; }
	/// <summary>In Havana.</summary>
	LfoWaveMode Mode { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Phase { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort PhaseOut { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Skew { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Start { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Stop { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Tick { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Time { get; set; }
	/// <summary>In Havana.</summary>
	TimeMode TimeMode { get; set; }
}
