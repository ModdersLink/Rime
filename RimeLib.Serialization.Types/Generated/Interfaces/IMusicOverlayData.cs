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

/// <summary>MusicOverlayData, in Havana, Warsaw.</summary>
public interface IMusicOverlayData : IMusicPlayableData
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IMusicOverlayVariation> Variations { get; set; }
}
