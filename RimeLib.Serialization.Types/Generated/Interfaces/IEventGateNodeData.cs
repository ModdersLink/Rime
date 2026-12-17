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

/// <summary>EventGateNodeData, in Havana, Venice, Warsaw.</summary>
public interface IEventGateNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort CoolDownTime { get; set; }
	IAudioGraphNodePort Enable { get; set; }
	IAudioGraphNodePort In { get; set; }
	IAudioGraphNodePort Out { get; set; }
}
