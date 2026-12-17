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

/// <summary>MusicPlaylistSelector, in Warsaw.</summary>
public interface IMusicPlaylistSelector : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IMusicAsset> Asset { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IMusicEventData> Event { get; set; }
}
