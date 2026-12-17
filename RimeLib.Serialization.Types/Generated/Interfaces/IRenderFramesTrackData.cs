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

/// <summary>RenderFramesTrackData, in Warsaw.</summary>
public interface IRenderFramesTrackData : ITimelineTrackData
{
	/// <summary>In Warsaw.</summary>
	RefArray<IRenderFramesKeyframe> Keyframes { get; set; }
}
