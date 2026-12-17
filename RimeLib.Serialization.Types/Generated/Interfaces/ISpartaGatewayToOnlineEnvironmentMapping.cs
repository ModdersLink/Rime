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

/// <summary>SpartaGatewayToOnlineEnvironmentMapping, in Warsaw.</summary>
public interface ISpartaGatewayToOnlineEnvironmentMapping : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	ISpartaGatewayHostSettings SpartaGatewayHostSettings { get; set; }
	/// <summary>In Warsaw.</summary>
	SpartaOnlineEnvironment SpartaOnlineEnvironment { get; set; }
}
