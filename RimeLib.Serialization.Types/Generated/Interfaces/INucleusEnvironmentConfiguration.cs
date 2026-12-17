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

/// <summary>NucleusEnvironmentConfiguration, in Havana, Warsaw.</summary>
public interface INucleusEnvironmentConfiguration : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string BaseUrl { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	NucleusEnvironment Env { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string NucleusClientId { get; set; }
}
