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

/// <summary>PlatformTunerNodeData, in Havana.</summary>
public interface IPlatformTunerNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Output { get; set; }
	/// <summary>In Havana.</summary>
	float PS3 { get; set; }
	/// <summary>In Havana.</summary>
	float PS4 { get; set; }
	/// <summary>In Havana.</summary>
	float Win { get; set; }
	/// <summary>In Havana.</summary>
	float Xbox360 { get; set; }
	/// <summary>In Havana.</summary>
	float XboxOne { get; set; }
}
