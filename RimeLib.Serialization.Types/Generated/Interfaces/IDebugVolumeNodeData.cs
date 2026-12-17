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

/// <summary>DebugVolumeNodeData, in Havana.</summary>
public interface IDebugVolumeNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Music { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort SFX { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort VO { get; set; }
}
