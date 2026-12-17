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

/// <summary>Interval, in Havana, Warsaw.</summary>
public interface IInterval : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float MaximumTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinimumTime { get; set; }
}
