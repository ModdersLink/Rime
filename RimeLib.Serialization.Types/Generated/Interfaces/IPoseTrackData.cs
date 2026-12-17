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

/// <summary>PoseTrackData, in Warsaw.</summary>
public interface IPoseTrackData : IANTLayerData
{
	/// <summary>In Warsaw.</summary>
	RefArray<IPoseTrackKeyframe> Keyframes { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IPosesGlobalAsset> Poses { get; set; }
}
