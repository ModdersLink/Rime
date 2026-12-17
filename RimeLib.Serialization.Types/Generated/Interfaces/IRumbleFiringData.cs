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

/// <summary>RumbleFiringData, in Havana, Venice, Warsaw.</summary>
public interface IRumbleFiringData : IEbxSerializable
{
	float HighRumble { get; set; }
	float LowRumble { get; set; }
	float RumbleDuration { get; set; }
}
