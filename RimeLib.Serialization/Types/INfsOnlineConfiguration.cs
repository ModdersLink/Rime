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
	/// NfsOnlineConfiguration, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of Asset.Name: "NfsOnline" in NFS12.<br/>
	/// </remarks>
	public interface INfsOnlineConfiguration :
		IOnlineConfiguration
	{
		/// <remarks>
		/// Provider: 'NfsOnlineProviderAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		new INfsOnlineProviderAsset? Provider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntitlementQueries: 'EntitlementQuery[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IEntitlementQuery?> EntitlementQueries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platforms: 'OnlinePlatformConfiguration[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		new IList<IOnlinePlatformConfiguration> Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFallback: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		new bool UseFallback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
