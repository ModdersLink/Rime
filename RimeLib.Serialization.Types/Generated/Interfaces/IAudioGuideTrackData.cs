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

/// <summary>AudioGuideTrackData, in Warsaw.</summary>
public interface IAudioGuideTrackData : IGuideTrackData
{
	/// <summary>In Warsaw.</summary>
	RefArray<IAudioGuideKeyframe> Keyframes { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoundAsset> Sound { get; set; }
	/// <summary>In Warsaw.</summary>
	string SoundPositionName { get; set; }
}
