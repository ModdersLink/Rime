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

/// <summary>SoundVelocityNodeData, in Havana.</summary>
public interface ISoundVelocityNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort VelocityX { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort VelocityY { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort VelocityZ { get; set; }
}
