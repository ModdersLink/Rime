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

/// <summary>FadeKillData, in Havana.</summary>
public interface IFadeKillData : IProcessorData
{
	/// <summary>In Havana.</summary>
	Vec3 EndSize { get; set; }
	/// <summary>In Havana.</summary>
	float EndTransparency { get; set; }
	/// <summary>In Havana.</summary>
	float FadeTime { get; set; }
	/// <summary>In Havana.</summary>
	float RandomFadeTimeScale { get; set; }
}
