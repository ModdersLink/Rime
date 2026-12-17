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

/// <summary>AdsrNodeData, in Havana, Venice, Warsaw.</summary>
public interface IAdsrNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort A { get; set; }
	/// <summary>In Havana.</summary>
	bool CalculateDeltaTimeFromTicks { get; set; }
	IAudioGraphNodePort D { get; set; }
	IAudioGraphNodePort Finished { get; set; }
	IAudioGraphNodePort R { get; set; }
	IAudioGraphNodePort Release { get; set; }
	IAudioGraphNodePort S { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Scale { get; set; }
	IAudioGraphNodePort Trigger { get; set; }
	IAudioGraphNodePort Value { get; set; }
}
