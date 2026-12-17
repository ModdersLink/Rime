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

/// <summary>SpartaGatewayHostSettings, in Warsaw.</summary>
public interface ISpartaGatewayHostSettings : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string ManifestHost { get; set; }
	/// <summary>In Warsaw.</summary>
	string ManifestPath { get; set; }
	/// <summary>In Warsaw.</summary>
	string ManifestProtocol { get; set; }
}
