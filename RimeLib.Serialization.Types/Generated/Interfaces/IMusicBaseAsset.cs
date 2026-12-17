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

/// <summary>MusicBaseAsset, in Havana, Warsaw.</summary>
public interface IMusicBaseAsset : IAsset
{
	/// <summary>In Havana.</summary>
	byte ChannelCount { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Interface { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxOverlayCount { get; set; }
	/// <summary>In Havana.</summary>
	byte OverlayChannelCount { get; set; }
}
