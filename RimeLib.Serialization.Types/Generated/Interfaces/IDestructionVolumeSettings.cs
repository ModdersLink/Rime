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

/// <summary>DestructionVolumeSettings, in Warsaw.</summary>
public interface IDestructionVolumeSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	float DistanceFieldMultiplier { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugImpacts { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugTexturePool { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugVolumes { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForceUpdateEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool JobsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float PixelsPerMeter { get; set; }
	/// <summary>In Warsaw.</summary>
	int TexturePoolDefragTransferLimit { get; set; }
	/// <summary>In Warsaw.</summary>
	int TexturePoolHeadroomSize { get; set; }
	/// <summary>In Warsaw.</summary>
	int TexturePoolSize { get; set; }
}
