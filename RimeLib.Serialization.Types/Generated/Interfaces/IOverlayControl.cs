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

/// <summary>OverlayControl, in Havana, Warsaw.</summary>
public interface IOverlayControl : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMusicOverlayData> Overlay { get; set; }
	/// <summary>In Havana.</summary>
	bool Sync { get; set; }
	/// <summary>In Warsaw.</summary>
	MusicSyncType SyncType { get; set; }
}
