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
	/// PresenceGameConfigurationServiceData, declared in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IPresenceGameConfigurationServiceData :
		IPresenceServiceData
	{
		/// <remarks>
		/// ConfigUrl: 'OnlineEnvironmentConsoleUrl' in DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// Default: { Urls: null } in DAI, Glacier, Havana, Kingston, PVZGW1, PVZGW2, PVZGW3, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IOnlineEnvironmentConsoleUrl ConfigUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentMappings: 'GameConfigurationContentMapping[]' in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// </remarks>
		IList<IGameConfigurationContentMapping> ContentMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
