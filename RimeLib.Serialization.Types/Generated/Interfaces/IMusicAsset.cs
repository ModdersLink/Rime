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

/// <summary>MusicAsset, in Havana, Warsaw.</summary>
public interface IMusicAsset : IMusicBaseAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	uint BeatsPerBar { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint BeatsPerMinute { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMusicSelector> DefaultSelector { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IMusicTransition> FallbackTransitions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint NameHash { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IMusicOverlayData> Overlays { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IMusicStreamableData> Playables { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IMusicSelector> Selectors { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte VoicePriority { get; set; }
}
