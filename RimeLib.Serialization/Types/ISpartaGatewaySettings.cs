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
	/// SpartaGatewaySettings, declared in Casablanca, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska, Warsaw.<br/>
	/// Default of SystemSettings.Name: "SpartaGateway" in Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISpartaGatewaySettings :
		ISystemSettings
	{
		/// <remarks>
		/// ManifestSettings: 'SpartaGatewayToOnlineEnvironmentMapping[]' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ISpartaGatewayToOnlineEnvironmentMapping> ManifestSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManifestDownloadNumRetries: 'UInt32' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: 3 in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint ManifestDownloadNumRetries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GatewayHostOverride: 'CString' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		string GatewayHostOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoteManifestFeatureEnabled: 'Boolean' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool RemoteManifestFeatureEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
