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

/// <summary>TimerNodeData, in Havana, Venice, Warsaw.</summary>
public interface ITimerNodeData : IAudioGraphNodeData
{
	TimerMode Mode { get; set; }
	IAudioGraphNodePort Period { get; set; }
	IAudioGraphNodePort Progress { get; set; }
	/// <summary>In Havana.</summary>
	bool ResetSingleShotProgress { get; set; }
	IAudioGraphNodePort Start { get; set; }
	IAudioGraphNodePort Stop { get; set; }
	IAudioGraphNodePort Tick { get; set; }
}
