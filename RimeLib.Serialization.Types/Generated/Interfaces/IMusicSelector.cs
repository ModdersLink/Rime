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

/// <summary>MusicSelector, in Havana, Warsaw.</summary>
public interface IMusicSelector : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMusicTransition> Default { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMusicEventData> Event { get; set; }
	/// <summary>In Havana.</summary>
	MusicSyncType SyncType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMusicStreamableData> Target { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IMusicTransition> Transitions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	MusicSelectorTriggerType TriggerType { get; set; }
}
