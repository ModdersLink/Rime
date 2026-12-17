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

/// <summary>HackerRerouteTunables, in Havana.</summary>
public interface IHackerRerouteTunables : IHackerTunablesDurationMaxInPlay
{
	/// <summary>In Havana.</summary>
	float DeployTimerModifier { get; set; }
}
