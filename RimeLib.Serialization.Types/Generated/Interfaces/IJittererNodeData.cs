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

/// <summary>JittererNodeData, in Havana.</summary>
public interface IJittererNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Frequency { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Max { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Min { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Value { get; set; }
}
