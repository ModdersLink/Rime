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

/// <summary>MixerGroupNodeData, in Havana.</summary>
public interface IMixerGroupNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Gain { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort LPF { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort LfeSend { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> MixGroup { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Pitch { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort WetSend { get; set; }
}
