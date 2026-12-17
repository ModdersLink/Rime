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

/// <summary>RandomScaleNodeData, in Havana.</summary>
public interface IRandomScaleNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Ceiling { get; set; }
	/// <summary>In Havana.</summary>
	RandomScaleCeilingMode CeilingMode { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Floor { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Trigger { get; set; }
	/// <summary>In Havana.</summary>
	bool UpdateFirstFrame { get; set; }
}
