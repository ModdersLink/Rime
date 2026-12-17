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

/// <summary>LastEventNodeData, in Havana.</summary>
public interface ILastEventNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Entries { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Pause { get; set; }
	/// <summary>In Havana.</summary>
	bool PauseOnCreation { get; set; }
	/// <summary>In Havana.</summary>
	bool RecordWhileOpen { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Resume { get; set; }
}
