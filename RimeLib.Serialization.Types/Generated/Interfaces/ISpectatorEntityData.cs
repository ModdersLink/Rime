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

/// <summary>SpectatorEntityData, in Havana, Warsaw.</summary>
public interface ISpectatorEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	float CorpseWatchMaxTimeSec { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OnlySameTeam { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISpectatorViewData> View { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ViewSyncExtraDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ViewSyncExtraFrames { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ViewSyncTimeout { get; set; }
}
