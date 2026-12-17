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

/// <summary>FadeTrackData, in Havana, Warsaw.</summary>
public interface IFadeTrackData : ITimelineTrackData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool FadeAudio { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FadeMovie { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FadeRumble { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FadeScreen { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FadeUI { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IFadeTrackKeyframe> Keyframes { get; set; }
}
