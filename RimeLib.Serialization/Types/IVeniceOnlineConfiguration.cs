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
	/// VeniceOnlineConfiguration, declared in MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, Venice.<br/>
	/// Default of Asset.Name: "VeniceOnline" in Venice.<br/>
	/// </remarks>
	public interface IVeniceOnlineConfiguration :
		IOnlineConfiguration
	{
		/// <summary>
		/// The type of VeniceOnlineConfiguration.EntitlementQueries, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IEntitlementQuery?&gt;: 'EntitlementQuery[]' from Venice.<br/>
		/// </remarks>
		public union EntitlementQueriesUnion(IList<IDataContainer?>, IList<IEntitlementQuery?>);

		/// <remarks>
		/// UseFallback: 'Boolean' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		new bool UseFallback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platforms: 'OnlinePlatformConfiguration[]' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		new IList<IOnlinePlatformConfiguration> Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntitlementQueries: 'DataContainer[]' in MOHW, 'EntitlementQuery[]' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		EntitlementQueriesUnion EntitlementQueries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
