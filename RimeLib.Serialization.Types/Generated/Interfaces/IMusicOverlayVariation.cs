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

/// <summary>MusicOverlayVariation, in Havana, Warsaw.</summary>
public interface IMusicOverlayVariation : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	float MinimumTimeRemaining { get; set; }
	/// <summary>In Havana.</summary>
	float TransientPoint { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISoundWaveAsset> Wave { get; set; }
}
