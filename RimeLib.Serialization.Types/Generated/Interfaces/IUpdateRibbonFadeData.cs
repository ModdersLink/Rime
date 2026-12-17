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

/// <summary>UpdateRibbonFadeData, in Havana, Warsaw.</summary>
public interface IUpdateRibbonFadeData : IProcessorData
{
	/// <summary>In Havana, Warsaw.</summary>
	int FadeInParticleCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int FadeOutParticleCount { get; set; }
}
