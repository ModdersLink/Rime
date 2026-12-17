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

/// <summary>FadeEntityData, in Havana, Venice, Warsaw.</summary>
public interface IFadeEntityData : IEntityData
{
	bool FadeAudio { get; set; }
	bool FadeMovie { get; set; }
	bool FadeRumble { get; set; }
	bool FadeScreen { get; set; }
	float FadeTime { get; set; }
	bool FadeUI { get; set; }
	/// <summary>In Havana.</summary>
	bool FireOnlyIfHackDetected { get; set; }
	float MaxWaitFadedWhileStreamingTime { get; set; }
	bool StartFaded { get; set; }
}
