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

/// <summary>MusicTransition, in Havana, Warsaw.</summary>
public interface IMusicTransition : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMusicStreamableData> Destination { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMusicFadeData> Fade { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IOverlayControl> OverlayControl { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMusicStreamableData> Source { get; set; }
}
