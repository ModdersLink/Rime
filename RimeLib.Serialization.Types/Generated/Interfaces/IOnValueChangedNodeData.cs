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

/// <summary>OnValueChangedNodeData, in Havana.</summary>
public interface IOnValueChangedNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana.</summary>
	float InitValue { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort OnChange { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort OnDown { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort OnUp { get; set; }
	/// <summary>In Havana.</summary>
	OnValueChangedMode OnValueChangedMode { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Previous { get; set; }
	/// <summary>In Havana.</summary>
	float Threshold { get; set; }
}
