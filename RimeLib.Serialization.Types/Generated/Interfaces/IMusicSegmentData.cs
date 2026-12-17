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

/// <summary>MusicSegmentData, in Havana, Warsaw.</summary>
public interface IMusicSegmentData : IMusicStreamableData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> MultitrackLayers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISoundWaveAsset> Wave { get; set; }
}
