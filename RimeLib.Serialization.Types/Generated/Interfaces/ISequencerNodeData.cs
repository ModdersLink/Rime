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

/// <summary>SequencerNodeData, in Havana.</summary>
public interface ISequencerNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort EnableOutput { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Output { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Probability { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Start { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Stop { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Time { get; set; }
	/// <summary>In Havana.</summary>
	TimeMode TimeMode { get; set; }
}
