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

/// <summary>CameraShakeNodeData, in Havana, Venice, Warsaw.</summary>
public interface ICameraShakeNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Pitch { get; set; }
	IAudioGraphNodePort Roll { get; set; }
	IAudioGraphNodePort Yaw { get; set; }
}
