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

/// <summary>NormalizeSettings, in Havana, Venice, Warsaw.</summary>
public interface INormalizeSettings : IEbxSerializable
{
	float Lower { get; set; }
	float Maximum { get; set; }
	float Minimum { get; set; }
	bool Normalize { get; set; }
	float Upper { get; set; }
	float Velocity { get; set; }
}
