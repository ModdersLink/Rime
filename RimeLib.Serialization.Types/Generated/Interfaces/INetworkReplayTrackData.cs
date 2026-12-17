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

/// <summary>NetworkReplayTrackData, in Warsaw.</summary>
public interface INetworkReplayTrackData : IRecordTrackBaseData
{
	/// <summary>In Warsaw.</summary>
	RefArray<INetworkReplayKeyframe> Keyframes { get; set; }
}
