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

/// <summary>DefaultANTLayerData, in Havana, Warsaw.</summary>
public interface IDefaultANTLayerData : IANTLayerData
{
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef BlendMaskList { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IANTBlendKeyframeTrackData> BlendTrack { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IANTClipKeyframeTrackData> ClipTrack { get; set; }
}
