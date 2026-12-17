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

/// <summary>MusicPlaylistAsset, in Warsaw.</summary>
public interface IMusicPlaylistAsset : IMusicBaseAsset
{
	/// <summary>In Warsaw.</summary>
	RefArray<IMusicAsset> Assets { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Continuous { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IMusicFadeData> Fade { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxDelay { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinDelay { get; set; }
	/// <summary>In Warsaw.</summary>
	MusicPlaylistType PlaylistType { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Repeat { get; set; }
	/// <summary>In Warsaw.</summary>
	RefArray<IMusicPlaylistSelector> Selectors { get; set; }
}
