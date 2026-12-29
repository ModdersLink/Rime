///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// SpartaGatewayToOnlineEnvironmentMapping, declared in Casablanca, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISpartaGatewayToOnlineEnvironmentMapping
	{
		/// <remarks>
		/// SpartaOnlineEnvironment: 'SpartaOnlineEnvironment' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		SpartaOnlineEnvironment SpartaOnlineEnvironment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpartaGatewayHostSettings: 'SpartaGatewayHostSettings' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: { ManifestProtocol: "http", ManifestHost: "", ManifestPath: "/js-client/sparta-client", TenancyRootEnv: "", TenancyBlazeEnv: "" } in Casablanca, { ManifestProtocol: "http", ManifestHost: "", ManifestPath: "/js-client/sparta-client" } in Tunguska, Warsaw.<br/>
		/// </remarks>
		ISpartaGatewayHostSettings SpartaGatewayHostSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
