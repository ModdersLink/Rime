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

/// <summary>SoundRotationNodeData, in Havana.</summary>
public interface ISoundRotationNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Pitch { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort PitchVelocity { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Roll { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort RollVelocity { get; set; }
	/// <summary>In Havana.</summary>
	float UpdateRate { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Yaw { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort YawVelocity { get; set; }
}
